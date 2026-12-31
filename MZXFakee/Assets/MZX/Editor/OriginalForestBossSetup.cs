using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using MZXFake.Gameplay;
using MZXFake.Rendering;
namespace MZXFake.Editor
{
    public static class OriginalForestBossSetup
    {
        private const string Generated="Assets/MZX/Generated/ForestBoss/",Art="Assets/OriginalArt/";
        [Serializable] private sealed class AnimRow {public string path;public float start,end,duration;public int ease;}
        [Serializable] private sealed class AnimSet {public string key;public AnimRow[] entries;}
        [Serializable] private sealed class EffectRow {public string key,path;}
        [Serializable] private sealed class RangeRow {public string key;public BossRange data;}
        [Serializable] private sealed class ConfigRow {public float cooldown,channel,postDelay,range;public string instance;public AnimRow[] start,end;}
        [Serializable] private sealed class AbilityRow {public string id,source;public BossValue[] values;public EffectRow[] effects;public AnimSet[] animations;public RangeRow[] ranges;public ConfigRow[] configs;public string[] summons;}
        [Serializable] private sealed class Schema {public float startCooldown,delayedChance,attackDamage,abilityPower;public AbilityRow[] abilities;}
        [Serializable] private sealed class FXControl {public string source,path,type;public float duration,width,height;public int animateX,animateY,position,offset,rotation;public int adjustSimulationSpeed;public Vector3 initialPosition;public Quaternion initialRotation;public string[] whites,reds,outers,inners;}
        [Serializable] private sealed class FXControls {public FXControl[] controls;}
        private static FXControl[] controls;
        private static Transform Relative(Transform copy,string rootPath,string fullPath)=>fullPath==rootPath?copy:copy.Find(fullPath.Substring(rootPath.Length+1));
        private static BossAnimation Animation(AnimRow a)
        {
            var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+a.path);if(clip==null)throw new Exception("Missing original boss animation "+a.path);
            return new BossAnimation{clip=clip,start=a.start,end=a.end,duration=a.duration,ease=a.ease};
        }
        private static GameObject Effect(AbilityRow row,EffectRow effect)
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Art+row.source);if(asset==null)throw new Exception("Missing boss art "+row.source);
            string path=effect.path.StartsWith(asset.name+"/")?effect.path.Substring(asset.name.Length+1):effect.path;
            var target=effect.path==asset.name?asset.transform:asset.transform.Find(path);if(target==null)throw new Exception("Missing boss effect "+effect.path);
            var copy=UnityEngine.Object.Instantiate(target.gameObject);copy.name=row.id+"_"+effect.key;copy.transform.SetParent(null,false);copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;copy.SetActive(true);
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))
            {GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);foreach(var c in t.GetComponents<Collider>())UnityEngine.Object.DestroyImmediate(c);foreach(var c in t.GetComponents<Rigidbody>())UnityEngine.Object.DestroyImmediate(c);}
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.playOnAwake=true;}
            foreach(var control in controls.Where(c=>c.source==row.source && (c.path==effect.path || c.path.StartsWith(effect.path+"/"))))
            {
                var node=Relative(copy.transform,effect.path,control.path);
                if(control.type=="BoxTelegraphController")
                {
                    var box=node.gameObject.AddComponent<OriginalBossBoxTelegraph>();box.duration=control.duration;box.width=control.width;box.height=control.height;box.animateX=control.animateX;box.animateY=control.animateY;
                    box.whites=control.whites.Select(p=>Relative(copy.transform,effect.path,p).GetComponent<SpriteRenderer>()).ToArray();box.reds=control.reds.Select(p=>Relative(copy.transform,effect.path,p).GetComponent<SpriteRenderer>()).ToArray();box.outers=control.outers.Select(p=>Relative(copy.transform,effect.path,p).GetComponent<SpriteRenderer>()).ToArray();box.inners=control.inners.Select(p=>Relative(copy.transform,effect.path,p).GetComponent<SpriteRenderer>()).ToArray();
                }
                else
                {
                    var cast=node.gameObject.AddComponent<OriginalBossCastTelegraph>();cast.position=control.position;cast.offset=control.offset;cast.rotation=control.rotation;cast.adjustSimulationSpeed=control.adjustSimulationSpeed!=0;cast.initialPosition=control.initialPosition;cast.initialRotation=control.initialRotation;
                }
            }
            if(copy.GetComponent<OriginalParticleStreams>()==null)copy.AddComponent<OriginalParticleStreams>();
            var prefab=PrefabUtility.SaveAsPrefabAsset(copy,Generated+copy.name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return prefab;
        }
        public static string Prepare()
        {
            Directory.CreateDirectory(Generated);controls=JsonUtility.FromJson<FXControls>(File.ReadAllText("Research/forest-boss-fx-controls.json")).controls;var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/forest-boss-combat-schema.json"));
            var catalog=AssetDatabase.LoadAssetAtPath<ForestBossCatalog>(Generated+"ForestBossCatalog.asset");if(catalog==null){catalog=ScriptableObject.CreateInstance<ForestBossCatalog>();AssetDatabase.CreateAsset(catalog,Generated+"ForestBossCatalog.asset");}
            catalog.startCooldown=schema.startCooldown;catalog.delayedChance=schema.delayedChance;catalog.attackDamage=schema.attackDamage;catalog.abilityPower=schema.abilityPower;
            catalog.abilities=schema.abilities.Select(a=>new BossAbility{id=a.id,source=a.source,values=a.values,summons=a.summons,
                effects=a.effects.Select(e=>new BossEffect{key=e.key,prefab=Effect(a,e)}).ToArray(),
                animations=a.animations.Select(s=>new BossAnimationSet{key=s.key,entries=s.entries.Select(Animation).ToArray()}).ToArray(),
                ranges=a.ranges.Select(r=>new BossRangeEntry{key=r.key,range=r.data}).ToArray(),
                configs=a.configs.Select(c=>new BossTriggerConfig{cooldown=c.cooldown,channel=c.channel,postDelay=c.postDelay,range=c.range,instance=c.instance,start=c.start.Select(Animation).ToArray(),end=c.end.Select(Animation).ToArray()}).ToArray()}).ToArray();
            var monsters=AssetDatabase.LoadAssetAtPath<ForestGameplayCatalog>("Assets/MZX/Generated/Gameplay/ForestGameplayCatalog.asset");var boss=monsters.monsters.First(m=>m.kind==ForestMonsterKind.BossDemon);var root=PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(boss.prefab));
            try{var controller=root.GetComponent<OriginalForestBoss>()??root.AddComponent<OriginalForestBoss>();controller.catalog=catalog;root.GetComponent<MZXFake.Combat.CombatEntity>().crowdControlImmune=true;PrefabUtility.SaveAsPrefabAsset(root,AssetDatabase.GetAssetPath(boss.prefab));}
            finally{PrefabUtility.UnloadPrefabContents(root);}
            EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();return "Prepared "+catalog.abilities.Length+" original boss triggers/instances; "+catalog.abilities.Sum(a=>a.effects.Length)+" original FX; normal and hard pools";
        }
        public static string RestoreNewMaterials()
        {
            var json=File.ReadAllText("Research/forest-boss-art-manifest.json");var matches=System.Text.RegularExpressions.Regex.Matches(json,"\"source\": \"([^\"]+\\.mat)\"");
            var paths=matches.Cast<System.Text.RegularExpressions.Match>().Select(m=>Art+m.Groups[1].Value).ToArray();return OriginalRenderingSetup.RestoreMaterials(paths);
        }
        public static string Build(bool world)
        {
            string scene=world?OriginalWorldSetup.ScenePath:OriginalCombatSetup.ScenePath,name=world?"WorldPrototype":"CombatPrototype";
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{scene},locationPathName="Builds/"+name+"/"+name+".exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            var summary=report.summary;var result=JsonUtility.ToJson(new BuildResult{utc=DateTime.UtcNow.ToString("o"),result=summary.result.ToString(),errors=summary.totalErrors,warnings=summary.totalWarnings,bytes=summary.totalSize,seconds=summary.totalTime.TotalSeconds},true);
            File.WriteAllText("Research/forest-boss-"+(world?"world":"combat")+"-build-report.json",result);return result;
        }
        [Serializable] private sealed class BuildResult {public string utc,result;public int errors,warnings;public ulong bytes;public double seconds;}
    }
}

