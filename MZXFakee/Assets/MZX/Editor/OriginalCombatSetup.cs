using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using MZXFake.Combat;

namespace MZXFake.Editor
{
    public static class OriginalCombatSetup
    {
        private const string Art = "Assets/OriginalArt/";
        private const string Generated = "Assets/MZX/Generated/";
        public const string ScenePath = "Assets/MZX/Scenes/CombatPrototype.unity";
        public static void ConfigurePipeline()
        {
            Directory.CreateDirectory(Generated);
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Generated+"CombatRenderer.asset");
            if (renderer == null) { renderer=ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(renderer,Generated+"CombatRenderer.asset"); }
            var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Generated+"CombatURP.asset");
            if(pipeline==null) { pipeline=ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();AssetDatabase.CreateAsset(pipeline,Generated+"CombatURP.asset"); }
            var so=new SerializedObject(pipeline);
            var list=so.FindProperty("m_RendererDataList");list.arraySize=1;list.GetArrayElementAtIndex(0).objectReferenceValue=renderer;
            so.FindProperty("m_DefaultRendererIndex").intValue=0;so.ApplyModifiedPropertiesWithoutUndo();
            pipeline.shadowDistance=45; pipeline.supportsHDR=true; pipeline.msaaSampleCount=1;
            GraphicsSettings.defaultRenderPipeline=pipeline; QualitySettings.renderPipeline=pipeline;
            PlayerSettings.runInBackground=true;
            AssetDatabase.SaveAssets();
        }

        public static string AdaptMaterials()
        {
            int count=0;
            foreach(var guid in AssetDatabase.FindAssets("t:Material",new[]{Art.TrimEnd('/')}))
            {
                var path=AssetDatabase.GUIDToAssetPath(guid);
                var m=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(m==null || m.shader==null)continue;
                string sourcePath=Application.dataPath.Replace("/Assets","/Research/RecoveredProject_Unity2022/ExportedProject/Assets/")+path.Substring(Art.Length);
                string yaml=File.Exists(sourcePath)?File.ReadAllText(sourcePath):"";
                // Recover texture aliases before setting up the URP particle material interface.
                Texture texture = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : null;
                if(texture==null)
                {
                    foreach(Match match in Regex.Matches(yaml,@"- (\S+):\s*\r?\n\s*m_Texture: \{fileID: [^,}]+, guid: ([0-9a-f]{32})"))
                    {
                        string prop=match.Groups[1].Value;
                        if(prop=="_MainTex" || prop.Contains("Texture2D") || prop=="_BaseMap")
                        {texture=AssetDatabase.LoadAssetAtPath<Texture>(AssetDatabase.GUIDToAssetPath(match.Groups[2].Value));if(texture!=null)break;}
                    }
                }
                if(texture!=null && m.HasProperty("_BaseMap"))m.SetTexture("_BaseMap",texture);
                bool particle=m.shader.name.Contains("Particle") || m.shader.name.Contains("Effect") || m.shader.name.Contains("URP_Add") || m.shader.name.Contains("URP_Blend") || m.shader.name.Contains("Galaxy") || m.shader.name.Contains("Water") || m.shader.name.Contains("Distortion") || m.shader.name.Contains("volumetric");
                if(particle)
                {
                    Color color=Color.white;
                    foreach(string key in new[]{"_TintColor","_Color","_BaseColor"})
                    {
                        var match=Regex.Match(yaml,@"- "+key+@": \{r: ([^,]+), g: ([^,]+), b: ([^,]+), a: ([^}]+)\}");
                        if(match.Success) { color=new Color(float.Parse(match.Groups[1].Value,System.Globalization.CultureInfo.InvariantCulture),float.Parse(match.Groups[2].Value,System.Globalization.CultureInfo.InvariantCulture),float.Parse(match.Groups[3].Value,System.Globalization.CultureInfo.InvariantCulture),float.Parse(match.Groups[4].Value,System.Globalization.CultureInfo.InvariantCulture));break; }
                    }
                    m.SetColor("_BaseColor",color);
                    m.SetFloat("_Surface",1); m.SetFloat("_ZWrite",0);m.SetFloat("_Cull",0);
                    bool additive=m.shader.name.Contains("Add") || m.shader.name.Contains("apb") || m.shader.name.Contains("Effect") || m.shader.name.Contains("Galaxy");
                    m.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
                    m.SetFloat("_DstBlend",(float)(additive?BlendMode.One:BlendMode.OneMinusSrcAlpha));
                    m.SetFloat("_Blend",additive?2:0);
                    m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    m.DisableKeyword("_SOFTPARTICLES_ON");m.DisableKeyword("_FADING_ON");m.DisableKeyword("_DISTORTION_ON");
                    m.renderQueue=3000;
                }
                if(m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap")!=null)m.EnableKeyword("_NORMALMAP");
                if(m.HasProperty("_AlphaClip") && m.GetFloat("_AlphaClip")>.5f)m.EnableKeyword("_ALPHATEST_ON");
                EditorUtility.SetDirty(m);count++;
            }
            AssetDatabase.SaveAssets();return "Adapted materials: "+count;
        }

        private static void Clean(GameObject root, bool model=false)
        {
            foreach(var t in root.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                t.gameObject.layer=0;
                if(model)
                {
                    foreach(var c in t.GetComponents<Collider>())UnityEngine.Object.DestroyImmediate(c);
                    foreach(var c in t.GetComponents<Rigidbody>())UnityEngine.Object.DestroyImmediate(c);
                }
            }
            foreach(var a in root.GetComponentsInChildren<Animator>(true)){ a.runtimeAnimatorController=null;a.applyRootMotion=false;a.cullingMode=AnimatorCullingMode.AlwaysAnimate; }
        }

        private static GameObject Model(string source,string child,string name)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Art+source);
            if(prefab==null)throw new Exception("Missing original model "+source);
            var target=string.IsNullOrEmpty(child)?prefab:prefab.GetComponentsInChildren<Transform>(true).First(t=>t.name==child).gameObject;
            var copy=UnityEngine.Object.Instantiate(target);copy.name=name;copy.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            Clean(copy,true);
            var primary=copy.GetComponentsInChildren<Animator>(true).FirstOrDefault(a=>a.name=="Model");
            if(primary==null)primary=copy.GetComponentInChildren<Animator>(true);
            foreach(var animator in copy.GetComponentsInChildren<Animator>(true)) if(animator!=primary)animator.enabled=false;
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true))p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var result=PrefabUtility.SaveAsPrefabAsset(copy,Generated+name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return result;
        }

        private static GameObject Fx(string source,string child,string name,bool positionZero=true)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Art+source);
            if(prefab==null)throw new Exception("Missing original FX "+source);
            var target=prefab.GetComponentsInChildren<Transform>(true).First(t=>t.name==child).gameObject;
            var copy=UnityEngine.Object.Instantiate(target);copy.name=name;
            copy.transform.SetParent(null,false);if(positionZero)copy.transform.localPosition=Vector3.zero;
            Clean(copy,true);copy.SetActive(true);
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true))
            { p.gameObject.SetActive(true);var main=p.main;main.playOnAwake=true;main.loop=false; }
            var result=PrefabUtility.SaveAsPrefabAsset(copy,Generated+name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return result;
        }

        private static AnimationClip Clip(string guid) => AssetDatabase.LoadAssetAtPath<AnimationClip>(AssetDatabase.GUIDToAssetPath(guid));
        public static string CreateArt()
        {
            var hero=AssetDatabase.LoadAssetAtPath<CombatArtSet>(Generated+"LacertaArt.asset");
            if(hero==null){hero=ScriptableObject.CreateInstance<CombatArtSet>();AssetDatabase.CreateAsset(hero,Generated+"LacertaArt.asset");}
            hero.model=Model("Dew/Heroes/Hero_Lacerta/Skins/Skin_Lacerta_Default.prefab","Model","Lacerta_OriginalModel");
            hero.idle=Clip("56c2d1ed2f9c15240a284397253fe79f");hero.run=Clip("a818d3b13798d064cb743dc854f46276");
            hero.runDirections=new[]{"a818d3b13798d064cb743dc854f46276","11298ba4d18512647ac3a55832ffd744","0414d107bb4b9a84aaf2da1856f6080e","7477c26e987b1d14cbe647a19054ea7e","650c0f7dc563a5e4687204970c326524","0490466603613ab4dacccd572529efde","cb997d931f515854084d4016bac218e0","e8619c9c2a992f2418b340916f498051"}.Select(Clip).ToArray();
            hero.cannonPrepare=Clip("b7b3e1f2fdb277b4796987d08669bd6b");hero.cannonFire=Clip("8db5a2637c8f3fd4f93742466515dc5b");
            hero.hit=Clip("09f25164d5efb7b4a8c726262a5d8a19");hero.death=Clip("2f8e7dbc815f3234c876a6f744df9205");
            hero.attack=Clip("15883019744c1b043a0b9a1583df728a");hero.attackTrim=new Vector2(.05045045f,.93333334f);
            hero.dodge=Clip("c2821c320a2d59c40ab15b07662d265a");hero.dodgeTrim=new Vector2(.35128573f,1.237062f);
            hero.projectile=Fx("Dew/Heroes/Hero_Lacerta/Atk_LacertaRifle/Ai_Atk_LacertaRifle.prefab","Fly","Lacerta_RifleProjectile");
            hero.burstProjectile=Fx("Dew/Heroes/Hero_Lacerta/R_QuickTrigger/Ai_R_QuickTrigger_Projectile.prefab","Fly","Lacerta_BurstProjectile");
            hero.muzzleFlash=Fx("Dew/Heroes/Hero_Lacerta/Atk_LacertaRifle/Ai_Atk_LacertaRifle.prefab","MuzzleFlash","Lacerta_MuzzleFlash");
            hero.hitEffect=Fx("Dew/Heroes/Hero_Lacerta/Atk_LacertaRifle/Ai_Atk_LacertaRifle.prefab","Hit","Lacerta_HitEffect");
            hero.handCannonEffect=Fx("Dew/Heroes/Hero_Lacerta/Q_HandCannon/Ai_Q_HandCannon.prefab","Fx Start","Lacerta_HandCannonEffect");
            hero.gunshot=AssetDatabase.LoadAssetAtPath<AudioClip>(Art+"AudioClip/M16 Single Shot 6.ogg");
            hero.sourceAssetPath="Dew/Heroes/Hero_Lacerta/Skins/Skin_Lacerta_Default.prefab";
            Fx("Dew/Heroes/Hero_Lacerta/M_NimbleDodge/Ai_M_NimbleDodge.prefab","Smoke","Lacerta_DodgeEffect",false);
            var hound=AssetDatabase.LoadAssetAtPath<CombatArtSet>(Generated+"HoundArt.asset");
            if(hound==null){hound=ScriptableObject.CreateInstance<CombatArtSet>();AssetDatabase.CreateAsset(hound,Generated+"HoundArt.asset");}
            hound.model=Model("Dew/Monsters/Mon_Forest_Hound/Mon_Forest_Hound.prefab","EntityModel","Hound_OriginalModel");
            hound.idle=Clip("9de4b12d2a92fdb4abdf4477e1917dbd");hound.run=Clip("7ea45edb44c5e7245b1a21aff39c9215");
            hound.hit=Clip("0a64c5e7bcd1b334986c48bace86991b");hound.death=Clip("f1f1270f2798ba7468662de22c1979ca");
            hound.attack=Clip("b1acf6cc8e884344db123052d7ded8d8");hound.attackTrim=new Vector2(.28564504f,1.3333359f);hound.attackAnimationDuration=.4f;
            hound.sourceAssetPath="Dew/Monsters/Mon_Forest_Hound/Mon_Forest_Hound.prefab";
            EditorUtility.SetDirty(hero);EditorUtility.SetDirty(hound);AssetDatabase.SaveAssets();
            return "Original art bound: hero="+(hero.idle!=null && hero.attack!=null && hero.dodge!=null)+", hound="+(hound.idle!=null && hound.attack!=null);
        }

        private static CombatEntity Actor(CombatArtSet art,string name,Vector3 position,int faction,float health)
        {
            var root=new GameObject(name);root.SetActive(false);root.transform.position=position;
            var model=(GameObject)PrefabUtility.InstantiatePrefab(art.model);model.transform.SetParent(root.transform,false);
            var motor=root.AddComponent<CharacterController>();motor.height=faction==0?2f:1.4f;motor.radius=.4f;motor.center=Vector3.up*(motor.height*.5f);motor.skinWidth=.04f;motor.stepOffset=.3f;
            var animation=root.AddComponent<CombatAnimation>();animation.art=art;animation.animator=model.GetComponentsInChildren<Animator>(true).First(a=>a.enabled);
            var entity=root.AddComponent<CombatEntity>();entity.faction=faction;entity.maxHealth=health;entity.visuals=animation;
            return entity;
        }

        public static string AssembleScene()
        {
            Directory.CreateDirectory("Assets/MZX/Scenes");
            var source=SceneManager.GetSceneByPath(Art+"Dew/Zones/Forest/Rooms/Combat_0/Room_Forest_Combat_0.unity");
            if(!source.IsValid())source=EditorSceneManager.OpenScene(Art+"Dew/Zones/Forest/Rooms/Combat_0/Room_Forest_Combat_0.unity",OpenSceneMode.Additive);
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
            foreach(var original in source.GetRootGameObjects())
            {
                var copy=UnityEngine.Object.Instantiate(original);copy.name=original.name;Clean(copy);
                SceneManager.MoveGameObjectToScene(copy,scene);
                if(copy.name.Contains("Map Fake Camera") || copy.name.Contains("Map_Rift_RoomExit"))copy.SetActive(false);
                foreach(var r in copy.GetComponentsInChildren<Renderer>(true)) if(r.sharedMaterial!=null && r.sharedMaterial.shader.name.Contains("volumetric")) r.enabled=false;
                foreach(var camera in copy.GetComponentsInChildren<Camera>(true))UnityEngine.Object.DestroyImmediate(camera);
                foreach(var listener in copy.GetComponentsInChildren<AudioListener>(true))UnityEngine.Object.DestroyImmediate(listener);
            }
            var terrain=UnityEngine.Object.FindObjectsOfType<Terrain>().First(t=>t.gameObject.scene==scene);
            terrain.drawInstanced=false;
            Vector3 spawn=new Vector3(-72f,0f,0f);spawn.y=terrain.SampleHeight(spawn)+terrain.transform.position.y+.08f;
            var hero=AssetDatabase.LoadAssetAtPath<CombatArtSet>(Generated+"LacertaArt.asset");
            var player=Actor(hero,"Lacerta",spawn,0,220);var combat=player.gameObject.AddComponent<LacertaCombat>();combat.art=hero;
            combat.muzzle=player.GetComponentsInChildren<Transform>(true).First(t=>t.name=="MuzzlePoint");
            combat.dodgeEffect=AssetDatabase.LoadAssetAtPath<GameObject>(Generated+"Lacerta_DodgeEffect.prefab");
            var audio=player.gameObject.AddComponent<AudioSource>();audio.playOnAwake=false;audio.spatialBlend=0f;audio.volume=.2f;
            var input=player.gameObject.AddComponent<CombatInput>();
            var houndArt=AssetDatabase.LoadAssetAtPath<CombatArtSet>(Generated+"HoundArt.asset");
            var enemies=new List<PrototypeEnemy>();
            foreach(var delta in new[]{new Vector3(5,0,3),new Vector3(9,0,0),new Vector3(5,0,-4),new Vector3(12,0,4)})
            {
                Vector3 pos=spawn+delta;pos.y=terrain.SampleHeight(pos)+terrain.transform.position.y+.08f;
                var entity=Actor(houndArt,"ForestHound_"+enemies.Count,pos,1,185);
                var enemy=entity.gameObject.AddComponent<PrototypeEnemy>();enemy.target=player;enemies.Add(enemy);entity.gameObject.SetActive(true);
            }
            player.gameObject.SetActive(true);
            var cameraObject=new GameObject("CombatCamera");var view=cameraObject.AddComponent<Camera>();cameraObject.tag="MainCamera";
            cameraObject.AddComponent<AudioListener>();view.fieldOfView=45;view.nearClipPlane=.1f;view.farClipPlane=160;
            view.backgroundColor=new Color(.035f,.04f,.07f);view.clearFlags=CameraClearFlags.SolidColor;
            var follow=cameraObject.AddComponent<PrototypeCamera>();follow.target=player.transform;cameraObject.transform.position=spawn+follow.offset;cameraObject.transform.rotation=Quaternion.LookRotation(-follow.offset);
            input.viewCamera=view;
            var round=new GameObject("CombatRound").AddComponent<PrototypeRound>();round.player=player;round.enemies=enemies.ToArray();
            if(!UnityEngine.Object.FindObjectsOfType<Light>().Any(l=>l.gameObject.scene==scene && l.enabled))
            {
                var sun=new GameObject("ForestLight").AddComponent<Light>();sun.type=LightType.Directional;sun.color=new Color(.85f,.91f,1f);sun.intensity=1.1f;sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(50,-35,0);
            }
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.22f,.24f,.32f);RenderSettings.fog=false;
            EditorSceneManager.SaveScene(scene,ScenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            EditorSceneManager.CloseScene(source,true);
            return "Saved "+ScenePath+"; spawn="+spawn+"; enemies="+enemies.Count;
        }
    }
}
