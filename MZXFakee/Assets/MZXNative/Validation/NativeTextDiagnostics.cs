using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MZX.Native.Validation
{
    public sealed partial class NativeFullGameSmokeProbe
    {
        [Serializable] sealed class TextAuditReport { public float seconds; public TextAudit[] texts; public FontAudit[] fonts; }
        [Serializable] sealed class TextAudit
        {
            public string path, text, font, color, rect, scale;
            public bool enabled, active, culled;
            public float alpha, fontSize;
            public int characterCount, visibleCharacters, vertices;
            public string[] characterFonts, canvasGroups;
            public MaterialAudit sharedMaterial, renderingMaterial;
        }
        [Serializable] sealed class MaterialAudit
        {
            public string name, shader, texture, keywords, renderType;
            public bool supported;
            public int queue, textureWidth, textureHeight;
            public string[] parameters;
        }
        [Serializable] sealed class FontAudit
        {
            public string name, mode, sourceFont;
            public int characters, glyphs, atlasWidth, atlasHeight, atlasCount;
            public string[] fallbacks, atlases;
            public MaterialAudit material;
        }
        static MaterialAudit DescribeMaterial(Material m)
        {
            if(m==null)return null;
            var texture=m.mainTexture;
            return new MaterialAudit {
                name=m.name,shader=m.shader==null?"null":m.shader.name,supported=m.shader!=null&&m.shader.isSupported,
                texture=texture==null?"null":texture.name,textureWidth=texture==null?0:texture.width,textureHeight=texture==null?0:texture.height,
                queue=m.renderQueue,renderType=m.GetTag("RenderType",false),keywords=string.Join(",",m.shaderKeywords),
                parameters=new[]{"_ColorMask","_StencilComp","_Stencil","_GradientScale","_ScaleX","_ScaleY","_ScaleRatioA","_FaceDilate","_OutlineWidth"}
                    .Where(m.HasProperty).Select(p=>p+"="+m.GetFloat(p)).Concat(new[]{"_FaceColor","_ClipRect"}.Where(m.HasProperty).Select(p=>p+"="+m.GetVector(p))).ToArray()
            };
        }
        void CaptureTextDiagnostics()
        {
            if(!Environment.GetCommandLineArgs().Contains("--mzx-native-text-audit"))return;
            try {
                var texts=Resources.FindObjectsOfTypeAll<TMP_Text>().Where(t=>t.gameObject.scene.IsValid()&&t.gameObject.activeInHierarchy).ToArray();
                var fonts=new HashSet<TMP_FontAsset>();
                Action<TMP_FontAsset> addFont=null;
                addFont=f=>{if(f==null||!fonts.Add(f))return;foreach(var fallback in f.fallbackFontAssetTable??new List<TMP_FontAsset>())addFont(fallback);};
                var audits=texts.Select(t=> {
                    addFont(t.font);
                    var info=t.textInfo;
                    var characterFonts=info==null?new string[0]:info.characterInfo.Take(info.characterCount).Select(c=>c.fontAsset==null?"null":c.fontAsset.name).Distinct().ToArray();
                    if(info!=null)foreach(var c in info.characterInfo.Take(info.characterCount))addFont(c.fontAsset);
                    return new TextAudit {
                        path=HierarchyPath(t.transform),text=t.text,font=t.font==null?"null":t.font.name,
                        enabled=t.enabled,active=t.gameObject.activeInHierarchy,culled=t.canvasRenderer.cull,alpha=t.canvasRenderer.GetAlpha(),
                        fontSize=t.fontSize,color=t.color.ToString(),rect=t.rectTransform.rect.ToString(),scale=t.transform.lossyScale.ToString(),
                        characterCount=info==null?0:info.characterCount,visibleCharacters=info==null?0:info.characterInfo.Take(info.characterCount).Count(c=>c.isVisible),
                        vertices=info==null?0:info.meshInfo.Sum(m=>m.vertexCount),characterFonts=characterFonts,
                        canvasGroups=t.GetComponentsInParent<CanvasGroup>(true).Select(c=>HierarchyPath(c.transform)+" alpha="+c.alpha+" ignoreParent="+c.ignoreParentGroups).ToArray(),
                        sharedMaterial=DescribeMaterial(t.fontSharedMaterial),renderingMaterial=DescribeMaterial(t.materialForRendering)
                    };
                }).ToArray();
                var fontAudits=fonts.Select(f=>new FontAudit {
                    name=f.name,mode=f.atlasPopulationMode.ToString(),sourceFont=f.sourceFontFile==null?"null":f.sourceFontFile.name,
                    characters=f.characterTable.Count,glyphs=f.glyphTable.Count,atlasWidth=f.atlasWidth,atlasHeight=f.atlasHeight,atlasCount=f.atlasTextureCount,
                    fallbacks=(f.fallbackFontAssetTable??new List<TMP_FontAsset>()).Select(a=>a==null?"null":a.name).ToArray(),
                    atlases=(f.atlasTextures??new Texture2D[0]).Select(a=>a==null?"null":a.name+" "+a.width+"x"+a.height+" format="+a.format).ToArray(),material=DescribeMaterial(f.material)
                }).ToArray();
                var path=Path.Combine(Path.GetDirectoryName(output),Path.GetFileNameWithoutExtension(output)+"-text-"+snapshots.Count+".json");
                File.WriteAllText(path,JsonUtility.ToJson(new TextAuditReport{seconds=Time.realtimeSinceStartup,texts=audits,fonts=fontAudits},true));
                if(snapshots.Count==4&&Environment.GetCommandLineArgs().Contains("--mzx-native-tmp-state-test")){
                    var materials=new HashSet<Material>();
                    foreach(var t in texts)foreach(var m in t.fontSharedMaterials)if(m!=null)materials.Add(m);
                    foreach(var f in fonts)if(f.material!=null)materials.Add(f.material);
                    foreach(var m in materials){
                        if(m.shader==null||!m.shader.name.StartsWith("TextMeshPro/",StringComparison.Ordinal))continue;
                        m.renderQueue=-1;m.SetOverrideTag("RenderType","");
                    }
                    foreach(var t in texts)t.SetMaterialDirty();
                    Debug.Log("[MZX TMP diagnostic] Restored original default queue and RenderType for "+materials.Count+" loaded TMP materials; no asset files changed.");
                }
                if(snapshots.Count==4&&Environment.GetCommandLineArgs().Contains("--mzx-native-language-flow")){
                    var languageType=Type.GetType("UI_Title_LanguageSelectionView, Dew.UI",true);
                    var view=Resources.FindObjectsOfTypeAll(languageType).OfType<Component>().FirstOrDefault(c=>c.gameObject.scene.IsValid()&&c.gameObject.activeInHierarchy);
                    if(view==null)throw new InvalidOperationException("Original language selection view is unavailable.");
                    var languages=(string[])languageType.GetField("languages").GetValue(view);
                    var selected=Array.IndexOf(languages,"zh-CN");
                    if(selected<0)throw new InvalidOperationException("Original simplified Chinese language option missing.");
                    var group=languageType.GetField("toggleGroup").GetValue(view);
                    group.GetType().GetProperty("currentIndex").SetValue(group,selected);
                    languageType.GetMethod("ApplyLanguage").Invoke(view,null);
                    File.WriteAllText(Path.Combine(Path.GetDirectoryName(output),Path.GetFileNameWithoutExtension(output)+"-language-flow.json"),"{\"originalApplyLanguageInvoked\":true,\"selectedLanguage\":\"zh-CN\"}");
                }
            }catch(Exception error){errors.Add("Explicit TMP diagnostic: "+error);}
        }
    }
}
