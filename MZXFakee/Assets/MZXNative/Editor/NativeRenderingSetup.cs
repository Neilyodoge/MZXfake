using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
namespace MZX.Native.EditorPort {
 public static partial class NativeRenderingSetup {
  const string Art="Assets/MZXNative/";
  [Serializable] class Record { public string source,destination,originalGuid,guid; }
  [Serializable] class Plan { public string sourceRoot; public Record[] assetRecords; }
  [Serializable] class MaterialAudit { public string path,shader,mainTexture; public bool particle; public int sourceBlend,destinationBlend,queue; }
  [Serializable] class MaterialReport { public MaterialAudit[] materials; public string[] unresolvedTextures; public int generatedCopies; }
  static Dictionary<string,Record> records;
  static Dictionary<string,string> originalToNew;
  static string sourceRoot;
  static readonly CultureInfo Invariant=CultureInfo.InvariantCulture;
  static void Prepare() {
   if(EditorApplication.isPlaying)throw new InvalidOperationException("Material adaptation requires edit mode");
   var plan=JsonUtility.FromJson<Plan>(File.ReadAllText("Research/FullGamePort/native-asset-remap-plan.json"));
   records=plan.assetRecords.ToDictionary(r=>r.destination);originalToNew=plan.assetRecords.ToDictionary(r=>r.originalGuid,r=>r.guid);sourceRoot=plan.sourceRoot;
  }
        private static float Value(Material m, string name, float fallback=0) => m.HasProperty(name)?m.GetFloat(name):fallback;
        private static void Set(Material m,string name,float value) { if(m.HasProperty(name))m.SetFloat(name,value); }
        private static void Keyword(Material m,string name,bool enabled) { if(enabled)m.EnableKeyword(name);else m.DisableKeyword(name); }
        // The serialized keyword is authoritative: original materials can use _AlphaClip=0.5
        // while _ALPHATEST_ON is enabled. Do not infer that state from a strict float threshold.
        private static bool OriginalKeywordEnabled(string raw, string keyword, bool fallback)
        {
            var header = Regex.Match(raw, @"(?m)^(?<indent>[ \t]*)m_ValidKeywords:[ \t]*(?<value>[^\r\n]*)");
            bool legacy = false;
            if (!header.Success)
            {
                header = Regex.Match(raw, @"(?m)^(?<indent>[ \t]*)m_ShaderKeywords:[ \t]*(?<value>[^\r\n]*)");
                legacy = true;
            }
            if (!header.Success) return fallback;
            string value = header.Groups["value"].Value.Trim();
            var values = new List<string>();
            int indent = header.Groups["indent"].Value.Length;
            if (legacy)
            {
                // Older Unity writes a whitespace-separated scalar, sometimes wrapped.
                values.Add(value);
            }
            else if (value.StartsWith("[", StringComparison.Ordinal) && value.EndsWith("]", StringComparison.Ordinal))
            {
                values.AddRange(value.Substring(1, value.Length - 2).Split(','));
            }
            else if (value.Length != 0)
            {
                throw new FormatException("Unsupported serialized material keyword list");
            }
            if (legacy || value.Length == 0)
            {
                string remainder = raw.Substring(header.Index + header.Length).TrimStart('\r', '\n');
                foreach (string line in Regex.Split(remainder, @"\r?\n"))
                {
                    string trimmed = line.Trim();
                    if (trimmed.Length == 0) continue;
                    int lineIndent = line.Length - line.TrimStart(' ', '\t').Length;
                    bool listItem = trimmed.StartsWith("- ", StringComparison.Ordinal);
                    if (lineIndent < indent || (lineIndent == indent && !listItem)) break;
                    if (!legacy && listItem) values.Add(trimmed.Substring(2).Trim());
                    else if (legacy && !listItem && !trimmed.Contains(":")) values.Add(trimmed);
                    else throw new FormatException("Unsupported serialized material keyword entry");
                }
            }
            bool enabled = false;
            foreach (string entry in values)
            {
                string scalar = entry.Trim().Trim('"', '\'');
                foreach (string token in Regex.Split(scalar, legacy ? @"\s+" : @"(?!)"))
                {
                    if (token.Length == 0) continue;
                    if (!Regex.IsMatch(token, @"\A[A-Za-z_][A-Za-z0-9_]*\z")) throw new FormatException("Invalid serialized material keyword");
                    if (token == keyword) enabled = true;
                }
            }
            return enabled;
        }
        private static Texture TextureFor(Material m,params string[] names)
        { foreach(var name in names)if(m.HasProperty(name)&&m.GetTexture(name)!=null)return m.GetTexture(name);return null; }
        private static Texture DescribedTexture(Material m, params string[] descriptions)
        {
            for(int i=0;i<ShaderUtil.GetPropertyCount(m.shader);i++)
            {
                if(ShaderUtil.GetPropertyType(m.shader,i)!=ShaderUtil.ShaderPropertyType.TexEnv)continue;
                string name=ShaderUtil.GetPropertyName(m.shader,i); if(name.StartsWith("_MZX"))continue;
                string description=ShaderUtil.GetPropertyDescription(m.shader,i).ToLowerInvariant();
                if(descriptions.Any(x=>description==x.ToLowerInvariant()) && m.GetTexture(name)!=null)return m.GetTexture(name);
            }
            return null;
        }
        private static void Bind(Material m,string name,Texture texture,string bound=null)
        { if(m.HasProperty(name))m.SetTexture(name,texture);if(bound!=null)Set(m,bound,texture!=null?1:0); }
        public static string RestoreMaterials(string[] onlyPaths=null)
        {
            Prepare();var rows=new List<MaterialAudit>();var missing=new HashSet<string>();
            foreach(var guid in AssetDatabase.FindAssets("t:Material",new[]{Art.TrimEnd('/')}))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);if(onlyPaths!=null && !onlyPaths.Contains(path))continue;var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null || m.shader==null)continue;
                if(!records.TryGetValue(path,out var sourceRecord))continue;
                string rawPath=Path.Combine(sourceRoot,sourceRecord.source);
                if(!File.Exists(rawPath))continue;
                string raw=File.ReadAllText(rawPath);
                // Stock URP materials use the actual 2022 stock shaders and surface state.
                string shader=m.shader.name;
                if(shader.Contains("Universal Render Pipeline_Lit"))m.shader=Shader.Find("Universal Render Pipeline/Lit");
                else if(shader.Contains("Universal Render Pipeline_Simple Lit"))m.shader=Shader.Find("Universal Render Pipeline/Simple Lit");
                else if(shader.Contains("Universal Render Pipeline_Unlit"))m.shader=Shader.Find("Universal Render Pipeline/Unlit");
                var originalNumbers=new Dictionary<string,float>();var originalColors=new Dictionary<string,Color>();
                foreach(Match match in Regex.Matches(raw,@"(?m)^\s+(?:-\s+)?(\S+): (-?[\d.Ee+]+)\s*$"))
                {
                    string key=match.Groups[1].Value;float number=float.Parse(match.Groups[2].Value,Invariant);originalNumbers[key]=number;
                    Set(m,key,number);
                }
                foreach(Match match in Regex.Matches(raw,@"(?m)^\s+(?:-\s+)?(\S+): \{r: ([^,]+), g: ([^,]+), b: ([^,]+), a: ([^}]+)\}"))
                {
                    string key=match.Groups[1].Value;var color=new Color(float.Parse(match.Groups[2].Value,Invariant),float.Parse(match.Groups[3].Value,Invariant),float.Parse(match.Groups[4].Value,Invariant),float.Parse(match.Groups[5].Value,Invariant));
                    originalColors[key]=color;if(m.HasProperty(key))m.SetColor(key,color);
                }
                foreach(Match match in Regex.Matches(raw,@"(?m)^\s+(?:-\s+)?(\S+):\s*\r?\n\s*m_Texture: \{fileID: [^,}]+(?:, guid: ([0-9a-f]{32}), type: \d+)?\}\s*\r?\n\s*m_Scale: \{x: ([^,]+), y: ([^}]+)\}\s*\r?\n\s*m_Offset: \{x: ([^,]+), y: ([^}]+)\}"))
                {
                    string key=match.Groups[1].Value;if(!m.HasProperty(key))continue;Texture texture=null;
                    if(match.Groups[2].Success){texture=AssetDatabase.LoadAssetAtPath<Texture>(AssetDatabase.GUIDToAssetPath((originalToNew.TryGetValue(match.Groups[2].Value,out var mappedGuid)?mappedGuid:match.Groups[2].Value)));if(texture==null && match.Groups[2].Value=="0000000000000000f000000000000000" && match.Value.Contains("fileID: 10300,"))texture=Texture2D.whiteTexture;if(texture==null)missing.Add(path+":"+key+":"+match.Groups[2].Value);}
                    m.SetTexture(key,texture);m.SetTextureScale(key,new Vector2(float.Parse(match.Groups[3].Value,Invariant),float.Parse(match.Groups[4].Value,Invariant)));m.SetTextureOffset(key,new Vector2(float.Parse(match.Groups[5].Value,Invariant),float.Parse(match.Groups[6].Value,Invariant)));
                }
                // Original GAPH decals are depth-projected transparent volumes.
                // Their source render state does not use the stock _Surface property.
                if(m.shader.name.Contains("Shader_Decal")) {
                    Keyword(m,"IS_MASK_FADE",Value(m,"_MaskFade")>.5f);
                    Keyword(m,"IS_TEXTURE_ANIMATE",Value(m,"_TextureAnimate")>.5f);
                    Keyword(m,"IS_NORMAL_ANIMATE",Value(m,"_NormalAnimate")>.5f);
                    Keyword(m,"IS_NORMAL_DISTORTION",Value(m,"_NormalDistortion")>.5f);
                    var decalQueue=Regex.Match(raw,@"m_CustomRenderQueue: (-?\d+)");
                    m.renderQueue=decalQueue.Success?int.Parse(decalQueue.Groups[1].Value):-1;
                    var decalRenderType=Regex.Match(raw,@"(?m)^    RenderType: (.*)$");
                    m.SetOverrideTag("RenderType",decalRenderType.Success?decalRenderType.Groups[1].Value.Trim():"");
                    EditorUtility.SetDirty(m);
                    var decalTexture=TextureFor(m,"_MainTex");
                    rows.Add(new MaterialAudit{path=path,shader=m.shader.name,mainTexture=decalTexture!=null?AssetDatabase.GetAssetPath(decalTexture):"",particle=false,sourceBlend=Mathf.RoundToInt(Value(m,"_BlendSrc",5)),destinationBlend=Mathf.RoundToInt(Value(m,"_BlendDst",1)),queue=m.renderQueue});
                    continue;
                }
                // The original barrier is transparent despite its inherited _Surface=0.
                // Preserve its own _ZWrite, render queue and RenderType from the source material.
                if(m.shader.name.Contains("Dew/Dew Barrier") || m.shader.name.Contains("Dew_Dew Barrier")) {
                    var barrierQueue=Regex.Match(raw,@"m_CustomRenderQueue: (-?\d+)");
                    m.renderQueue=barrierQueue.Success?int.Parse(barrierQueue.Groups[1].Value):-1;
                    var barrierRenderType=Regex.Match(raw,@"(?m)^    RenderType: (.*)$");
                    m.SetOverrideTag("RenderType",barrierRenderType.Success?barrierRenderType.Groups[1].Value.Trim():"");
                    EditorUtility.SetDirty(m);
                    rows.Add(new MaterialAudit{path=path,shader=m.shader.name,mainTexture="",particle=false,sourceBlend=5,destinationBlend=10,queue=m.renderQueue});
                    continue;
                }
                bool particle=m.shader.name.Contains("Telegraph") || m.shader.name.Contains("Particles") || m.shader.name.Contains("Particle") || m.shader.name.Contains("Shader Graphs/") || m.shader.name.Contains("IntegradedEffect") || m.shader.name.Contains("UberFX") || m.shader.name.Contains("dissolveparticle") || m.shader.name.Contains("Hovl_");
                var primary=TextureFor(m,"_MVMainMask","_FBMainMask","_MainMask","_MainTex","Main_tex","Texture2D_F593E37E","_BaseMap")??DescribedTexture(m,"maintex","main texture","main mask","base map");
                if(m.HasProperty("_MZXMainTex"))
                {
                    Bind(m,"_MZXMainTex",primary);
                    var mask=TextureFor(m,"_Mask","_MaskTex","_OpacityMask")??DescribedTexture(m,"mask","mask tex","opacity mask");
                    var noise=TextureFor(m,"_Noise01","_Noise","_DissolveTexture","_NoiseTex")??DescribedTexture(m,"noise","noise texture","dissolve texture");
                    var flow=TextureFor(m,"_Flow","_Distortion","_NormalTex")??DescribedTexture(m,"flow","distortion","distortion texture");
                    Bind(m,"_MZXMaskTex",mask,"_MZXMaskBound");Bind(m,"_MZXNoiseTex",noise,"_MZXNoiseBound");Bind(m,"_MZXFlowTex",flow,"_MZXDistortionBound");Bind(m,"_MZXRamp",TextureFor(m,"_Ramp"));
                    Set(m,"_MZXSecondMaskBound",TextureFor(m,"_SecondMask")!=null?1:0);
                    if(m.HasProperty("_MainMask"))Set(m,"_MZXNoiseBound",TextureFor(m,"_Noise01")!=null?1:0);
                    if(m.HasProperty("_FBMainMask")){
                        Set(m,"_MZXFBMainMaskBound",TextureFor(m,"_FBMainMask")!=null?1:0);
                        Set(m,"_MZXFBSecondaryMaskBound",TextureFor(m,"_SecondaryMask")!=null?1:0);
                        Set(m,"_MZXFBDissolveBound",TextureFor(m,"_DissolveTexture")!=null?1:0);
                        Set(m,"_MZXFBDissolveMaskBound",TextureFor(m,"_DissolveMask")!=null?1:0);
                        Set(m,"_MZXFBDistortionMaskBound",TextureFor(m,"_DistortionMask")!=null?1:0);
                        Set(m,"_MZXFBDistortionFixMaskBound",TextureFor(m,"_DistortionFixMask")!=null?1:0);
                        Set(m,"_MZXNoiseBound",TextureFor(m,"_Noise01")!=null?1:0);
                    }
                    if(m.HasProperty("_MVMainMask")){
                        Set(m,"_MZXMVMainBound",TextureFor(m,"_MVMainMask")!=null?1:0);
                        Set(m,"_MZXMVVectorsBound",TextureFor(m,"_MVMainMaskMotionVectors")!=null?1:0);
                        Set(m,"_MZXMVSecondaryBound",TextureFor(m,"_SecondaryMask")!=null?1:0);
                        Set(m,"_MZXMVDissolveBound",TextureFor(m,"_DissolveTexture")!=null?1:0);
                        Set(m,"_MZXMVDissolveMaskBound",TextureFor(m,"_DissolveMask")!=null?1:0);
                        Set(m,"_MZXMVDistortionMaskBound",TextureFor(m,"_DistortionMask")!=null?1:0);
                        Set(m,"_MZXNoiseBound",TextureFor(m,"_Noise01")!=null?1:0);
                    }
                    if(m.shader.name=="Shader Graphs/URP_Blend_TwoSides")Set(m,"_MZXTwoMainBound",TextureFor(m,"_MainTex")!=null?1:0);
                    if(m.shader.name=="Shader Graphs/URP_Distortion")Set(m,"_MZXOriginalNormalBound",TextureFor(m,"_NormalMap")!=null?1:0);
                    var tint=Color.white;foreach(var key in new[]{"_FinalColor","_TintColor","_Color","_BaseColor"})if(originalColors.TryGetValue(key,out var foundTint)){tint=foundTint;break;}
                    m.SetColor("_MZXColor",tint);
                    float power=1;foreach(var key in new[]{"_FinalPower","_Emission","_Multiplier","_ColorFactor"})if(originalNumbers.TryGetValue(key,out var foundPower)){power=foundPower;break;}
                    Set(m,"_MZXEmission",power);
                    Vector4 channel=new Vector4(1,0,0,0);if(m.HasProperty("_MainTexChannels"))channel=m.GetVector("_MainTexChannels");else if(m.HasProperty("_FBMainMaskChannelsMultiply"))channel=m.GetVector("_FBMainMaskChannelsMultiply");else if(m.HasProperty("_MainMaskChannelsMultiply"))channel=m.GetVector("_MainMaskChannelsMultiply");m.SetVector("_MZXMaskChannel",channel);
                    float distort=Value(m,"_DistortionPower",Value(m,"_DistortionStrengthScaled",0));Set(m,"_MZXDistortionPower",distort);
                    bool screenDistortion=m.shader.name.Contains("Distortion")&&!m.shader.name.Contains("BlendDistort");Set(m,"_MZXScreenDistortion",screenDistortion?1:0);if(screenDistortion && Mathf.Abs(distort)<.0001f)Set(m,"_MZXDistortionPower",.025f);
                    Set(m,"_MZXRampEnabled",TextureFor(m,"_Ramp")!=null?1:0);
                    Set(m,"_MZXSoftDistance",Value(m,"_Usedepth")>.5f?Mathf.Max(.001f,Value(m,"_Depthpower",1)):Value(m,"_SOFTPARTICLESENABLED")>.5f?Value(m,"_SoftParticlesDistance",.2f):Value(m,"Boolean_BB495B7B")>.5f?.2f:0);
                    if(m.HasProperty("_SpeedMainTexUVNoiseZW"))m.SetVector("_MZXUVSpeed",m.GetVector("_SpeedMainTexUVNoiseZW"));
                }
                if(m.shader.name.Contains("Galaxy")){
                    Set(m,"_MZXCloudsBound",TextureFor(m,"_CloudsTexture")!=null?1:0);
                    Set(m,"_MZXDarkCloudsBound",TextureFor(m,"_DarkCloudsTexture")!=null?1:0);
                    Set(m,"_MZXNormalBound",TextureFor(m,"_NormalTexture")!=null?1:0);
                }
                int src=1,dst=0;
                if(particle)
                {
                    Set(m,"_Surface",1);Set(m,"_ZWrite",0);
                    bool add=m.shader.name.Contains("_Add") || m.shader.name.Contains("_add") || m.shader.name.Contains("Galaxy");
                    src=5;dst=add?1:10;
                    if(originalNumbers.TryGetValue("_BlendSrc",out var blendSrc))src=Mathf.RoundToInt(blendSrc);
                    else if(originalNumbers.TryGetValue("_SrcBlend",out var sourceBlend))src=Mathf.RoundToInt(sourceBlend);
                    if(originalNumbers.TryGetValue("_BlendDst",out var blendDst))dst=Mathf.RoundToInt(blendDst);
                    else if(originalNumbers.TryGetValue("_DstBlend",out var destinationBlend))dst=Mathf.RoundToInt(destinationBlend);
                    if(dst==0){src=5;dst=add?1:10;}
                    Set(m,"_SrcBlend",src);Set(m,"_DstBlend",dst);Set(m,"_SrcBlendAlpha",1);Set(m,"_DstBlendAlpha",10);
                    Set(m,"_Cull",originalNumbers.TryGetValue("_Culling",out var cull)?cull:Value(m,"_Cull",0));
                    Keyword(m,"_SURFACE_TYPE_TRANSPARENT",true);Keyword(m,"_ALPHAPREMULTIPLY_ON",src==1 && dst==10);
                    bool soft=Value(m,"_SoftParticlesEnabled")>.5f;bool fading=Value(m,"_CameraFadingEnabled")>.5f;bool distortion=Value(m,"_DistortionEnabled")>.5f;
                    Keyword(m,"_SOFTPARTICLES_ON",soft);Keyword(m,"_FADING_ON",fading);Keyword(m,"_DISTORTION_ON",distortion);Keyword(m,"_FLIPBOOKBLENDING_ON",Value(m,"_FlipbookBlending")>.5f);
                    if(soft)m.SetVector("_SoftParticleFadeParams",new Vector4(Value(m,"_SoftParticlesNearFadeDistance"),1/Mathf.Max(.001f,Value(m,"_SoftParticlesFarFadeDistance",1)-Value(m,"_SoftParticlesNearFadeDistance")),0,0));
                    if(fading)m.SetVector("_CameraFadeParams",new Vector4(Value(m,"_CameraNearFadeDistance",1),1/Mathf.Max(.001f,Value(m,"_CameraFarFadeDistance",2)-Value(m,"_CameraNearFadeDistance",1)),0,0));
                }
                else
                {
                    Set(m,"_SrcBlend",Value(m,"_Surface")>.5f?5:1);Set(m,"_DstBlend",Value(m,"_Surface")>.5f?10:0);Set(m,"_ZWrite",Value(m,"_Surface")>.5f?0:1);
                    Keyword(m,"_SURFACE_TYPE_TRANSPARENT",Value(m,"_Surface")>.5f);
                }
                bool clip=OriginalKeywordEnabled(raw,"_ALPHATEST_ON",Value(m,"_AlphaClip")>.5f);Keyword(m,"_ALPHATEST_ON",clip);
                Keyword(m,"_NORMALMAP",TextureFor(m,"_BumpMap")!=null);
                Keyword(m,"_OCCLUSIONMAP",TextureFor(m,"_OcclusionMap")!=null);
                Keyword(m,"_METALLICSPECGLOSSMAP",TextureFor(m,"_MetallicGlossMap","_SpecGlossMap")!=null);
                Keyword(m,"_EMISSION",Regex.IsMatch(raw,@"(?m)^\s*- _EMISSION\s*$"));
                Keyword(m,"_SPECULARHIGHLIGHTS_OFF",Value(m,"_SpecularHighlights",1)<.5f);
                Keyword(m,"_ENVIRONMENTREFLECTIONS_OFF",Value(m,"_EnvironmentReflections",1)<.5f);
                var queueMatch=Regex.Match(raw,@"m_CustomRenderQueue: (-?\d+)");int queue=queueMatch.Success?int.Parse(queueMatch.Groups[1].Value):-1;
                if(m.shader.name.StartsWith("TextMeshPro/",StringComparison.Ordinal)||m.shader.name.StartsWith("UI/",StringComparison.Ordinal)||m.shader.name.StartsWith("AllIn1SpriteShader/",StringComparison.Ordinal)){
                    m.renderQueue=queue;
                    var originalRenderType=Regex.Match(raw,@"(?m)^    RenderType: (.*)$");
                    m.SetOverrideTag("RenderType",originalRenderType.Success?originalRenderType.Groups[1].Value.Trim():"");
                }else{
                    m.renderQueue=queue>=0?queue:(particle || Value(m,"_Surface")>.5f?3000:clip?2450:2000);
                    if(m.shader.name.Contains("GalaxyMaterialSkybox")){m.renderQueue=1000;m.SetOverrideTag("RenderType","Background");}
                    else m.SetOverrideTag("RenderType",particle?"Transparent":clip?"TransparentCutout":"Opaque");
                }
                EditorUtility.SetDirty(m);rows.Add(new MaterialAudit{path=path,shader=m.shader.name,mainTexture=primary!=null?AssetDatabase.GetAssetPath(primary):"",particle=particle,sourceBlend=src,destinationBlend=dst,queue=m.renderQueue});
            }
            AssetDatabase.SaveAssets();
            File.WriteAllText("Research/FullGamePort/native-material-restoration.json",JsonUtility.ToJson(new MaterialReport{materials=rows.ToArray(),unresolvedTextures=missing.ToArray(),generatedCopies=0},true));
            return "Restored "+rows.Count+" native materials; unresolved textures="+missing.Count;
        }

  public static string RestoreUIFlags() {
   var flags=new[]{"GLOW","DISTORT","ALPHAROUND","OVERLAY","OVERLAYMULT","FADE","TEXTURESCROLL","ZOOMUV","SHINE","HSV","CLIPPING","GRADIENT2COL","GRADIENT","BLUR","ALPHACUTOFF","CONTRAST","ROUNDWAVEUV","OFFSETUV","GREYSCALE","POSTERIZE","OUTBASE","OUTBASE8DIR","OUTTEX","OUTDIST","ONLYINNEROUTLINE","POSTERIZEOUTLINE","PINCH"};
   int count=0;
   foreach(var guid in AssetDatabase.FindAssets("t:Material",new[]{"Assets/MZXNative"})){
    var path=AssetDatabase.GUIDToAssetPath(guid);var material=AssetDatabase.LoadAssetAtPath<Material>(path);
    if(material==null||!material.HasProperty("_MZXUITestTime"))continue;
    var yaml=File.ReadAllText(path);var keywords=new HashSet<string>(Regex.Matches(yaml,@"(?m)^\s*- ([A-Z][A-Z0-9_]+)\s*$").Cast<Match>().Select(m=>m.Groups[1].Value));
    foreach(var flag in flags)if(material.HasProperty("_MZXUI_"+flag))material.SetFloat("_MZXUI_"+flag,keywords.Contains(flag+"_ON")?1:0);
    material.SetFloat("_MZXUITestTime",-1);EditorUtility.SetDirty(material);count++;
   }
   AssetDatabase.SaveAssets();return "Original UI effect flags connected on "+count+" materials";
  }
 }
}
