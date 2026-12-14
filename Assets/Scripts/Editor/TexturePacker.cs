using System.IO;
using UnityEditor;
using UnityEngine;

namespace BioEscape.EditorTools
{
    /// <summary>
    /// Texture paketleme araçları (Aşama 1b).
    /// Kaynak texture'lar import ayarlarından bağımsız olarak dosyadan okunur (Texture2D.LoadImage),
    /// böylece ImportedAssets'teki texture'ların "Read/Write" ayarına dokunmak gerekmez.
    /// Çıktılar Assets/Textures/Packed altına PNG olarak yazılır.
    /// </summary>
    public static class TexturePacker
    {
        public const int DefaultMaxSize = 2048;

        /// <summary>
        /// URP/Lit MetallicSmoothness haritası üretir: R = metal, A = 1 - roughness.
        /// metalPath null ise metalConst kullanılır. roughPath null ise smoothConst kullanılır.
        /// roughChannel: roughness'ın okunacağı kanal (0=R, 1=G, 2=B, 3=A). glTF ORM için 1.
        /// </summary>
        public static string PackMetallicSmoothness(string metalPath, string roughPath, string outPath,
            float metalConst = 0f, float smoothConst = 0.5f, int roughChannel = 0, bool roughIsSmooth = false,
            int maxSize = DefaultMaxSize)
        {
            var metal = Load(metalPath);
            var rough = Load(roughPath);
            int size = TargetSize(metal ?? rough, maxSize);
            var m = Read(metal, size);
            var r = Read(rough, size);
            var outPx = new Color32[size * size];
            for (int i = 0; i < outPx.Length; i++)
            {
                byte mv = m != null ? m[i].r : (byte)(metalConst * 255f);
                byte sv;
                if (r != null)
                {
                    byte rv = roughChannel == 1 ? r[i].g : roughChannel == 2 ? r[i].b : roughChannel == 3 ? r[i].a : r[i].r;
                    sv = roughIsSmooth ? rv : (byte)(255 - rv);
                }
                else sv = (byte)(smoothConst * 255f);
                outPx[i] = new Color32(mv, mv, mv, sv);
            }
            Cleanup(metal, rough);
            return Write(outPx, size, outPath, false);
        }

        /// <summary>BaseColor'ın alfasına ayrı opacity haritasını yazar (Transparent / AlphaClip materyaller için).</summary>
        public static string PackAlbedoAlpha(string basePath, string alphaPath, string outPath, int maxSize = DefaultMaxSize)
        {
            var b = Load(basePath);
            var a = Load(alphaPath);
            int size = TargetSize(b, maxSize);
            var bp = Read(b, size);
            var ap = Read(a, size);
            for (int i = 0; i < bp.Length; i++) bp[i].a = ap[i].r;
            Cleanup(b, a);
            return Write(bp, size, outPath, true);
        }

        /// <summary>Tek kanallı haritayı yeniden boyutlandırıp kopyalar (ör. 4K data map'i 2K Packed'e).</summary>
        public static string CopyResized(string srcPath, string outPath, bool srgb, int maxSize = DefaultMaxSize)
        {
            var s = Load(srcPath);
            int size = TargetSize(s, maxSize);
            var px = Read(s, size);
            Cleanup(s);
            return Write(px, size, outPath, srgb);
        }

        // ---------------------------------------------------------------- yardımcılar
        static Texture2D Load(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            var full = Path.GetFullPath(path);
            if (!File.Exists(full)) throw new FileNotFoundException(path);
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false, true); // linear: değerler ham kopyalanır
            if (!t.LoadImage(File.ReadAllBytes(full))) throw new IOException("LoadImage başarısız: " + path);
            return t;
        }

        static int TargetSize(Texture2D t, int maxSize) => t == null ? 512 : Mathf.Min(Mathf.Max(t.width, t.height), maxSize);

        static Color32[] Read(Texture2D t, int size)
        {
            if (t == null) return null;
            if (t.width == size && t.height == size) return t.GetPixels32();
            var rt = RenderTexture.GetTemporary(size, size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            var prev = RenderTexture.active;
            Graphics.Blit(t, rt);
            RenderTexture.active = rt;
            var tmp = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            tmp.ReadPixels(new Rect(0, 0, size, size), 0, 0);
            tmp.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            var px = tmp.GetPixels32();
            Object.DestroyImmediate(tmp);
            return px;
        }

        static void Cleanup(params Texture2D[] ts)
        {
            foreach (var t in ts) if (t) Object.DestroyImmediate(t);
        }

        static string Write(Color32[] px, int size, string outPath, bool srgb)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            t.SetPixels32(px);
            t.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPath)));
            File.WriteAllBytes(Path.GetFullPath(outPath), t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(outPath, ImportAssetOptions.ForceSynchronousImport);
            var ti = (TextureImporter)AssetImporter.GetAtPath(outPath);
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = srgb;
            ti.alphaSource = TextureImporterAlphaSource.FromInput;
            ti.alphaIsTransparency = srgb;
            ti.maxTextureSize = DefaultMaxSize;
            ti.mipmapEnabled = true;
            ti.SaveAndReimport();
            return outPath;
        }
    }
}
