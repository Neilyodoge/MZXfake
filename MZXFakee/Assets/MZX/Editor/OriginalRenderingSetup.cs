using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using MZXFake.Rendering;

namespace MZXFake.Editor
{
    public static class OriginalRenderingSetup
    {
        private const string Generated = "Assets/MZX/Generated/Rendering/";
        private const string Art = "Assets/OriginalArt/";
        [Serializable] private sealed class Resource { public string source, guid; }
        [Serializable] private sealed class ResourceMap { public Resource[] assets; }
        [Serializable] private sealed class Parameter { public string name, kind, asset; public bool overrideState; public float number; public float[] vector; }
        [Serializable] private sealed class ComponentRow { public string type, source; public bool active; public Parameter[] parameters; }
        [Serializable] private sealed class VolumeRow { public string path; public bool isGlobal; public float priority, blendDistance, weight; public ComponentRow[] components; }
        [Serializable] private sealed class PropertyRow { public string name; public int type; }
        [Serializable] private sealed class MaterialRow { public string day, night; public PropertyRow[] properties; }
        [Serializable] private sealed class Key { public float time, value, inSlope, outSlope, inWeight, outWeight; public int weightedMode; }
        [Serializable] private sealed class LightRow { public string path, volumePath; public float intensity; }
        [Serializable] private sealed class SunRow { public string path; public Vector3 dayAngleOffset, nightAngleOffset; public Key[] keys; public LightRow[] lights; }
        [Serializable] private sealed class EffectRow { public string day, night; }
        [Serializable] private sealed class RoomRow
        {
            public string id, skybox, sourceSha256;
            public bool isDayOnStart, setDayWhenSafe, fogEnabled;
            public float smoothTime;
            public int ambientMode, fogMode;
            public OriginalRoomRendering.EnvironmentData day, night;
            public VolumeRow[] volumes; public MaterialRow[] materialAnimations;
            public SunRow[] sunControllers; public EffectRow[] effects;
        }
        [Serializable] private sealed class Schema { public RoomRow[] rooms; }
        [Serializable] private sealed class MaterialAudit { public string path, shader, mainTexture; public bool particle; public int sourceBlend, destinationBlend, queue; }
        [Serializable] private sealed class MaterialReport { public MaterialAudit[] materials; public string[] unresolvedTextures; public int generatedCopies; }
        private static Dictionary<string,string> resourceGuids;
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private static void Prepare()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Rendering setup requires edit mode");
            Directory.CreateDirectory(Generated);
            if (resourceGuids==null) resourceGuids=JsonUtility.FromJson<ResourceMap>(File.ReadAllText("Research/rendering-resource-guid-map.json")).assets.ToDictionary(x=>x.source,x=>x.guid);
        }
        private static T Load<T>(string source) where T:UnityEngine.Object
        {
            if (string.IsNullOrEmpty(source)) return null;
            var result=AssetDatabase.LoadAssetAtPath<T>(Art+source);
            if (result==null && resourceGuids.TryGetValue(source,out var guid)) result=AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            return result;
        }
        private static float Value(Material m, string name, float fallback=0) => m.HasProperty(name)?m.GetFloat(name):fallback;
        private static void Set(Material m,string name,float value) { if(m.HasProperty(name))m.SetFloat(name,value); }
        private static void Keyword(Material m,string name,bool enabled) { if(enabled)m.EnableKeyword(name);else m.DisableKeyword(name); }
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
                string relative=path.Substring(Art.Length);string rawPath="Research/RecoveredProject_Unity2022/ExportedProject/Assets/"+relative;
                if(!File.Exists(rawPath))
                {
                    var entry=resourceGuids.FirstOrDefault(k=>k.Value==guid); if(entry.Key!=null)rawPath="Research/RecoveredProject_Unity2022/ExportedProject/Assets/"+entry.Key;
                }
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
                    if(match.Groups[2].Success){texture=AssetDatabase.LoadAssetAtPath<Texture>(AssetDatabase.GUIDToAssetPath(match.Groups[2].Value));if(texture==null && match.Groups[2].Value=="0000000000000000f000000000000000" && match.Value.Contains("fileID: 10300,"))texture=Texture2D.whiteTexture;if(texture==null)missing.Add(path+":"+key+":"+match.Groups[2].Value);}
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
                bool particle=m.shader.name.Contains("Telegraph") || m.shader.name.Contains("Particles") || m.shader.name.Contains("Particle") || m.shader.name.Contains("Shader Graphs_") || m.shader.name.Contains("IntegradedEffect") || m.shader.name.Contains("UberFX") || m.shader.name.Contains("dissolveparticle") || m.shader.name.Contains("Hovl_");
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
                bool clip=Value(m,"_AlphaClip")>.5f;Keyword(m,"_ALPHATEST_ON",clip);
                Keyword(m,"_NORMALMAP",TextureFor(m,"_BumpMap")!=null);
                Keyword(m,"_OCCLUSIONMAP",TextureFor(m,"_OcclusionMap")!=null);
                Keyword(m,"_METALLICSPECGLOSSMAP",TextureFor(m,"_MetallicGlossMap","_SpecGlossMap")!=null);
                Keyword(m,"_EMISSION",Regex.IsMatch(raw,@"(?m)^\s*- _EMISSION\s*$"));
                Keyword(m,"_SPECULARHIGHLIGHTS_OFF",Value(m,"_SpecularHighlights",1)<.5f);
                Keyword(m,"_ENVIRONMENTREFLECTIONS_OFF",Value(m,"_EnvironmentReflections",1)<.5f);
                var queueMatch=Regex.Match(raw,@"m_CustomRenderQueue: (-?\d+)");int queue=queueMatch.Success?int.Parse(queueMatch.Groups[1].Value):-1;
                m.renderQueue=queue>=0?queue:(particle || Value(m,"_Surface")>.5f?3000:clip?2450:2000);
                if(m.shader.name.Contains("GalaxyMaterialSkybox")){m.renderQueue=1000;m.SetOverrideTag("RenderType","Background");}
                else m.SetOverrideTag("RenderType",particle?"Transparent":clip?"TransparentCutout":"Opaque");
                EditorUtility.SetDirty(m);rows.Add(new MaterialAudit{path=path,shader=m.shader.name,mainTexture=primary!=null?AssetDatabase.GetAssetPath(primary):"",particle=particle,sourceBlend=src,destinationBlend=dst,queue=m.renderQueue});
            }
            // Previous visual copies carried flattened materials. Restore their actual source properties.
            int generated=0;
            foreach(var guid in onlyPaths==null?AssetDatabase.FindAssets("t:Material",new[]{"Assets/MZX/Generated"}):Array.Empty<string>())
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);var id=Regex.Match(Path.GetFileName(path),@"[0-9a-f]{32}");if(!id.Success)continue;
                var original=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(id.Value));var copy=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(original==null || copy==null || original==copy || !original.shader.name.StartsWith("MZX Restored/"))continue;
                copy.shader=original.shader;copy.CopyPropertiesFromMaterial(original);EditorUtility.SetDirty(copy);generated++;
            }
            AssetDatabase.SaveAssets();File.WriteAllText(onlyPaths==null?"Research/rendering-material-restoration.json":"Research/forest-boss-material-restoration.json",JsonUtility.ToJson(new MaterialReport{materials=rows.ToArray(),unresolvedTextures=missing.ToArray(),generatedCopies=generated},true));
            return "Restored "+rows.Count+" original materials, "+generated+" visual copies; unresolved textures="+missing.Count;
        }
        private static VolumeProfile Profile(ComponentRow[] rows)
        {
            string key=string.Join("|",rows.Select(r=>r.source));
            using(var hash=System.Security.Cryptography.SHA256.Create())key=BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(key))).Replace("-","").Substring(0,24);
            string path=Generated+"Profile_"+key+".asset";var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if(profile==null){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,path);}
            foreach(var row in rows)
            {
                Type type=row.type=="OriginalDewPostProcessing" || row.type=="CustomEffectComponent"?typeof(OriginalDewPostProcessing):row.type=="Sharpen"?typeof(OriginalSharpen):row.type=="Refraction"?typeof(OriginalRefraction):typeof(Bloom).Assembly.GetType("UnityEngine.Rendering.Universal."+row.type);
                if(type==null || !typeof(VolumeComponent).IsAssignableFrom(type))continue;
                var component=profile.components.FirstOrDefault(c=>c.GetType()==type);if(component==null){component=profile.Add(type,false);AssetDatabase.AddObjectToAsset(component,profile);}component.active=row.active;
                foreach(var parameter in row.parameters)
                {
                    var field=type.GetField(parameter.name,BindingFlags.Public|BindingFlags.Instance);if(field==null)continue;
                    var volumeParameter=field.GetValue(component) as VolumeParameter;if(volumeParameter==null)continue;volumeParameter.overrideState=parameter.overrideState;
                    var value=volumeParameter.GetType().GetProperty("value");if(value==null)continue;Type target=value.PropertyType;object result=null;
                    if(parameter.kind=="texture")result=Load<Texture>(parameter.asset);
                    else if(parameter.kind=="color")result=new Color(parameter.vector[0],parameter.vector[1],parameter.vector[2],parameter.vector[3]);
                    else if(parameter.kind=="vector")
                    {
                        var v=parameter.vector;if(target==typeof(Vector2))result=new Vector2(v[0],v[1]);else if(target==typeof(Vector3))result=new Vector3(v[0],v[1],v[2]);else result=new Vector4(v[0],v[1],v[2],v[3]);
                    }
                    else if(target.IsEnum)result=Enum.ToObject(target,Mathf.RoundToInt(parameter.number));
                    else if(target==typeof(bool))result=parameter.number>.5f;
                    else result=Convert.ChangeType(parameter.number,target,Invariant);
                    value.SetValue(volumeParameter,result);EditorUtility.SetDirty(component);
                }
            }
            EditorUtility.SetDirty(profile);return profile;
        }
        private static Transform Find(GameObject root,string path)
        { return string.IsNullOrEmpty(path)?null:FindNamedPath(root.transform,path); }
        private static Transform FindNamedPath(Transform root,string path)
        {
            foreach(Transform child in root)
            {
                if(path==child.name)return child;
                if(path.StartsWith(child.name+"/",StringComparison.Ordinal))
                {var result=FindNamedPath(child,path.Substring(child.name.Length+1));if(result!=null)return result;}
            }
            return null;
        }
        public static string ConnectRoom(int index)
        {
            Prepare();var row=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/rendering-source-schema.json")).rooms[index];
            string path="Assets/MZX/Generated/Rooms/"+row.id+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var component=root.GetComponent<OriginalRoomRendering>()??root.AddComponent<OriginalRoomRendering>();
                component.day=row.day;component.night=row.night;component.isDayOnStart=row.isDayOnStart;component.setDayWhenSafe=row.setDayWhenSafe;component.smoothTime=row.smoothTime;component.ambientMode=(AmbientMode)row.ambientMode;component.fogEnabled=row.fogEnabled;component.fogMode=(FogMode)row.fogMode;component.skybox=Load<Material>(row.skybox);
                int volumes=0;
                foreach(var volume in row.volumes)
                {
                    var target=Find(root,volume.path);if(target==null)throw new Exception(row.id+" missing volume "+volume.path);
                    var v=target.GetComponent<Volume>()??target.gameObject.AddComponent<Volume>();v.isGlobal=volume.isGlobal;v.priority=volume.priority;v.blendDistance=volume.blendDistance;v.weight=volume.weight;v.sharedProfile=Profile(volume.components);
                    if(v.sharedProfile.TryGet<DepthOfField>(out var dof) && dof.focusDistance.overrideState && target.GetComponent<OriginalDynamicFocus>()==null)target.gameObject.AddComponent<OriginalDynamicFocus>();volumes++;
                }
                component.suns=row.sunControllers.Select(s=>new OriginalRoomRendering.SunController{root=Find(root,s.path),dayAngleOffset=s.dayAngleOffset,nightAngleOffset=s.nightAngleOffset,curve=new AnimationCurve(s.keys.Select(k=>new Keyframe(k.time,k.value,k.inSlope,k.outSlope,k.inWeight,k.outWeight){weightedMode=(WeightedMode)k.weightedMode}).ToArray()),lights=s.lights.Select(l=>new OriginalRoomRendering.LightEntry{light=Find(root,l.path)?.GetComponent<Light>(),volume=Find(root,l.volumePath)?.GetComponent<Volume>(),intensity=l.intensity}).ToArray()}).ToArray();
                component.materials=row.materialAnimations.Select(m=>new OriginalRoomRendering.MaterialAnimation{day=Load<Material>(m.day),night=Load<Material>(m.night),properties=m.properties.Select(p=>new OriginalRoomRendering.Property{name=p.name,type=p.type}).ToArray()}).ToArray();
                component.toDay=row.effects.Select(e=>Find(root,e.day)?.gameObject).Where(g=>g!=null).ToArray();component.toNight=row.effects.Select(e=>Find(root,e.night)?.gameObject).Where(g=>g!=null).ToArray();
                if(root.GetComponent<OriginalParticleStreams>()==null)root.AddComponent<OriginalParticleStreams>();
                int streams=0;
                foreach(var renderer in root.GetComponentsInChildren<ParticleSystemRenderer>(true))
                {
                    var list=new List<ParticleSystemVertexStream>();renderer.GetActiveVertexStreams(list);float packing=list.Contains(ParticleSystemVertexStream.UV2)?1:0;
                    var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);block.SetFloat("_MZXHasUV2",packing);renderer.SetPropertyBlock(block);streams++;
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);AssetDatabase.SaveAssets();return row.id+": "+volumes+" volumes, "+component.materials.Length+" material animations, "+streams+" particle streams";
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        public static string ConfigurePipeline()
        {
            Prepare();var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/MZX/Generated/CombatURP.asset");var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/MZX/Generated/CombatRenderer.asset");
            pipeline.supportsHDR=true;pipeline.supportsCameraDepthTexture=true;pipeline.supportsCameraOpaqueTexture=true;
            pipeline.shadowCascadeCount=2;pipeline.maxAdditionalLightsCount=8;
            var pipelineSerialized=new SerializedObject(pipeline);pipelineSerialized.FindProperty("m_SoftShadowsSupported").boolValue=true;pipelineSerialized.FindProperty("m_AdditionalLightsRenderingMode").intValue=(int)LightRenderingMode.PerPixel;pipelineSerialized.FindProperty("m_AdditionalLightShadowsSupported").boolValue=true;pipelineSerialized.ApplyModifiedPropertiesWithoutUndo();
            var serialized=new SerializedObject(renderer);var post=serialized.FindProperty("postProcessData");post.objectReferenceValue=AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");serialized.ApplyModifiedPropertiesWithoutUndo();
            var feature=renderer.rendererFeatures.OfType<OriginalDewPostFeature>().FirstOrDefault();
            if(feature==null){feature=ScriptableObject.CreateInstance<OriginalDewPostFeature>();feature.name="Original Dew Fog and Outline";AssetDatabase.AddObjectToAsset(feature,renderer);renderer.rendererFeatures.Add(feature);}
            feature.shader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/MZX/Rendering/Shaders/OriginalDewPost.shader");feature.SetActive(true);feature.Create();EditorUtility.SetDirty(feature);EditorUtility.SetDirty(renderer);EditorUtility.SetDirty(pipeline);
            var current=EditorSceneManager.GetActiveScene();
            foreach(var scenePath in new[]{"Assets/MZX/Scenes/WorldPrototype.unity","Assets/MZX/Scenes/CombatPrototype.unity"})
            {
                var scene=scenePath==current.path?current:EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Additive);
                foreach(var camera in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Camera>(true)))
                {
                    camera.allowHDR=true;camera.clearFlags=CameraClearFlags.Skybox;var data=camera.GetUniversalAdditionalCameraData();data.renderPostProcessing=true;data.requiresDepthTexture=true;data.requiresColorTexture=true;data.volumeLayerMask=~0;data.volumeTrigger=camera.transform;
                }
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);if(scene!=current)EditorSceneManager.CloseScene(scene,true);
            }
            AssetDatabase.SaveAssets();return "HDR, depth, opaque scene texture, original Volume profiles, fog/outline and URP post processing connected";
        }
        public static string ConnectEffectStreams()
        {
            Prepare();int connected=0;
            foreach(var guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/MZX/Generated"}))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);if(path.Contains("/Rooms/"))continue;
                var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if(asset.GetComponent<OriginalParticleStreams>()!=null || !asset.GetComponentsInChildren<ParticleSystemRenderer>(true).Any(r=>r.sharedMaterials.Any(m=>m!=null && m.HasProperty("_MZXHasUV2"))))continue;
                var copy=PrefabUtility.LoadPrefabContents(path);
                try{copy.AddComponent<OriginalParticleStreams>();PrefabUtility.SaveAsPrefabAsset(copy,path);connected++;}
                finally{PrefabUtility.UnloadPrefabContents(copy);}
            }
            AssetDatabase.SaveAssets();return "Original particle stream packing connected to "+connected+" visual prefabs";
        }
        public static string PrepareRenderingVerification()
        {
            Prepare();Directory.CreateDirectory("Assets/MZX/Resources");string path="Assets/MZX/Resources/MZXRenderingVerification.asset";
            var catalogue=AssetDatabase.LoadAssetAtPath<OriginalRenderingVerificationAssets>(path);if(catalogue==null){catalogue=ScriptableObject.CreateInstance<OriginalRenderingVerificationAssets>();AssetDatabase.CreateAsset(catalogue,path);}
            catalogue.materials=AssetDatabase.FindAssets("t:Material",new[]{Art.TrimEnd('/')}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).Where(m=>m!=null&&m.shader!=null&&(m.shader.name.StartsWith("MZX Restored/")||m.shader.name=="Quibli/Skybox")).GroupBy(m=>m.shader.name).Select(g=>g.OrderByDescending(m=>TextureFor(m,"_MVMainMask","_FBMainMask","_MainMask","_MainTex","Main_tex","Texture2D_F593E37E","_BaseMap")!=null).First()).ToArray();
            string[] names={"At_Mon_Forest_Hound_ChargeEffect","At_Mon_Forest_SpiderSpitter_MeleeEffect","At_Mon_Forest_Treant_PowerBombEffect","BuildGem10castEffect","BuildGem12hitEffect","BuildGem13fxActivate"};
            catalogue.effects=names.Select(n=>AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MZX/Generated/Gameplay/"+n+".prefab")).Where(p=>p!=null && p.GetComponentsInChildren<Renderer>(true).Length>0).ToArray();
            EditorUtility.SetDirty(catalogue);AssetDatabase.SaveAssets();return "Verification includes "+catalogue.materials.Length+" original shader families and "+catalogue.effects.Length+" original effects";
        }
    }
}
