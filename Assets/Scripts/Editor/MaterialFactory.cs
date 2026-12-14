using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BioEscape.EditorTools
{
    /// <summary>Proje tarafında URP/Lit materyal üretimi (Aşama 1b). ImportedAssets'e yazmaz.</summary>
    public static class MaterialFactory
    {
        public class LitSpec
        {
            public string baseMap, normalMap, metallicSmoothness, occlusion, emissionMap, specularMap;
            public Color baseColor = Color.white;
            public Color emissionColor = Color.black;
            public float metallic = 0f, smoothness = 0.5f, normalScale = 1f, occlusionStrength = 1f;
            public bool transparent, alphaClip, doubleSided, specularSetup;
            public float cutoff = 0.5f;
            public Vector2 tiling = Vector2.one;
        }

        static Texture T(string p)
        {
            if (string.IsNullOrEmpty(p)) return null;
            // "path.glb#image_3" biçimi: model içindeki alt texture
            int hash = p.IndexOf('#');
            if (hash > 0)
            {
                string file = p.Substring(0, hash), sub = p.Substring(hash + 1);
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(file))
                    if (o is Texture tex && tex.name == sub) return tex;
                throw new FileNotFoundException(p);
            }
            var t = AssetDatabase.LoadAssetAtPath<Texture>(p);
            if (t == null) throw new FileNotFoundException(p);
            return t;
        }

        public static Material Lit(string path, LitSpec s)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool isNew = m == null;
            if (isNew) m = new Material(shader); else m.shader = shader;
            m.name = Path.GetFileNameWithoutExtension(path);

            m.SetColor("_BaseColor", s.baseColor);
            m.SetTexture("_BaseMap", T(s.baseMap));
            m.SetTextureScale("_BaseMap", s.tiling);
            m.SetFloat("_Metallic", s.metallic);
            m.SetFloat("_Smoothness", s.smoothness);
            m.SetFloat("_WorkflowMode", s.specularSetup ? 0f : 1f);
            m.SetTexture("_SpecGlossMap", s.specularSetup ? T(s.specularMap) : null);
            m.SetTexture("_MetallicGlossMap", s.specularSetup ? null : T(s.metallicSmoothness));
            m.SetFloat("_SmoothnessTextureChannel", 0f); // alfa kanalı (MetallicSmoothness / SpecGloss)
            m.SetTexture("_BumpMap", T(s.normalMap));
            m.SetFloat("_BumpScale", s.normalScale);
            m.SetTexture("_OcclusionMap", T(s.occlusion));
            m.SetFloat("_OcclusionStrength", s.occlusionStrength);
            m.SetTexture("_EmissionMap", T(s.emissionMap));
            bool emissive = s.emissionMap != null || s.emissionColor.maxColorComponent > 0.001f;
            m.SetColor("_EmissionColor", emissive ? (s.emissionMap != null && s.emissionColor.maxColorComponent < 0.001f ? Color.white : s.emissionColor) : Color.black);
            m.globalIlluminationFlags = emissive ? MaterialGlobalIlluminationFlags.BakedEmissive : MaterialGlobalIlluminationFlags.EmissiveIsBlack;

            m.SetFloat("_Surface", s.transparent ? 1f : 0f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_AlphaClip", s.alphaClip ? 1f : 0f);
            m.SetFloat("_Cutoff", s.cutoff);
            m.SetFloat("_Cull", s.doubleSided ? 0f : 2f);

            ApplyKeywords(m, s, emissive);

            if (isNew)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                AssetDatabase.CreateAsset(m, path);
            }
            else { EditorUtility.SetDirty(m); AssetDatabase.SaveAssetIfDirty(m); }
            return m;
        }

        static void K(Material m, string kw, bool on) { if (on) m.EnableKeyword(kw); else m.DisableKeyword(kw); }

        static void ApplyKeywords(Material m, LitSpec s, bool emissive)
        {
            K(m, "_NORMALMAP", s.normalMap != null);
            K(m, "_METALLICSPECGLOSSMAP", s.specularSetup ? s.specularMap != null : s.metallicSmoothness != null);
            K(m, "_SPECULAR_SETUP", s.specularSetup);
            K(m, "_OCCLUSIONMAP", s.occlusion != null);
            K(m, "_EMISSION", emissive);
            K(m, "_ALPHATEST_ON", s.alphaClip);
            K(m, "_SURFACE_TYPE_TRANSPARENT", s.transparent);
            if (s.transparent)
            {
                m.SetOverrideTag("RenderType", "Transparent");
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
                m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0f);
                m.renderQueue = (int)RenderQueue.Transparent;
                m.SetShaderPassEnabled("DepthOnly", false);
                m.SetShaderPassEnabled("ShadowCaster", true);
            }
            else
            {
                m.SetOverrideTag("RenderType", s.alphaClip ? "TransparentCutout" : "Opaque");
                m.SetFloat("_SrcBlend", (float)BlendMode.One);
                m.SetFloat("_DstBlend", (float)BlendMode.Zero);
                m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
                m.SetFloat("_DstBlendAlpha", (float)BlendMode.Zero);
                m.SetFloat("_ZWrite", 1f);
                m.renderQueue = s.alphaClip ? (int)RenderQueue.AlphaTest : -1;
                m.SetShaderPassEnabled("DepthOnly", true);
            }
        }
    }
}
