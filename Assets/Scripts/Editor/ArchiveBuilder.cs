using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace BioEscape.EditorTools
{
    /// <summary>
    /// Prefab arşivi üretici (Aşama 1c). Orijinal modellere dokunmaz: mesh'lere referans verir,
    /// pivot / ölçek / materyal / collider / fizik ayarlarını yeni prefab'ın kökünde ve "Model" alt objesinde yapar.
    /// Tüm işlemler geçici bir preview sahnesinde yapılır, açık sahne kirlenmez.
    /// </summary>
    public static class ArchiveBuilder
    {
        public const string Root = "Assets/Prefabs/Archive";

        public enum Pivot { BottomCenter, Center, Keep, BackBottomCenter, BottomMinXCenterZ, BottomKeepXZ }
        public enum Col { None, Box, Mesh, ConvexMesh }

        public class Spec
        {
            public string source;              // model (fbx/glb) ya da prefab yolu
            public string[] children;          // dahil edilecek alt objeler (kökten yol); null = hepsi
            public string output;              // Archive altında: "Lab/Lab_Desk_A"
            public float scale = 1f;
            public Vector3 euler;              // Model objesine uygulanan dönüş
            public Pivot pivot = Pivot.BottomCenter;
            public Vector3? offset;            // verilirse pivot yerine kullanılır (Model uzayında, ölçek sonrası)
            public Dictionary<string, string> mats; // kaynak materyal adı -> proje materyal yolu ("*" = hepsi)
            public Col collider = Col.Box;
            public float mass;                 // > 0 ise Rigidbody
            public bool grab;                  // XRGrabInteractable
            public bool isStatic;
            public string[] lods;              // LOD0..n alt obje adları (children yerine)
            public LightSpec light;
        }

        public class LightSpec
        {
            public LightType type = LightType.Point;
            public Vector3 localPos;            // kök uzayında
            public Vector3 euler = new Vector3(90, 0, 0);
            public Color color = new Color(1f, 0.95f, 0.88f);
            public float intensity = 2f, range = 6f, spotAngle = 90f;
        }

        // ------------------------------------------------------------ model / alt parçadan prefab
        public static string Build(Spec s)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var src = AssetDatabase.LoadAssetAtPath<GameObject>(s.source);
                if (src == null) throw new FileNotFoundException(s.source);
                var inst = (GameObject)Object.Instantiate(src);
                SceneManager.MoveGameObjectToScene(inst, scene);
                inst.transform.position = Vector3.zero; // kök dönüşü (ör. Blender -90°) korunur

                string name = Path.GetFileName(s.output);
                var root = new GameObject(name);
                SceneManager.MoveGameObjectToScene(root, scene);
                var model = new GameObject("Model");
                model.transform.SetParent(root.transform, false);

                var pick = s.lods ?? s.children;
                if (pick == null) inst.transform.SetParent(model.transform, true);
                else
                {
                    foreach (var c in pick)
                    {
                        var t = inst.transform.Find(c) ?? FindDeep(inst.transform, c);
                        if (t == null) throw new System.Exception($"Alt obje yok: {c} ({s.source})");
                        t.SetParent(model.transform, true);
                    }
                    Object.DestroyImmediate(inst);
                }

                model.transform.localScale = Vector3.one * s.scale;
                model.transform.localRotation = Quaternion.Euler(s.euler);
                // ölçek ve dönüş, Model'in orijini etrafında uygulanır; konumları da ölçekle
                var b = LocalBounds(root.transform, s.lods != null ? new[] { s.lods[0] } : null);
                Vector3 off = s.pivot switch
                {
                    Pivot.BottomCenter => new Vector3(b.center.x, b.min.y, b.center.z),
                    Pivot.Center => b.center,
                    Pivot.BackBottomCenter => new Vector3(b.center.x, b.min.y, b.min.z),
                    Pivot.BottomMinXCenterZ => new Vector3(b.min.x, b.min.y, b.center.z),
                    Pivot.BottomKeepXZ => new Vector3(0, b.min.y, 0),
                    _ => Vector3.zero
                };
                if (s.offset.HasValue) off = s.offset.Value;
                model.transform.localPosition -= off;

                RemapMaterials(root, s.mats);
                if (s.lods != null) MakeLods(root, model, s.lods);
                Finish(root, s);
                Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Root, Path.GetDirectoryName(s.output))));
                string path = $"{Root}/{s.output}.prefab";
                PrefabUtility.SaveAsPrefabAsset(root, path);
                return Report(path);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        // ------------------------------------------------------------ paket prefab'ından varyant
        public static string Variant(Spec s)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var basePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(s.source);
                if (basePrefab == null) throw new FileNotFoundException(s.source);
                var root = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab, scene);
                root.name = Path.GetFileName(s.output);
                RemapMaterials(root, s.mats);
                Finish(root, s);
                Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Root, Path.GetDirectoryName(s.output))));
                string path = $"{Root}/{s.output}.prefab";
                PrefabUtility.SaveAsPrefabAsset(root, path);
                return Report(path);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        // ------------------------------------------------------------ ortak son adımlar
        static void Finish(GameObject root, Spec s)
        {
            bool hasCol = root.GetComponentsInChildren<Collider>(true).Length > 0;
            if (!hasCol || s.grab)
            {
                if (s.grab) foreach (var c in root.GetComponentsInChildren<MeshCollider>(true)) if (!c.convex) Object.DestroyImmediate(c);
                switch (s.collider)
                {
                    case Col.Box:
                        if (root.GetComponentsInChildren<Collider>(true).Length == 0)
                        {
                            var b = LocalBounds(root.transform, null);
                            var bc = root.AddComponent<BoxCollider>();
                            bc.center = b.center; bc.size = b.size;
                        }
                        break;
                    case Col.Mesh:
                    case Col.ConvexMesh:
                        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
                        {
                            if (!mf.sharedMesh || mf.GetComponent<Collider>()) continue;
                            if (mf.GetComponentInParent<LODGroup>() && !IsLod0(mf)) continue;
                            var mc = mf.gameObject.AddComponent<MeshCollider>();
                            mc.sharedMesh = mf.sharedMesh;
                            mc.convex = s.collider == Col.ConvexMesh;
                        }
                        break;
                }
            }

            if (s.mass > 0)
            {
                var rb = root.GetComponent<Rigidbody>();
                if (rb == null) rb = root.AddComponent<Rigidbody>();
                rb.mass = s.mass;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                rb.collisionDetectionMode = s.grab ? CollisionDetectionMode.ContinuousSpeculative : CollisionDetectionMode.Discrete;
                foreach (var mc in root.GetComponentsInChildren<MeshCollider>(true)) mc.convex = true;
            }
            else
            {
                // statik prefab'larda paketten gelen Rigidbody'leri kaldır
                foreach (var rb in root.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
            }

            if (s.grab && root.GetComponent<XRGrabInteractable>() == null)
            {
                var g = root.AddComponent<XRGrabInteractable>();
                g.useDynamicAttach = true;
                g.movementType = XRBaseInteractable.MovementType.VelocityTracking;
                g.throwOnDetach = true;
            }

            if (s.light != null)
            {
                var lg = new GameObject("Light");
                lg.transform.SetParent(root.transform, false);
                lg.transform.localPosition = s.light.localPos;
                lg.transform.localRotation = Quaternion.Euler(s.light.euler);
                var l = lg.AddComponent<Light>();
                l.type = s.light.type;
                l.color = s.light.color;
                l.intensity = s.light.intensity;
                l.range = s.light.range;
                if (l.type == LightType.Spot) { l.spotAngle = s.light.spotAngle; l.innerSpotAngle = s.light.spotAngle * 0.6f; }
                l.shadows = LightShadows.Soft;
                l.lightmapBakeType = LightmapBakeType.Mixed;
            }

            var flags = s.isStatic
                ? StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic |
                  StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic
                : 0;
            // animasyonlu alt objeler (ör. Wall Fan pervanesi) static olmaz, yoksa batching onları dondurur
            var animated = root.GetComponentsInChildren<Animation>(true).Select(a => a.transform)
                .Concat(root.GetComponentsInChildren<Animator>(true).Select(a => a.transform)).ToList();
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                bool anim = animated.Any(a => t == a || t.IsChildOf(a));
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, anim ? 0 : flags);
            }
        }

        static bool IsLod0(MeshFilter mf)
        {
            var g = mf.GetComponentInParent<LODGroup>();
            var lods = g.GetLODs();
            return lods.Length > 0 && lods[0].renderers.Contains(mf.GetComponent<Renderer>());
        }

        static void MakeLods(GameObject root, GameObject model, string[] lodNames)
        {
            var g = root.AddComponent<LODGroup>();
            float[] h = { 0.45f, 0.22f, 0.08f, 0.02f, 0.01f };
            var lods = new LOD[lodNames.Length];
            for (int i = 0; i < lodNames.Length; i++)
            {
                var t = FindDeep(model.transform, lodNames[i]);
                lods[i] = new LOD(h[Mathf.Min(i, h.Length - 1)], t.GetComponentsInChildren<Renderer>(true));
            }
            g.SetLODs(lods);
            g.RecalculateBounds();
        }

        static void RemapMaterials(GameObject root, Dictionary<string, string> map)
        {
            if (map == null) return;
            var cache = new Dictionary<string, Material>();
            Material Get(string p)
            {
                if (!cache.TryGetValue(p, out var m))
                {
                    m = AssetDatabase.LoadAssetAtPath<Material>(p);
                    if (m == null) throw new FileNotFoundException(p);
                    cache[p] = m;
                }
                return m;
            }
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    string n = mats[i] ? mats[i].name : "";
                    if (map.TryGetValue(n, out var p) || map.TryGetValue("*", out p)) mats[i] = Get(p);
                }
                r.sharedMaterials = mats;
            }
        }

        static Transform FindDeep(Transform t, string name)
        {
            foreach (var c in t.GetComponentsInChildren<Transform>(true)) if (c.name == name) return c;
            return null;
        }

        /// <summary>Kökün yerel uzayında, mesh sınırlarından hesaplanan bounds (renderer gerekmez).</summary>
        public static Bounds LocalBounds(Transform root, string[] only)
        {
            bool first = true; var b = new Bounds();
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true).Cast<Component>()
                         .Concat(root.GetComponentsInChildren<SkinnedMeshRenderer>(true)))
            {
                if (only != null && !only.Any(o => mf.transform.name == o)) continue;
                Mesh mesh = mf is MeshFilter f ? f.sharedMesh : ((SkinnedMeshRenderer)mf).sharedMesh;
                if (!mesh) continue;
                var mb = mesh.bounds;
                var space = mf.transform;
                if (mf is SkinnedMeshRenderer smr)
                {
                    // skinned: bounds, kemik (rootBone) uzayındaki localBounds'tan alınır
                    mb = smr.localBounds;
                    if (smr.rootBone) space = smr.rootBone;
                }
                for (int i = 0; i < 8; i++)
                {
                    var corner = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var p = root.InverseTransformPoint(space.TransformPoint(corner));
                    if (first) { b = new Bounds(p, Vector3.zero); first = false; } else b.Encapsulate(p);
                }
            }
            return b;
        }

        // ------------------------------------------------------------ rapor
        public static string Report(string path)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var b = LocalBounds(go.transform, null);
            var lod = go.GetComponent<LODGroup>();
            var filters = go.GetComponentsInChildren<MeshFilter>(true).Where(f => f.sharedMesh);
            if (lod != null) { var l0 = lod.GetLODs()[0].renderers; filters = filters.Where(f => l0.Contains(f.GetComponent<Renderer>())); }
            int tris = filters.Sum(f => Enumerable.Range(0, f.sharedMesh.subMeshCount).Sum(i => (int)f.sharedMesh.GetIndexCount(i)) / 3);
            tris += go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r => r.sharedMesh).Sum(r => r.sharedMesh.triangles.Length / 3);
            int nullMats = go.GetComponentsInChildren<Renderer>(true).Sum(r => r.sharedMaterials.Count(m => m == null));
            var rb = go.GetComponent<Rigidbody>();
            string inter = (go.GetComponent<XRGrabInteractable>() ? "Grab " : "") + (rb ? $"RB {rb.mass:0.##}kg" : "") ;
            string cols = string.Join(",", go.GetComponentsInChildren<Collider>(true).GroupBy(c => c.GetType().Name.Replace("Collider", "")).Select(g => g.Key + (g.Count() > 1 ? "×" + g.Count() : "")));
            bool isStatic = GameObjectUtility.GetStaticEditorFlags(go).HasFlag(StaticEditorFlags.BatchingStatic);
            return $"{path.Replace(Root + "/", "")}|{b.size.x:0.00}×{b.size.y:0.00}×{b.size.z:0.00}|{tris}|{cols}|{inter}|{(isStatic ? "static" : "")}|null={nullMats}|minY={b.min.y:0.00}";
        }
    }
}
