using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using MZXFake.Gameplay;
using MZXFake.World;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.Editor
{
    public static class OriginalSnowSetup
    {
        private const string Art="Assets/OriginalArt/",Generated="Assets/MZX/Generated/Snow/",UI="Assets/OriginalGameplayUI/";
        [Serializable] private sealed class AnimationSchema {public string path;public float start,end,speed,duration;}
        [Serializable] private sealed class ClipSchema {public string idle,run,hit,death;}
        [Serializable] private sealed class AbilitySchema {public string id,source,effectPath;public float cooldown,windup,duration,distance,radius,damageFactor;public AnimationSchema animation;}
        [Serializable] private sealed class MonsterSchema {public string id,kind,source,modelPath,attackSource,projectilePath,hitPath;public float abilityPower;public int monsterType;public SnowPoolEntry[] pool;public float health,damage,speed,radius,population,range,cooldown,windup,projectileSpeed,projectileRange;public ClipSchema clips;public AnimationSchema attack;public AbilitySchema[] specials;}
        [Serializable] private sealed class MonsterSchemas {public MonsterSchema[] monsters;}
        [Serializable] private sealed class AreaSchema {public string path,rule,spawnOverride;public Vector2[] polygon;public Vector3[] nodes;public int combat;public Vector2 addedDelay;}
        [Serializable] private sealed class BarrierSchema {public string path,openPath,closedPath;}
        [Serializable] private sealed class RoomSchema {public string id;public AreaSchema[] sections;public BarrierSchema[] barriers;public int inserted;}
        [Serializable] private sealed class EncounterSchemas {public RoomSchema[] rooms;public ForestSpawnRule[] rules;}

        [Serializable] private sealed class RefRow {public string source,guid;}
        [Serializable] private sealed class Refs {public RefRow[] assets;}
        private static T Load<T>(string source) where T:UnityEngine.Object
        {if(string.IsNullOrEmpty(source))return null;var result=AssetDatabase.LoadAssetAtPath<T>(Art+source);if(result!=null)return result;var r=JsonUtility.FromJson<Refs>(File.ReadAllText("Research/snow-resource-guid-map.json")).assets.FirstOrDefault(a=>a.source==source);return r==null?null:AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(r.guid));}
        [Serializable] private sealed class FxSchema {public string name,path;}
        [Serializable] private sealed class NamedClipSchema {public string name,path;public float start,end,duration,speed;}
        [Serializable] private sealed class AttackSchema {public string id,source;public float cooldown,windup,delay,range,damageFactor;public bool cold;public SnowNumber[] numbers;public SnowShape[] shapes;public FxSchema[] effects;public NamedClipSchema[] clips;public NamedClipSchema animation;}
        [Serializable] private sealed class AttackSchemas {public AttackSchema[] attacks;}
        private static SnowClip Clip(NamedClipSchema s)=>s==null?null:new SnowClip{name=s.name,clip=Load<AnimationClip>(s.path),trim=new Vector2(s.start,s.end),duration=s.duration,speed=s.speed>0?s.speed:1};
        public static string PrepareAttacks()
        {
            Directory.CreateDirectory(Generated);string path=Generated+"SnowCombatCatalog.asset";
            var catalog=AssetDatabase.LoadAssetAtPath<SnowCombatCatalog>(path);if(catalog==null){catalog=ScriptableObject.CreateInstance<SnowCombatCatalog>();AssetDatabase.CreateAsset(catalog,path);}
            var schema=JsonUtility.FromJson<AttackSchemas>(File.ReadAllText("Research/snow-attacks-schema.json"));
            catalog.attacks=schema.attacks.Select(s=>new SnowAttack{id=s.id,cooldown=s.cooldown,windup=s.windup,delay=s.delay,range=s.range,damageFactor=s.damageFactor,cold=s.cold,numbers=s.numbers,shapes=s.shapes??Array.Empty<SnowShape>(),animation=Clip(s.animation),clips=s.clips.Select(Clip).ToArray(),effects=s.effects.Select((f,i)=>new SnowVisual{name=f.name,prefab=Effect(s.source,f.path,s.id+"Fx"+i)}).ToArray()}).ToArray();
            var mons=JsonUtility.FromJson<MonsterSchemas>(File.ReadAllText("Research/snow-monsters-schema.json"));catalog.monsters=mons.monsters.Select(m=>new SnowMonsterPool{id=m.id,pool=m.pool}).ToArray();
            EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();return "Prepared "+catalog.attacks.Length+" source attack/instance configurations";
        }

        public static string RestoreSnowMaterials()
        {
            var paths=JsonUtility.FromJson<MonsterSchemas>(File.ReadAllText("Research/snow-monsters-schema.json")).monsters.Select(s=>Art+s.source).Concat(JsonUtility.FromJson<AttackSchemas>(File.ReadAllText("Research/snow-attacks-schema.json")).attacks.Select(s=>Art+s.source)).Concat(AssetDatabase.LoadAssetAtPath<OriginalRoomCatalog>("Assets/MZX/Generated/SnowRoomCatalog.asset").rooms.Select(r=>AssetDatabase.GetAssetPath(r.environment))).SelectMany(p=>AssetDatabase.GetDependencies(p,true)).Where(p=>p.EndsWith(".mat")).Distinct().ToArray();
            string audit="Research/forest-boss-material-restoration.json";var previous=File.Exists(audit)?File.ReadAllBytes(audit):null;
            string result=OriginalRenderingSetup.RestoreMaterials(paths);if(File.Exists(audit))File.Copy(audit,"Research/snow-material-restoration.json",true);if(previous!=null)File.WriteAllBytes(audit,previous);
            int count=0;
            foreach(var p in paths)
            {
                var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m==null || !m.shader.name.StartsWith("MZX Snow/"))continue;
                bool crystal=m.shader.name.Contains("Crystal") || m.shader.name.EndsWith("crystal");bool aurora=m.shader.name.Contains("NorthernLights");bool ice=m.shader.name.Contains("Ice/");
                string[] mains=aurora?new[]{"Texture2D_7F3EA9EE"}:ice?new[]{"_BaseColorMap","_BaseMap"}:crystal?new[]{"_Thickness","_MainTex"}:new[]{"_BaseMap","_MainTex"};
                string main=mains.FirstOrDefault(n=>m.HasProperty(n)&&m.GetTexture(n)!=null);if(main!=null){m.SetTexture("_SnowMain",m.GetTexture(main));m.SetTextureScale("_SnowMain",m.GetTextureScale(main));m.SetTextureOffset("_SnowMain",m.GetTextureOffset(main));}
                string tint=(aurora?new[]{"Color_A02DDA31"}:crystal?new[]{"_Ramp_Color_Tint","_Color"}:new[]{"_BaseColor","_Color"}).FirstOrDefault(m.HasProperty);if(tint!=null)m.SetColor("_SnowTint",m.GetColor(tint));
                string noise=(aurora?new[]{"Texture2D_F014B879"}:new[]{"_CustomVolumeNoise","_CutoutNoise"}).FirstOrDefault(n=>m.HasProperty(n)&&m.GetTexture(n)!=null);if(noise!=null)m.SetTexture("_SnowNoise",m.GetTexture(noise));
                string normal=new[]{"_NormalMap","_SurfaceNormal","_BumpMap"}.FirstOrDefault(n=>m.HasProperty(n)&&m.GetTexture(n)!=null);if(normal!=null){m.SetTexture("_SnowNormal",m.GetTexture(normal));m.SetFloat("_SnowNormalStrength",m.HasProperty("_SurfaceNormalStrength")?m.GetFloat("_SurfaceNormalStrength"):m.HasProperty("_BumpScale")?m.GetFloat("_BumpScale"):1);}
                if(m.HasProperty("_Ramp")&&m.GetTexture("_Ramp")!=null)m.SetTexture("_SnowRamp",m.GetTexture("_Ramp"));
                m.SetFloat("_SnowMode",aurora?3:crystal?2:ice?1:0);m.SetFloat("_SnowSmoothness",m.HasProperty("_Smoothness")?m.GetFloat("_Smoothness"):.5f);
                m.SetFloat("_SnowEmission",aurora?m.HasProperty("_Multiplier")?m.GetFloat("_Multiplier"):1:crystal?m.HasProperty("_Final_Power")?m.GetFloat("_Final_Power"):1:0);
                m.SetFloat("_SnowRefraction",ice||crystal?1:0);m.SetFloat("_SnowOpacity",ice||crystal?.65f:1);m.SetFloat("_SnowSpeed",m.HasProperty("Vector1_3D851659")?m.GetFloat("Vector1_3D851659"):.1f);EditorUtility.SetDirty(m);count++;
            }
            AssetDatabase.SaveAssets();return result+"; "+count+" new ice/crystal/aurora source materials adapted";
        }
        public static string AttachScene()
        {
            var run=UnityEngine.Object.FindObjectOfType<WorldRun>();if(run==null)throw new Exception("Open WorldPrototype first");
            run.forestCatalog=run.catalog;run.forestGameplay=run.encounter.catalog;
            run.snowCatalog=AssetDatabase.LoadAssetAtPath<OriginalRoomCatalog>("Assets/MZX/Generated/SnowRoomCatalog.asset");run.snowGameplay=AssetDatabase.LoadAssetAtPath<ForestGameplayCatalog>(Generated+"SnowGameplayCatalog.asset");
            var growth=run.flow.growthCatalog;growth.monsterTypes=growth.monsterTypes.Take(6).Concat(JsonUtility.FromJson<MonsterSchemas>(File.ReadAllText("Research/snow-monsters-schema.json")).monsters.Select(s=>s.monsterType)).ToArray();EditorUtility.SetDirty(growth);
            EditorSceneManager.MarkSceneDirty(run.gameObject.scene);EditorSceneManager.SaveScene(run.gameObject.scene);AssetDatabase.SaveAssets();return "Forest to snow progression attached; "+run.snowCatalog.rooms.Length+" new rooms";
        }

        private static Transform Relative(Transform root,string path)
        {
            if(string.IsNullOrEmpty(path))return null;
            if(path==root.name)return root;
            if(path.StartsWith(root.name+"/"))path=path.Substring(root.name.Length+1);
            var found=root.Find(path);if(found==null && path.Contains("/"))found=root.Find(path.Substring(path.IndexOf('/')+1));return found;
        }
        private static void CleanModel(GameObject root)
        {
            // Only newly generated visual-only copies are cleaned. Original room components are retained.
            foreach(var t in root.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);t.gameObject.layer=0;
                foreach(var c in t.GetComponents<Collider>())UnityEngine.Object.DestroyImmediate(c);
                foreach(var c in t.GetComponents<Rigidbody>())UnityEngine.Object.DestroyImmediate(c);
            }
            foreach(var r in root.GetComponentsInChildren<UnityEngine.ParticleSystemRenderer>(true))if(r.sharedMaterial==null)r.enabled=false;
            foreach(var a in root.GetComponentsInChildren<Animator>(true)){a.runtimeAnimatorController=null;a.applyRootMotion=false;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;}
            foreach(var p in root.GetComponentsInChildren<ParticleSystem>(true))p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        private static GameObject Effect(string source,string child,string name)
        {
            if(string.IsNullOrEmpty(child))return null;
            var original=Load<GameObject>(source);var tr=Relative(original.transform,child);if(tr==null)throw new Exception("Original effect missing "+source+"/"+child);
            var copy=UnityEngine.Object.Instantiate(tr.gameObject);copy.name=name;copy.transform.SetParent(null,false);copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;
            CleanModel(copy);copy.SetActive(true);
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.playOnAwake=true;main.loop=false;p.gameObject.SetActive(true);}
            var prefab=PrefabUtility.SaveAsPrefabAsset(copy,Generated+name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return prefab;
        }
        public static string PrepareMonsters()
        {
            Directory.CreateDirectory(Generated);
            var schema=JsonUtility.FromJson<MonsterSchemas>(File.ReadAllText("Research/snow-monsters-schema.json"));
            var catalog=AssetDatabase.LoadAssetAtPath<ForestGameplayCatalog>(Generated+"SnowGameplayCatalog.asset");
            if(catalog==null){catalog=ScriptableObject.CreateInstance<ForestGameplayCatalog>();AssetDatabase.CreateAsset(catalog,Generated+"SnowGameplayCatalog.asset");}
            catalog.monsters=new ForestMonsterDefinition[schema.monsters.Length];
            for(int i=0;i<schema.monsters.Length;i++)
            {
                var s=schema.monsters[i];var original=Load<GameObject>(s.source);if(original==null)throw new Exception("Missing monster source "+s.source);
                var art=AssetDatabase.LoadAssetAtPath<CombatArtSet>(Generated+s.id+"Art.asset");if(art==null){art=ScriptableObject.CreateInstance<CombatArtSet>();AssetDatabase.CreateAsset(art,Generated+s.id+"Art.asset");}
                var model=UnityEngine.Object.Instantiate(Relative(original.transform,s.modelPath).gameObject);model.name=s.id+"Model";model.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);CleanModel(model);
                var animators=model.GetComponentsInChildren<Animator>(true);var animator=animators.FirstOrDefault(a=>a.name=="Model")??animators.FirstOrDefault();foreach(var a in animators)a.enabled=a==animator;
                art.idle=Load<AnimationClip>(s.clips.idle);art.run=Load<AnimationClip>(s.clips.run);art.hit=Load<AnimationClip>(s.clips.hit);art.death=Load<AnimationClip>(s.clips.death);
                art.attack=Load<AnimationClip>(s.attack.path);if(art.attack==null && s.kind!="LivingShards")throw new Exception("Original attack animation not restored: "+s.id);
                art.attackTrim=new Vector2(s.attack.start,s.attack.end);art.attackAnimationDuration=s.attack.duration>0?s.attack.duration:Mathf.Max(.2f,s.windup);
                art.projectile=Effect(s.attackSource,s.projectilePath,s.id+"Attack");art.hitEffect=Effect(s.attackSource,s.hitPath,s.id+"Hit");art.sourceAssetPath=s.source;
                art.model=PrefabUtility.SaveAsPrefabAsset(model,Generated+s.id+"Model.prefab");
                var root=new GameObject(s.id);root.SetActive(false);model.transform.SetParent(root.transform,false);
                var motor=root.AddComponent<CharacterController>();motor.radius=Mathf.Min(s.radius,.85f);motor.height=s.kind=="BossSkoll"?4:s.kind=="IceElemental"?3:1.6f;motor.center=Vector3.up*motor.height*.5f;motor.skinWidth=.04f;motor.stepOffset=.4f;
                var animation=root.AddComponent<CombatAnimation>();animation.art=art;animation.animator=animator;
                var entity=root.AddComponent<CombatEntity>();entity.faction=1;entity.maxHealth=s.health;entity.visuals=animation;
                root.AddComponent<PrototypeEnemy>().enabled=false;root.AddComponent<ForestEnemy>();root.AddComponent<OriginalSnowEnemy>().catalog=AssetDatabase.LoadAssetAtPath<SnowCombatCatalog>(Generated+"SnowCombatCatalog.asset");root.AddComponent<MZXFake.Rendering.OriginalEntityRendering>();
                foreach(var tr in model.GetComponentsInChildren<Transform>(true))if(tr.name.StartsWith("Deco -"))tr.gameObject.SetActive(false);
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,Generated+s.id+".prefab");UnityEngine.Object.DestroyImmediate(root);
                var definition=new ForestMonsterDefinition{id=s.id,kind=(ForestMonsterKind)Enum.Parse(typeof(ForestMonsterKind),s.kind),art=art,prefab=prefab,health=s.health,damage=s.damage,speed=s.speed,radius=s.radius,population=s.population,range=s.range,cooldown=s.cooldown,windup=s.windup,projectileSpeed=s.kind=="SpiderSpitter"?13.5f:s.projectileSpeed,projectileRange=s.kind=="SpiderSpitter"?20:s.projectileRange};
                definition.abilities=s.specials.Select(a=>new ForestAbility{id=a.id,cooldown=a.cooldown,windup=a.windup,duration=a.duration,distance=a.distance,radius=a.radius,damageFactor=a.damageFactor,animation=Load<AnimationClip>(a.animation.path),effect=Effect(a.source,a.effectPath,a.id+"Effect")}).ToArray();
                if(definition.kind==ForestMonsterKind.Treant)definition.abilities=definition.abilities.Where(a=>a.id.EndsWith("PowerBomb")).ToArray();
                catalog.monsters[i]=definition;EditorUtility.SetDirty(art);
            }
            catalog.rules=JsonUtility.FromJson<EncounterSchemas>(File.ReadAllText("Research/snow-encounters-schema.json")).rules;
            EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();return "Prepared "+catalog.monsters.Length+" original monster prefabs and "+catalog.rules.Length+" original spawn rules";
        }
        public static string PrepareRoom(int index)
        {
            var schema=JsonUtility.FromJson<EncounterSchemas>(File.ReadAllText("Research/snow-encounters-schema.json")).rooms[index];
            var path="Assets/MZX/Generated/Rooms/"+schema.id+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var runtime=root.GetComponent<ForestRoomGameplay>()??root.AddComponent<ForestRoomGameplay>();runtime.inserted=schema.inserted;
                runtime.areas=schema.sections.Select(s=>new ForestCombatArea{anchor=root.transform.Find(s.path),sourcePath=s.path,polygon=s.polygon,nodes=s.nodes,combat=s.combat,rule=s.rule,spawnOverride=string.IsNullOrEmpty(s.spawnOverride)?null:root.transform.Find(s.spawnOverride),addedDelay=s.addedDelay}).ToArray();
                OriginalSpawnGeometrySetup.Apply(schema.id,runtime);
                if(runtime.areas.Any(a=>a.anchor==null || a.nodes.Length==0))throw new Exception("Original area or spawn nodes missing: "+schema.id);
                runtime.barriers=schema.barriers.Select(b=>new ForestBarrier{anchor=root.transform.Find(b.path),openEffect=string.IsNullOrEmpty(b.openPath)?null:root.transform.Find(b.openPath)?.gameObject,closedEffect=string.IsNullOrEmpty(b.closedPath)?null:root.transform.Find(b.closedPath)?.gameObject}).ToArray();
                PrefabUtility.SaveAsPrefabAsset(root,path);return schema.id+": "+runtime.areas.Length+" sections, "+runtime.barriers.Length+" barriers";
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        public static string BakeNavigation(int index)
        {
            var schema=JsonUtility.FromJson<EncounterSchemas>(File.ReadAllText("Research/snow-encounters-schema.json")).rooms[index];
            var path="Assets/MZX/Generated/Rooms/"+schema.id+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var sources=new System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource>();
                var bounds=new Bounds(root.transform.position,Vector3.one);
                foreach(var terrain in root.GetComponentsInChildren<Terrain>())
                {var source=new UnityEngine.AI.NavMeshBuildSource{shape=UnityEngine.AI.NavMeshBuildSourceShape.Terrain,sourceObject=terrain.terrainData,transform=terrain.transform.localToWorldMatrix,area=0};sources.Add(source);bounds.Encapsulate(new Bounds(terrain.transform.position+terrain.terrainData.size*.5f,terrain.terrainData.size));}
                foreach(var collider in root.GetComponentsInChildren<Collider>())
                {
                    if(collider.isTrigger || !collider.enabled || collider is TerrainCollider)continue;
                    var source=new UnityEngine.AI.NavMeshBuildSource{transform=collider.transform.localToWorldMatrix,area=0};
                    if(collider is MeshCollider mc && mc.sharedMesh!=null){source.shape=UnityEngine.AI.NavMeshBuildSourceShape.Mesh;source.sourceObject=mc.sharedMesh;}
                    else if(collider is BoxCollider box){source.shape=UnityEngine.AI.NavMeshBuildSourceShape.Box;source.size=box.size;source.transform*=Matrix4x4.Translate(box.center);}
                    else if(collider is SphereCollider sphere){source.shape=UnityEngine.AI.NavMeshBuildSourceShape.Sphere;source.size=Vector3.one*sphere.radius*2;source.transform*=Matrix4x4.Translate(sphere.center);}
                    else if(collider is CapsuleCollider capsule){source.shape=UnityEngine.AI.NavMeshBuildSourceShape.Box;source.size=new Vector3(capsule.radius*2,capsule.height,capsule.radius*2);source.transform*=Matrix4x4.Translate(capsule.center);}
                    else continue;
                    sources.Add(source);bounds.Encapsulate(collider.transform.position);
                }
                if(sources.Count==0)throw new Exception("No original navigation sources: "+schema.id);
                foreach(var source in sources)
                    if(source.sourceObject is Mesh mesh && !mesh.isReadable)
                    {var so=new SerializedObject(mesh);var readable=so.FindProperty("m_IsReadable");if(readable!=null){readable.boolValue=true;so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(mesh);}}
                bounds.Expand(new Vector3(4,6,4));
                var settings=UnityEngine.AI.NavMesh.GetSettingsByIndex(0);settings.agentRadius=.4f;settings.agentHeight=1.6f;settings.agentClimb=.45f;settings.agentSlope=45;settings.overrideVoxelSize=true;settings.voxelSize=.15f;
                var data=UnityEngine.AI.NavMeshBuilder.BuildNavMeshData(settings,sources,bounds,Vector3.zero,Quaternion.identity);
                if(data==null)throw new Exception("No navigation data: "+schema.id);
                string navPath=Generated+schema.id+"Navigation.asset";var existing=AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>(navPath);
                if(existing==null)AssetDatabase.CreateAsset(data,navPath);else{EditorUtility.CopySerialized(data,existing);UnityEngine.Object.DestroyImmediate(data);data=existing;}
                root.GetComponent<ForestRoomGameplay>().bakedNavigation=data;PrefabUtility.SaveAsPrefabAsset(root,path);AssetDatabase.SaveAssets();return schema.id+": "+sources.Count+" original navigation sources baked";
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
    }
}
