using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using MZXFake.Gameplay;
using MZXFake.Combat;
namespace MZXFake.Editor
{
    public static class OriginalEconomySetup
    {
        private const string Art="Assets/OriginalArt/",Output="Assets/MZX/Generated/Gameplay/";
        [Serializable] private sealed class Row
        {
            public string source,model,availableEffect,useEffect,fxEnterEditMode,mainEffect,pickupEffect,deathEffect,icon;
            public float health,rotationSpeed,chance;
            public int amount;
            public float variationStrength,fixDirectionMaxSpeedRad,maxInitialVelocity,maxVelocity,velocityDeceleration,velocityAccelerationMax,velocityAccelerationMin,pickupDelay,attractionRange,pickupRange,yPosFromGround,timeoutMagnetTime;
            public bool enableTimeoutMagnet;
        }
        [Serializable] private sealed class Schema {public Row well,dust,gold,dustStone,goldStone,wellModifier;}
        private static GameObject Copy(Row row,string name)
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(Art+row.source);if(source==null)throw new Exception("Missing original economy art "+row.source);
            var copy=UnityEngine.Object.Instantiate(source);copy.SetActive(false);copy.name=name;
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            foreach(var collider in copy.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.playOnAwake=true;var renderer=p.GetComponent<ParticleSystemRenderer>();if(renderer!=null)renderer.enableGPUInstancing=false;}
            Adapt(copy);return copy;
        }
        private static GameObject Child(GameObject copy,string path)
        {var child=copy.transform.Find(path);if(child==null)throw new Exception("Original economy child missing "+copy.name+"/"+path);return child.gameObject;}
        public static void Adapt(GameObject copy)
        {
            foreach(var renderer in copy.GetComponentsInChildren<Renderer>(true))
            {
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    var raw=materials[i];if(raw==null)continue;bool particle=renderer is ParticleSystemRenderer;
                    string path=Output+"EconomyMat_"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(raw))+(particle?"_Particle":"_Mesh")+".mat";
                    var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat==null){mat=new Material(Shader.Find(particle?"Universal Render Pipeline/Particles/Unlit":"Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,path);}
                    Texture texture=null;string textureKey=null;
                    foreach(var key in new[]{"_BaseMap","_MainTex","_FBMainMask","_MainMask","_Mask","Texture2D_F593E37E"})if(raw.HasProperty(key) && raw.GetTexture(key)!=null){texture=raw.GetTexture(key);textureKey=key;break;}
                    var color=raw.HasProperty("_BaseColor")?raw.GetColor("_BaseColor"):raw.HasProperty("_Color")?raw.GetColor("_Color"):Color.white;
                    bool packedMask=particle && raw.shader.name.Contains("Shoot&Hit");
                    if(packedMask)
                    {
                        mat.shader=Shader.Find("MZX/Original Elemental Mask");mat.SetTexture("_MainTex",texture);mat.SetColor("_Tint",color);mat.SetFloat("_UseRamp",0);
                        if(textureKey!=null){mat.SetTextureScale("_MainTex",raw.GetTextureScale(textureKey));mat.SetTextureOffset("_MainTex",raw.GetTextureOffset(textureKey));}
                        mat.renderQueue=3000;EditorUtility.SetDirty(mat);materials[i]=mat;continue;
                    }
                    mat.SetTexture("_BaseMap",texture);mat.SetColor("_BaseColor",color);
                    if(textureKey!=null){mat.SetTextureScale("_BaseMap",raw.GetTextureScale(textureKey));mat.SetTextureOffset("_BaseMap",raw.GetTextureOffset(textureKey));}
                    if(particle)
                    {
                        bool additive=raw.shader.name.Contains("Add");mat.SetFloat("_Surface",1);mat.SetFloat("_Blend",additive?2:0);mat.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);mat.SetFloat("_DstBlend",(float)(additive?UnityEngine.Rendering.BlendMode.One:UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));mat.SetFloat("_ZWrite",0);mat.SetFloat("_Cull",0);mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");mat.renderQueue=3000;
                    }
                    else
                    {
                        mat.SetFloat("_Smoothness",raw.HasProperty("_Smoothness")?raw.GetFloat("_Smoothness"):.2f);
                        foreach(var key in new[]{"_EmissionMap","_BumpMap","_OcclusionMap","_MetallicGlossMap","_DetailAlbedoMap","_DetailNormalMap","_DetailMask"})
                            if(raw.HasProperty(key) && mat.HasProperty(key)){mat.SetTexture(key,raw.GetTexture(key));mat.SetTextureScale(key,raw.GetTextureScale(key));mat.SetTextureOffset(key,raw.GetTextureOffset(key));}
                        if(raw.HasProperty("_EmissionColor")){mat.SetColor("_EmissionColor",raw.GetColor("_EmissionColor"));mat.EnableKeyword("_EMISSION");}
                        if(mat.GetTexture("_BumpMap")!=null)mat.EnableKeyword("_NORMALMAP");if(mat.GetTexture("_MetallicGlossMap")!=null)mat.EnableKeyword("_METALLICSPECGLOSSMAP");
                        if(mat.GetTexture("_DetailAlbedoMap")!=null)mat.EnableKeyword("_DETAIL_MULX2");
                        foreach(var key in new[]{"_BumpScale","_Metallic","_OcclusionStrength"})if(raw.HasProperty(key) && mat.HasProperty(key))mat.SetFloat(key,raw.GetFloat(key));
                    }
                    EditorUtility.SetDirty(mat);materials[i]=mat;
                }
                renderer.sharedMaterials=materials;
            }
        }
        public static string Connect()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null || flow.run.CurrentEnvironment!=null && EditorApplication.isPlaying)throw new Exception("Open WorldPrototype outside play mode");
            var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/economy-schema.json"));
            var catalog=AssetDatabase.LoadAssetAtPath<WorldEconomyCatalog>(Output+"WorldEconomyCatalog.asset");if(catalog==null){catalog=ScriptableObject.CreateInstance<WorldEconomyCatalog>();AssetDatabase.CreateAsset(catalog,Output+"WorldEconomyCatalog.asset");}
            var well=Copy(schema.well,"OriginalUpgradeWell");var wellVisual=well.AddComponent<UpgradeWellVisual>();wellVisual.openEffect=Child(well,schema.well.fxEnterEditMode);wellVisual.upgradeEffect=Child(well,schema.well.useEffect);wellVisual.openEffect.SetActive(false);wellVisual.upgradeEffect.SetActive(false);well.SetActive(true);
            catalog.well=PrefabUtility.SaveAsPrefabAsset(well,Output+well.name+".prefab").GetComponent<UpgradeWellVisual>();UnityEngine.Object.DestroyImmediate(well);
            foreach(bool gold in new[]{true,false})
            {
                var row=gold?schema.goldStone:schema.dustStone;var copy=Copy(row,gold?"OriginalGoldStone":"OriginalDreamDustStone");var entity=copy.AddComponent<CombatEntity>();entity.maxHealth=row.health;entity.faction=1;entity.isResource=true;
                var stone=copy.AddComponent<ResourceStone>();stone.gold=gold;stone.amount=row.amount;stone.rotationSpeed=row.rotationSpeed;stone.model=Child(copy,row.model);stone.deathEffect=Child(copy,row.deathEffect);stone.deathEffect.SetActive(false);copy.SetActive(true);
                var prefab=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab").GetComponent<ResourceStone>();if(gold)catalog.goldStone=prefab;else catalog.dustStone=prefab;UnityEngine.Object.DestroyImmediate(copy);
                row=gold?schema.gold:schema.dust;copy=Copy(row,gold?"OriginalGoldPickup":"OriginalDreamDustPickup");var pickup=copy.AddComponent<CurrencyPickup>();pickup.gold=gold;pickup.mainEffect=Child(copy,row.mainEffect);pickup.pickupEffect=Child(copy,row.pickupEffect);pickup.pickupEffect.SetActive(false);
                pickup.motion=new OriginalPickupMotion{variationStrength=row.variationStrength,fixDirectionMaxSpeedRad=row.fixDirectionMaxSpeedRad,maxInitialVelocity=row.maxInitialVelocity,maxVelocity=row.maxVelocity,velocityDeceleration=row.velocityDeceleration,velocityAccelerationMax=row.velocityAccelerationMax,velocityAccelerationMin=row.velocityAccelerationMin,pickupDelay=row.pickupDelay,attractionRange=row.attractionRange,pickupRange=row.pickupRange,yPosFromGround=row.yPosFromGround,timeoutMagnetTime=row.timeoutMagnetTime,enableTimeoutMagnet=row.enableTimeoutMagnet};copy.SetActive(true);
                var saved=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab").GetComponent<CurrencyPickup>();if(gold)catalog.gold=saved;else catalog.dust=saved;UnityEngine.Object.DestroyImmediate(copy);
            }
            catalog.wellRatio=schema.wellModifier.chance;catalog.wellMapIcon=AssetDatabase.LoadAssetAtPath<Sprite>(Art+schema.wellModifier.icon);
            if(catalog.wellMapIcon==null)throw new Exception("Missing original well map icon");
            var service=flow.GetComponent<WorldEconomy>()??flow.gameObject.AddComponent<WorldEconomy>();service.flow=flow;service.catalog=catalog;flow.economy=service;
            foreach(var asset in new UnityEngine.Object[]{service,flow,catalog}){EditorUtility.SetDirty(asset);if(!(asset is ScriptableObject))PrefabUtility.RecordPrefabInstancePropertyModifications(asset);}
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);return "Connected original upgrade well, resource stones, dust and gold pickups with persistent room state";
        }
    }
}
