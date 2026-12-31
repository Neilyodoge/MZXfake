using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using MZXFake.Gameplay;
using MZXFake.Combat;
using MZXFake.Rendering;
namespace MZXFake.Editor
{
    public static class OriginalHysteriaSetup
    {
        private const string Art="Assets/OriginalArt/",Generated="Assets/MZX/Generated/Hysteria/";
        [Serializable] private sealed class AnimationRow {public string path;public float start,end,duration;public int ease;}
        [Serializable] private sealed class AnimationSet {public string key;public AnimationRow[] entries;}
        [Serializable] private sealed class EffectRow {public string key,source,path;}
        [Serializable] private sealed class Schema {public string title,description,icon,sourceSkill;public float cooldown,channel,duration,interval,damageDelay,adFactor,damageScaling,healAD,healScaling,healThreshold,healAmp,procCoefficient,dashDistance,dashDuration,knockbackDistance,knockbackDuration,closeKnockbackMultiplier,closeKnockbackDistance,dropChance;public int rarity,forestLevelMin,forestLevelMax;public BossRange range;public EffectRow[] effects;public AnimationSet[] animations;}
        [Serializable] private sealed class CurveKey {public float time,value,inSlope,outSlope,inWeight,outWeight;public int weightedMode;}
        [Serializable] private sealed class ParameterRow {public string name,kind;public bool overrideState,loop;public float number,zeroValue,range;public float[] vector;public CurveKey[] keys;}
        [Serializable] private sealed class ComponentRow {public string type;public bool active;public ParameterRow[] parameters;}
        [Serializable] private sealed class FXControl {public string effect,path,type,profile;public int isLoop,position,offset,rotation,animateIntensity,animateRange;public float delay,startTime,sustainTime,decayTime,intensityMultiplier,rangeMultiplier,targetStrength,priority,blendDistance,weight,volumeMultiplier,pitchMultiplier;public string[] clips;public ComponentRow[] components;}
        [Serializable] private sealed class Controls {public FXControl[] controls;}
        private static FXControl[] controls;
        private static GameObject Effect(EffectRow e)
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Art+e.source);if(asset==null)throw new Exception("Missing original Hysteria art "+e.source);
            var target=e.path==asset.name?asset.transform:asset.transform.Find(e.path.Substring(asset.name.Length+1));if(target==null)throw new Exception(e.path);
            var copy=UnityEngine.Object.Instantiate(target.gameObject);copy.name=e.key.Replace('.','_');copy.transform.SetParent(null,false);copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;copy.SetActive(true);
            foreach(var t in copy.GetComponentsInChildren<Transform>(true)){GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);foreach(var c in t.GetComponents<Collider>())UnityEngine.Object.DestroyImmediate(c);foreach(var c in t.GetComponents<Rigidbody>())UnityEngine.Object.DestroyImmediate(c);}
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.playOnAwake=true;}
            foreach(var c in controls.Where(c=>c.effect==e.key))
            {
                var node=c.path==e.path?copy.transform:copy.transform.Find(c.path.Substring(e.path.Length+1));if(node==null)throw new Exception(c.path);
                if(c.type=="Volume")
                {
                    var old=node.GetComponent<Volume>();if(old!=null)UnityEngine.Object.DestroyImmediate(old);
                    var volume=node.gameObject.AddComponent<Volume>();volume.isGlobal=true;volume.priority=c.priority;volume.blendDistance=c.blendDistance;volume.weight=0;
                    string profilePath=Generated+Path.GetFileName(c.profile);var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
                    if(profile==null){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,profilePath);}
                    foreach(var component in profile.components.ToArray())if(component!=null)UnityEngine.Object.DestroyImmediate(component,true);profile.components.Clear();
                    foreach(var component in c.components)
                    {
                        var type=typeof(UniversalRenderPipelineAsset).Assembly.GetType("UnityEngine.Rendering.Universal."+component.type);if(type==null || !typeof(VolumeComponent).IsAssignableFrom(type))continue;
                        var instance=profile.Add(type,false);instance.active=component.active;AssetDatabase.AddObjectToAsset(instance,profile);
                        foreach(var parameter in component.parameters)
                        {
                            var field=type.GetField(parameter.name);var vp=field?.GetValue(instance) as VolumeParameter;if(vp==null)continue;vp.overrideState=parameter.overrideState;var property=vp.GetType().GetProperty("value");object result=null;
                            if(parameter.kind=="color")result=new Color(parameter.vector[0],parameter.vector[1],parameter.vector[2],parameter.vector[3]);
                            else if(parameter.kind=="vector")result=new Vector2(parameter.vector[0],parameter.vector[1]);
                            else if(parameter.kind=="curve"){var keys=parameter.keys.Select(k=>new Keyframe(k.time,k.value,k.inSlope,k.outSlope,k.inWeight,k.outWeight){weightedMode=(WeightedMode)k.weightedMode}).ToArray();result=new TextureCurve(new AnimationCurve(keys),parameter.zeroValue,parameter.loop,new Vector2(0,parameter.range));}
                            else if(property.PropertyType==typeof(bool))result=parameter.number>.5f;
                            else result=Convert.ChangeType(parameter.number,property.PropertyType,System.Globalization.CultureInfo.InvariantCulture);
                            property.SetValue(vp,result);
                        }
                        EditorUtility.SetDirty(instance);
                    }
                    EditorUtility.SetDirty(profile);volume.sharedProfile=profile;node.gameObject.layer=0;
                }
                else if(c.type=="FxPointLight" || c.type=="FxVolume")
                {var envelope=node.gameObject.AddComponent<OriginalHysteriaEnvelope>();envelope.loop=c.isLoop!=0;envelope.delay=c.delay;envelope.startTime=c.startTime;envelope.sustainTime=c.sustainTime;envelope.decayTime=c.decayTime;envelope.animateIntensity=c.animateIntensity!=0;envelope.animateRange=c.animateRange!=0;envelope.intensityMultiplier=c.intensityMultiplier;envelope.rangeMultiplier=c.rangeMultiplier;envelope.targetStrength=c.targetStrength;}
                else if(c.type=="FxAttachToEntity")
                {var attachment=node.gameObject.AddComponent<OriginalHysteriaAttachment>();attachment.position=c.position;attachment.offset=c.offset;attachment.rotation=c.rotation;}
                else if(c.type=="DewAudioSource" && c.clips?.Length>0)
                {var audio=node.GetComponent<AudioSource>()??node.gameObject.AddComponent<AudioSource>();audio.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Art+c.clips[0]);audio.playOnAwake=true;audio.loop=c.isLoop!=0;audio.volume=Mathf.Clamp01(c.volumeMultiplier);audio.pitch=c.pitchMultiplier;audio.spatialBlend=1;audio.maxDistance=30;}
            }
            copy.AddComponent<OriginalParticleStreams>();var prefab=PrefabUtility.SaveAsPrefabAsset(copy,Generated+copy.name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return prefab;
        }
        public static string Prepare()
        {
            Directory.CreateDirectory(Generated);var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/hysteria-schema.json"));controls=JsonUtility.FromJson<Controls>(File.ReadAllText("Research/hysteria-fx-controls.json")).controls;
            var catalog=AssetDatabase.LoadAssetAtPath<HysteriaCatalog>(Generated+"HysteriaCatalog.asset");if(catalog==null){catalog=ScriptableObject.CreateInstance<HysteriaCatalog>();AssetDatabase.CreateAsset(catalog,Generated+"HysteriaCatalog.asset");}
            JsonUtility.FromJsonOverwrite(File.ReadAllText("Research/hysteria-schema.json"),catalog);
            catalog.effects=schema.effects.Select(e=>new BossEffect{key=e.key,prefab=Effect(e)}).ToArray();
            catalog.animations=schema.animations.Select(a=>new BossAnimationSet{key=a.key,entries=a.entries.Select(e=>new BossAnimation{clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+e.path),start=e.start,end=e.end,duration=e.duration,ease=e.ease}).ToArray()}).ToArray();
            if(catalog.animations.Any(a=>a.entries.Any(e=>e.clip==null)))throw new Exception("Missing original Hysteria animation");
            var memories=AssetDatabase.LoadAssetAtPath<MemoryCatalog>("Assets/MZX/Generated/Gameplay/MemoryCatalog.asset");if(memories==null)throw new Exception("Missing memory catalog");
            var definition=new MemoryDefinition{kind=MemoryKind.Hysteria,rarity=schema.rarity,hysteria=catalog,title=schema.title,description=schema.description,source=schema.sourceSkill,icon=AssetDatabase.LoadAssetAtPath<Sprite>(Art+schema.icon),cooldown=schema.cooldown,duration=schema.duration,windup=schema.channel,adFactor=schema.adFactor,damageScaling=schema.damageScaling,healFactor=schema.healAD,healScaling=schema.healScaling,element=CombatElement.Dark,procCoefficient=schema.procCoefficient};
            if(definition.icon==null)throw new Exception("Missing original Hysteria icon");int index=Array.FindIndex(memories.memories,m=>m.kind==MemoryKind.Hysteria);if(index<0)memories.memories=memories.memories.Concat(new[]{definition}).ToArray();else memories.memories[index]=definition;
            EditorUtility.SetDirty(catalog);EditorUtility.SetDirty(memories);AssetDatabase.SaveAssets();
            foreach(var scene in new[]{OriginalWorldSetup.ScenePath,OriginalCombatSetup.ScenePath})
            {EditorSceneManager.OpenScene(scene);var combat=UnityEngine.Object.FindObjectOfType<LacertaCombat>();if(combat==null)throw new Exception("Missing hero");if(combat.GetComponent<OriginalHysteria>()==null)combat.gameObject.AddComponent<OriginalHysteria>();var rewards=UnityEngine.Object.FindObjectOfType<BossRewardService>();if(rewards!=null)rewards.uniqueReward=catalog;EditorSceneManager.MarkSceneDirty(combat.gameObject.scene);EditorSceneManager.SaveScene(combat.gameObject.scene);}
            EditorSceneManager.OpenScene(OriginalWorldSetup.ScenePath);return "Hysteria: unique memory, seven original FX, four animation sets, soul drop and hero connected";
        }
        public static string RestoreNewMaterials()
        {var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/hysteria-schema.json"));var paths=schema.effects.Select(e=>Art+e.source).Distinct().SelectMany(p=>AssetDatabase.GetDependencies(p,true)).Where(p=>p.EndsWith(".mat")).Distinct().ToArray();string sharedReport="Research/forest-boss-material-restoration.json";var previous=File.Exists(sharedReport)?File.ReadAllBytes(sharedReport):null;var result=OriginalRenderingSetup.RestoreMaterials(paths);File.Copy(sharedReport,"Research/hysteria-material-restoration.json",true);if(previous!=null)File.WriteAllBytes(sharedReport,previous);return result;}
        public static string Build(bool world,bool clean=false)
        {var result=OriginalDifficultySetup.Build(world,clean);File.WriteAllText("Research/hysteria-"+(world?"world":"combat")+"-build-report.json",result);return result;}
        public static string FixHUD()
        {var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();var rect=flow.hud.transform.Find("Playing View/OriginalRunDifficulty") as RectTransform;rect.anchoredPosition=new Vector2(30,-128);EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);return "Original difficulty HUD placed below room status";}
    }
}
