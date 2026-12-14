using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BioEscape.EditorTools
{
    /// <summary>
    /// Asset'leri 1,8 m insan kapsülü ve 1 m grid'li zeminle yan yana render edip PNG yazar (görsel doğrulama).
    /// PreviewRenderUtility kullanır: açık sahneye dokunmaz.
    /// </summary>
    public static class PreviewShot
    {
        /// <summary>Partiküllerin render öncesi ileri sarılacağı süre (sn).</summary>
        public static float SimTime = 2f;

        public static string Shot(string[] assets, float[] scales, string outPng, int width = 1600, int height = 900,
            float yaw = 35f, float pitch = 18f, float gap = 0.6f)
        {
            var pru = new PreviewRenderUtility();
            try
            {
                var cam = pru.camera;
                cam.fieldOfView = 30f; cam.nearClipPlane = 0.05f; cam.farClipPlane = 2000f;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.32f, 0.34f, 0.37f);
                pru.lights[0].intensity = 1.2f; pru.lights[0].transform.rotation = Quaternion.Euler(45f, -30f, 0f);
                pru.lights[1].intensity = 0.6f; pru.lights[1].transform.rotation = Quaternion.Euler(20f, 160f, 0f);
                pru.ambientColor = new Color(0.35f, 0.35f, 0.38f);

                var lit = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                lit.SetColor("_BaseColor", new Color(0.8f, 0.55f, 0.2f));
                float x = 0f;
                // insan ölçeği
                var human = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                human.transform.localScale = new Vector3(0.5f, 0.9f, 0.5f);
                human.transform.position = new Vector3(x, 0.9f, 0);
                human.GetComponent<Renderer>().sharedMaterial = lit;
                pru.AddSingleGO(human);
                x += 0.5f + gap;
                Bounds all = new Bounds(new Vector3(0, 0.9f, 0), new Vector3(0.5f, 1.8f, 0.5f));

                for (int i = 0; i < assets.Length; i++)
                {
                    var src = AssetDatabase.LoadAssetAtPath<GameObject>(assets[i]);
                    if (!src) continue;
                    var holder = new GameObject("h");
                    var go = (GameObject)Object.Instantiate(src, holder.transform);
                    go.transform.localPosition = Vector3.zero;
                    holder.transform.localScale = Vector3.one * (scales != null && i < scales.Length ? scales[i] : 1f);
                    var b = WorldBounds(holder);
                    holder.transform.position = new Vector3(x - b.min.x, -b.min.y, -b.center.z);
                    b = WorldBounds(holder);
                    x = b.max.x + gap;
                    all.Encapsulate(b);
                    pru.AddSingleGO(holder);
                    // partiküller: yerleştirildikten sonra 2 sn ileri sar, böylece render'da görünür
                    foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true))
                        if (ps.transform.parent == null || ps.transform.parent.GetComponentInParent<ParticleSystem>() == null)
                            ps.Simulate(SimTime, true, true);
                }

                // 1 m grid zemin
                var grid = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                var gt = new Texture2D(64, 64) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Repeat };
                for (int yy = 0; yy < 64; yy++) for (int xx = 0; xx < 64; xx++)
                        gt.SetPixel(xx, yy, (xx < 2 || yy < 2) ? new Color(0.15f, 0.15f, 0.15f) : new Color(0.55f, 0.55f, 0.55f));
                gt.Apply();
                grid.SetTexture("_BaseMap", gt);
                var ground = GameObject.CreatePrimitive(PrimitiveType.Quad);
                float gs = Mathf.Ceil(Mathf.Max(all.size.x, all.size.z) + 4f);
                ground.transform.rotation = Quaternion.Euler(90, 0, 0);
                ground.transform.localScale = new Vector3(gs, gs, 1);
                ground.transform.position = new Vector3(Mathf.Round(all.center.x), 0, Mathf.Round(all.center.z));
                grid.SetTextureScale("_BaseMap", new Vector2(gs, gs));
                ground.GetComponent<Renderer>().sharedMaterial = grid;
                pru.AddSingleGO(ground);

                float radius = all.extents.magnitude;
                float dist = radius / Mathf.Sin(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 0.75f;
                var rot = Quaternion.Euler(pitch, -yaw, 0);
                cam.transform.rotation = rot;
                cam.transform.position = all.center - rot * Vector3.forward * dist;

                pru.BeginStaticPreview(new Rect(0, 0, width, height));
                pru.Render(true);
                var tex = pru.EndStaticPreview();
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPng)));
                File.WriteAllBytes(outPng, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                Object.DestroyImmediate(gt);
                return outPng;
            }
            finally { pru.Cleanup(); }
        }

        static Bounds WorldBounds(GameObject g)
        {
            var rs = g.GetComponentsInChildren<Renderer>().Where(r => !(r is ParticleSystemRenderer)).ToArray();
            if (rs.Length == 0) return new Bounds(g.transform.position + Vector3.up * 0.75f, new Vector3(1.5f, 1.5f, 1.5f)); // yalnız partikül
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }
    }
}
