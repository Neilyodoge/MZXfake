using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using MZXFake.Gameplay;
namespace MZXFake.Editor
{
    public static class OriginalBossRewardSetup
    {
        private const string Output="Assets/MZX/Generated/Gameplay/";
        [Serializable] private sealed class Types {public float lesser,normal,miniBoss,boss;public float[] Values()=>new[]{lesser,normal,miniBoss,boss};}
        [Serializable] private sealed class Row
        {
            public string source,availableEffect,unavailableEffect,useEffect,fxExplode,shakeTransform,mainEffect,pickupEffect,effectOnFly,effectOnEntity,startEffectVictim,perHealEffect;
            public float interactableDelay,upgradeStartHeight,rewardDelay,expirationTime,range,healRatio,ticks,ticksInterval,initialSpeed,targetSpeed,acceleration,collisionRadius,deviateMag,addedQuality,addedLevel;
            public float variationStrength,fixDirectionMaxSpeedRad,maxInitialVelocity,maxVelocity,velocityDeceleration,velocityAccelerationMax,velocityAccelerationMin,pickupDelay,attractionRange,pickupRange,yPosFromGround,timeoutMagnetTime;
            public int enableTimeoutMagnet;
            public Color tint;
            public string[] tintedObjects;
        }
        [Serializable] private sealed class MatRow {public string guid,texture;public float r,g,b,a;public bool mask,additive;}
        [Serializable] private sealed class Schema
        {
            public Row soul,stardust,regen,healProjectile,upgradeProjectile,healEffect;
            public Types regenOrbDropChanceOnMaxHealth,regenOrbDropChanceOnLowHealth,stardustDeathDropChance;
            public float bossDeathDelay,stardustDelay,uniqueDelay,unlockDelay,regenMultiplier;
            public int bossRewardsGoldMin,bossRewardsGoldMax,bossRewardsDreamDustMin,bossRewardsDreamDustMax,stardustBossSoulAmount,stardustDeathDropAmount;
            public string soulName;
            public MatRow[] materials;
        }
        private static Schema schema;
        private static GameObject Child(GameObject root,string path)=>string.IsNullOrEmpty(path)?null:root.transform.Find(path).gameObject;
        private static GameObject Copy(Row row,string name)
        {
            var original=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OriginalArt/"+row.source);if(original==null)throw new Exception("Missing original reward visual "+row.source);
            var copy=UnityEngine.Object.Instantiate(original);copy.SetActive(false);copy.name=name;
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            foreach(var collider in copy.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.playOnAwake=true;var renderer=p.GetComponent<ParticleSystemRenderer>();if(renderer!=null)renderer.enableGPUInstancing=false;}
            foreach(var renderer in copy.GetComponentsInChildren<Renderer>(true))
            {
                var raw=renderer.sharedMaterials;var ids=Array.ConvertAll(raw,m=>m==null?"":AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(m)));
                var mats=new Material[raw.Length];
                for(int i=0;i<mats.Length;i++)
                {
                    if(raw[i]==null)continue;string path=Output+"BossMat_"+ids[i]+(renderer is ParticleSystemRenderer?"_Particle":"_Mesh")+".mat";
                    var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat==null){mat=new Material(Shader.Find(renderer is ParticleSystemRenderer?"Universal Render Pipeline/Particles/Unlit":"Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,path);}
                    foreach(var key in new[]{"_BaseMap","_MainTex","Texture2D_F593E37E"})if(raw[i].HasProperty(key) && raw[i].GetTexture(key)!=null){mat.SetTexture("_BaseMap",raw[i].GetTexture(key));break;}
                    mat.SetColor("_BaseColor",raw[i].HasProperty("_BaseColor")?raw[i].GetColor("_BaseColor"):raw[i].HasProperty("_Color")?raw[i].GetColor("_Color"):Color.white);
                    if(raw[i].HasProperty("_EmissionColor") && mat.HasProperty("_EmissionColor")){mat.SetColor("_EmissionColor",raw[i].GetColor("_EmissionColor"));mat.EnableKeyword("_EMISSION");}
                    if(renderer is ParticleSystemRenderer)foreach(var r in schema.materials)if(r.guid==ids[i])
                    {
                        mat.shader=Shader.Find(r.mask?"MZX/Original Growth Mask":"Universal Render Pipeline/Particles/Unlit");mat.SetTexture(r.mask?"_MainTex":"_BaseMap",AssetDatabase.LoadAssetAtPath<Texture>("Assets/OriginalArt/"+r.texture));mat.SetColor(r.mask?"_Tint":"_BaseColor",new Color(r.r,r.g,r.b,r.a));
                        mat.SetFloat("_Surface",1);mat.SetFloat("_SrcBlend",5);mat.SetFloat("_DstBlend",r.additive?1:10);mat.SetFloat("_ZWrite",0);mat.SetFloat("_Cull",0);mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;
                    }
                    mats[i]=mat;EditorUtility.SetDirty(mat);
                }
                renderer.sharedMaterials=mats;
            }
            return copy;
        }
        private static T Save<T>(GameObject copy) where T:Component
        {copy.SetActive(true);var prefab=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab").GetComponent<T>();UnityEngine.Object.DestroyImmediate(copy);return prefab;}
        private static Gradient Tint(Gradient original,Color tint)
        {var result=new Gradient();result.mode=original.mode;result.alphaKeys=original.alphaKeys;var keys=original.colorKeys;for(int i=0;i<keys.Length;i++)keys[i].color*=tint;result.colorKeys=keys;return result;}
        private static void TintSoul(GameObject copy)
        {
            foreach(string path in schema.soul.tintedObjects)
            {
                var root=Child(copy,path);var tint=schema.soul.tint;tint.a=1;
                foreach(var p in root.GetComponentsInChildren<ParticleSystem>(true))
                {
                    var main=p.main;var color=main.startColor;
                    if(color.mode==ParticleSystemGradientMode.Color)color.color*=tint;
                    else if(color.mode==ParticleSystemGradientMode.TwoColors){color.colorMin*=tint;color.colorMax*=tint;}
                    else if(color.mode==ParticleSystemGradientMode.Gradient || color.mode==ParticleSystemGradientMode.RandomColor)color.gradient=Tint(color.gradient,tint);
                    else{color.gradientMin=Tint(color.gradientMin,tint);color.gradientMax=Tint(color.gradientMax,tint);}
                    main.startColor=color;
                }
                foreach(var light in root.GetComponentsInChildren<Light>(true))light.color*=tint;
            }
        }
        private static DirectedRewardProjectile Projectile(Row row,string name)
        {var obj=Copy(row,name);var p=obj.AddComponent<DirectedRewardProjectile>();p.fly=Child(obj,row.effectOnFly);p.hit=Child(obj,row.effectOnEntity);p.hit.SetActive(false);p.initialSpeed=row.initialSpeed;p.targetSpeed=row.targetSpeed;p.acceleration=row.acceleration;p.collisionRadius=row.collisionRadius;p.deviate=row.deviateMag;return Save<DirectedRewardProjectile>(obj);}
        public static string Connect()
        {
            if(EditorApplication.isPlaying)throw new Exception("Stop play before connecting rewards");
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null)throw new Exception("Open WorldPrototype");schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/boss-reward-schema.json"));
            var catalog=AssetDatabase.LoadAssetAtPath<BossRewardCatalog>(Output+"BossRewardCatalog.asset");if(catalog==null){catalog=ScriptableObject.CreateInstance<BossRewardCatalog>();AssetDatabase.CreateAsset(catalog,Output+"BossRewardCatalog.asset");}
            var obj=Copy(schema.soul,"OriginalBossSoul");TintSoul(obj);var soul=obj.AddComponent<BossSoulVisual>();soul.available=Child(obj,schema.soul.availableEffect);soul.unavailable=Child(obj,schema.soul.unavailableEffect);soul.use=Child(obj,schema.soul.useEffect);soul.explode=Child(obj,schema.soul.fxExplode);soul.available.SetActive(false);soul.unavailable.SetActive(true);soul.use.SetActive(false);soul.explode.SetActive(false);catalog.soul=Save<BossSoulVisual>(obj);
            obj=Copy(schema.stardust,"OriginalStardust");var star=obj.AddComponent<StardustVisual>();star.available=Child(obj,schema.stardust.availableEffect);star.use=Child(obj,schema.stardust.useEffect);star.shake=Child(obj,schema.stardust.shakeTransform).transform;star.use.SetActive(false);star.delay=schema.stardust.interactableDelay;catalog.stardust=Save<StardustVisual>(obj);
            obj=Copy(schema.regen,"OriginalRegenOrb");var regen=obj.AddComponent<RegenOrb>();var r=schema.regen;regen.mainEffect=Child(obj,r.mainEffect);regen.pickupEffect=Child(obj,r.pickupEffect);regen.pickupEffect.SetActive(false);regen.expirationTime=r.expirationTime;
            regen.motion=new OriginalPickupMotion{variationStrength=r.variationStrength,fixDirectionMaxSpeedRad=r.fixDirectionMaxSpeedRad,maxInitialVelocity=r.maxInitialVelocity,maxVelocity=r.maxVelocity,velocityDeceleration=r.velocityDeceleration,velocityAccelerationMax=r.velocityAccelerationMax,velocityAccelerationMin=r.velocityAccelerationMin,pickupDelay=r.pickupDelay,attractionRange=r.attractionRange,pickupRange=r.pickupRange,yPosFromGround=r.yPosFromGround,timeoutMagnetTime=r.timeoutMagnetTime,enableTimeoutMagnet=r.enableTimeoutMagnet!=0};catalog.regen=Save<RegenOrb>(obj);
            catalog.upgradeProjectile=Projectile(schema.upgradeProjectile,"OriginalSoulUpgradeProjectile");catalog.healProjectile=Projectile(schema.healProjectile,"OriginalRegenProjectile");
            obj=Copy(schema.healEffect,"OriginalRegenHealEffect");obj.SetActive(true);catalog.healEffect=PrefabUtility.SaveAsPrefabAsset(obj,Output+obj.name+".prefab");UnityEngine.Object.DestroyImmediate(obj);
            catalog.regenMax=schema.regenOrbDropChanceOnMaxHealth.Values();catalog.regenLow=schema.regenOrbDropChanceOnLowHealth.Values();catalog.stardustChance=schema.stardustDeathDropChance.Values();
            for(int i=0;i<4;i++){catalog.regenMax[i]*=schema.regenMultiplier;catalog.regenLow[i]*=schema.regenMultiplier;}
            catalog.deathDelay=schema.bossDeathDelay;catalog.soulDelay=schema.soul.interactableDelay;catalog.upgradeHeight=schema.soul.upgradeStartHeight;catalog.rewardDelay=schema.soul.rewardDelay;catalog.stardustDelay=schema.stardustDelay;catalog.uniqueDelay=schema.uniqueDelay;catalog.unlockDelay=schema.unlockDelay;
            catalog.goldMin=schema.bossRewardsGoldMin;catalog.goldMax=schema.bossRewardsGoldMax;catalog.dustMin=schema.bossRewardsDreamDustMin;catalog.dustMax=schema.bossRewardsDreamDustMax;catalog.bossStardust=schema.stardustBossSoulAmount;catalog.deathStardust=schema.stardustDeathDropAmount;catalog.addedQuality=(int)schema.upgradeProjectile.addedQuality;catalog.addedLevel=(int)schema.upgradeProjectile.addedLevel;catalog.healRatio=schema.healProjectile.healRatio;catalog.healRange=schema.regen.range;catalog.soulName=schema.soulName;
            var service=flow.GetComponent<BossRewardService>()??flow.gameObject.AddComponent<BossRewardService>();service.flow=flow;service.catalog=catalog;flow.bossRewards=service;
            foreach(var asset in new UnityEngine.Object[]{catalog,flow,service}){EditorUtility.SetDirty(asset);if(asset is MonoBehaviour)PrefabUtility.RecordPrefabInstancePropertyModifications(asset);}
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);return "Connected original boss soul, 18 normal-difficulty stardust, directed upgrade/heal and regeneration orb art";
        }
    }
}
