using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using MZXFake.Gameplay;
namespace MZXFake.Editor
{
    public static class OriginalGrowthSetup
    {
        private const string Output="Assets/MZX/Generated/Gameplay/";
        [Serializable] private sealed class Types {public float lesser,normal,miniBoss,boss;public float[] Values()=>new[]{lesser,normal,miniBoss,boss};}
        [Serializable] private sealed class Stats {public float maxHealth,attackDamage,abilityPower,maxHealthFlat,maxHealthPercentage,attackDamageFlat,abilityPowerFlat;}
        [Serializable] private sealed class MonsterType {public int type;}
        [Serializable] private sealed class Row
        {
            public string source,kind,size,mainEffect,pickupEffect;
            public float variationStrength,fixDirectionMaxSpeedRad,maxInitialVelocity,maxVelocity,velocityDeceleration,velocityAccelerationMax,velocityAccelerationMin,pickupDelay,attractionRange,pickupRange,yPosFromGround,timeoutMagnetTime;
            public int enableTimeoutMagnet;
        }
        [Serializable] private sealed class MaterialRow {public string guid,texture;public float r,g,b,a,sourceBlend,destinationBlend;public bool mask;}
        [Serializable] private sealed class Schema {public int maxHeroLevel;public float expDropDeviation,expGlobalMultiplier,killGoldDeviation;public Types expMultiplier,killGold;public Stats baseStats,scalingStats;public MonsterType[] monsterTypes;public Row[] pickups;public string levelUpEffect;public MaterialRow[] growthMaterials;}
        private static MaterialRow[] materialRows;
        private static GameObject Copy(string source,string name)
        {
            var original=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OriginalArt/"+source);if(original==null)throw new Exception("Missing original growth resource "+source);
            var copy=UnityEngine.Object.Instantiate(original);copy.SetActive(false);copy.name=name;
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            foreach(var collider in copy.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.playOnAwake=true;var renderer=p.GetComponent<ParticleSystemRenderer>();if(renderer!=null)renderer.enableGPUInstancing=false;}
            OriginalEconomySetup.Adapt(copy);
            foreach(var renderer in copy.GetComponentsInChildren<ParticleSystemRenderer>(true))
                foreach(var mat in renderer.sharedMaterials)
                    if(mat!=null)foreach(var row in materialRows)if(mat.name=="EconomyMat_"+row.guid+"_Particle")
                    {
                        mat.shader=Shader.Find(row.mask?"MZX/Original Growth Mask":"Universal Render Pipeline/Particles/Unlit");
                        mat.SetTexture(row.mask?"_MainTex":"_BaseMap",AssetDatabase.LoadAssetAtPath<Texture>("Assets/OriginalArt/"+row.texture));mat.SetColor(row.mask?"_Tint":"_BaseColor",new Color(row.r,row.g,row.b,row.a));
                        mat.SetFloat("_SrcBlend",row.sourceBlend);mat.SetFloat("_DstBlend",row.destinationBlend);mat.renderQueue=3000;EditorUtility.SetDirty(mat);
                    }
            return copy;
        }
        public static string Connect()
        {
            if(EditorApplication.isPlaying)throw new Exception("Stop play mode before connecting growth");
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null)throw new Exception("Open WorldPrototype");
            var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/growth-schema.json"));
            materialRows=schema.growthMaterials;
            var catalog=AssetDatabase.LoadAssetAtPath<HeroGrowthCatalog>(Output+"HeroGrowthCatalog.asset");if(catalog==null){catalog=ScriptableObject.CreateInstance<HeroGrowthCatalog>();AssetDatabase.CreateAsset(catalog,Output+"HeroGrowthCatalog.asset");}
            catalog.maxLevel=schema.maxHeroLevel;catalog.baseHealth=schema.baseStats.maxHealth;catalog.baseAD=schema.baseStats.attackDamage;catalog.baseAP=schema.baseStats.abilityPower;
            catalog.healthFlat=schema.scalingStats.maxHealthFlat;catalog.healthPercent=schema.scalingStats.maxHealthPercentage;catalog.adFlat=schema.scalingStats.attackDamageFlat;catalog.apFlat=schema.scalingStats.abilityPowerFlat;
            catalog.expDeviation=schema.expDropDeviation;catalog.goldDeviation=schema.killGoldDeviation;catalog.expGlobalMultiplier=schema.expGlobalMultiplier;
            catalog.goldByType=schema.killGold.Values();catalog.expByType=schema.expMultiplier.Values();catalog.monsterTypes=Array.ConvertAll(schema.monsterTypes,m=>m.type);
            catalog.goldPickups=new CurrencyPickup[3];catalog.experiencePickups=new CurrencyPickup[3];
            foreach(var row in schema.pickups)
            {
                var copy=Copy(row.source,"Original"+row.size+(row.kind=="experience"?"Experience":"Gold")+"Pickup");var pickup=copy.AddComponent<CurrencyPickup>();pickup.gold=row.kind=="gold";pickup.experience=row.kind=="experience";
                pickup.mainEffect=copy.transform.Find(row.mainEffect).gameObject;pickup.pickupEffect=copy.transform.Find(row.pickupEffect).gameObject;pickup.pickupEffect.SetActive(false);
                pickup.motion=new OriginalPickupMotion{variationStrength=row.variationStrength,fixDirectionMaxSpeedRad=row.fixDirectionMaxSpeedRad,maxInitialVelocity=row.maxInitialVelocity,maxVelocity=row.maxVelocity,velocityDeceleration=row.velocityDeceleration,velocityAccelerationMax=row.velocityAccelerationMax,velocityAccelerationMin=row.velocityAccelerationMin,pickupDelay=row.pickupDelay,attractionRange=row.attractionRange,pickupRange=row.pickupRange,yPosFromGround=row.yPosFromGround,timeoutMagnetTime=row.timeoutMagnetTime,enableTimeoutMagnet=row.enableTimeoutMagnet!=0};copy.SetActive(true);
                var prefab=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab").GetComponent<CurrencyPickup>();int size=row.size=="Small"?0:row.size=="Medium"?1:2;(pickup.experience?catalog.experiencePickups:catalog.goldPickups)[size]=prefab;UnityEngine.Object.DestroyImmediate(copy);
            }
            var fx=Copy(schema.levelUpEffect,"OriginalHeroLevelUp");fx.SetActive(true);catalog.levelUpEffect=PrefabUtility.SaveAsPrefabAsset(fx,Output+fx.name+".prefab");UnityEngine.Object.DestroyImmediate(fx);
            flow.growthCatalog=catalog;
            foreach(var asset in new UnityEngine.Object[]{flow,catalog}){EditorUtility.SetDirty(asset);if(asset is MonoBehaviour)PrefabUtility.RecordPrefabInstancePropertyModifications(asset);}
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);return "Connected original 30-level hero scaling, six currency orb visuals and monster category rewards";
        }
    }
}
