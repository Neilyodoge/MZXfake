using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using MZXFake.Gameplay;

namespace MZXFake.Editor
{
    public static class OriginalBuildcraftSetup
    {
        private const string Art="Assets/OriginalArt/",Output="Assets/MZX/Generated/Gameplay/";
        [Serializable] private sealed class EffectRow{public string name,source,path;}
        [Serializable] private sealed class Row{public int kind,rarity;public string title,source,icon;public GemParameter[] parameters;public GemConstant[] constants;public EffectRow[] effects;}
        [Serializable] private sealed class Schema{public Row[] gems;}
        private static GameObject Visual(EffectRow e,int kind)
        {
            var original=AssetDatabase.LoadAssetAtPath<GameObject>(Art+e.source);if(original==null)throw new Exception("Missing original gem art "+e.source);
            var visual=original.transform.Find(e.path);if(visual==null)throw new Exception("Missing gem effect "+e.source+"/"+e.path);
            var copy=UnityEngine.Object.Instantiate(visual.gameObject);copy.transform.SetParent(null,false);copy.name="BuildGem"+kind+e.name;copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            foreach(var c in copy.GetComponentsInChildren<Collider>(true))c.enabled=false;
            typeof(OriginalWorldRewardSetup).GetMethod("AdaptMaterials",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{copy,null});
            foreach(var renderer in copy.GetComponentsInChildren<Renderer>(true))
            {
                if(renderer is ParticleSystemRenderer particlesRenderer)particlesRenderer.enableGPUInstancing=false;
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    var raw=materials[i];if(raw==null || !raw.shader.name.StartsWith("Shader Graphs/"))continue;
                    Texture texture=null;foreach(var key in new[]{"_MainTex","_BaseMap","_Mask","_MainMask"})if(raw.HasProperty(key) && raw.GetTexture(key)!=null){texture=raw.GetTexture(key);break;}
                    if(texture==null)continue;
                    string fixedPath=Output+"GemGraph_"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(raw))+".mat";var fixedMat=AssetDatabase.LoadAssetAtPath<Material>(fixedPath);
                    if(fixedMat==null){fixedMat=new Material(Shader.Find("MZX/Original Elemental Mask"));AssetDatabase.CreateAsset(fixedMat,fixedPath);}
                    fixedMat.SetTexture("_MainTex",texture);fixedMat.SetFloat("_UseRamp",0);fixedMat.SetColor("_Tint",raw.HasProperty("_Color")?raw.GetColor("_Color"):raw.HasProperty("_FrontFacesColor")?raw.GetColor("_FrontFacesColor"):Color.white);EditorUtility.SetDirty(fixedMat);materials[i]=fixedMat;
                }
                renderer.sharedMaterials=materials;
                var old=renderer.sharedMaterial;if(old==null || !old.shader.name.Contains("Particle") || !old.HasProperty("_BaseMap") || old.GetTexture("_BaseMap")==null)continue;
                string path=Output+"GemMask_"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(old))+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(mat==null){mat=new Material(Shader.Find("MZX/Original Elemental Mask"));AssetDatabase.CreateAsset(mat,path);}
                mat.SetTexture("_MainTex",old.GetTexture("_BaseMap"));mat.SetTextureScale("_MainTex",old.GetTextureScale("_BaseMap"));mat.SetFloat("_UseRamp",0);mat.SetColor("_Tint",old.GetColor("_BaseColor"));EditorUtility.SetDirty(mat);renderer.sharedMaterial=mat;
            }
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){p.gameObject.SetActive(true);var main=p.main;main.playOnAwake=true;main.loop=false;p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
            copy.SetActive(true);var result=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return result;
        }
        private static readonly string[] Descriptions={
            "所镶嵌记忆的伤害转为火焰并增加 7.5%，全身火元素效果提高 25%；随品质成长。",
            "施放此记忆后，获得 22 攻速，持续 5 秒；随品质成长。",
            "施放此记忆或此记忆造成火焰伤害后，获得 20% 移速，持续 2.5 秒并逐渐衰减；随品质成长。",
            "战斗中施放此记忆后，每约 0.357 秒回复 2.5 体力，共 14 次；再次施放重新开始，回复随品质成长。",
            "此记忆治疗或给予护盾时，目标获得 8 攻速和 8% 移速，持续 2 秒；自身效果减半，随品质成长。",
            "此记忆治疗量增加 20%，溢出的治疗量有 30% 转为自身护盾，持续 2 秒；治疗增幅随品质成长。",
            "每 8 秒强化一次施放，此次记忆伤害增加 20%，光属性伤害增加 36%；随品质成长。",
            "每 8 秒强化一次施放，对每个目标的首次命中额外造成 200% AP 伤害；随品质成长。",
            "目标体力越低，此记忆伤害越高；在体力不高于 20% 时达到最大 25% 增伤，随品质成长。",
            "此记忆对受寒气或眩晕影响的目标增伤 25%，随品质成长。",
            "受到伤害后体力不高于 40% 时，消耗最多 80 品质，回复最多 40% 体力上限；至少保留 10 品质，冷却 4 秒。",
            "施放此记忆时清除自身各类元素状态，每清除一种回复 100% AP 体力；冷却 4 秒，回复随品质成长。",
            "每 15 秒强化一次施放，1.5 秒内此记忆造成伤害的 12% 回复自身，比例随品质成长。",
            "此记忆每次命中给予 5 护盾，持续 2 秒，寒气命中倍率 1.8；按命中系数缩放，随品质成长。",
            "战斗中获得护盾时，护盾量的 10% 转为体力；此记忆的治疗量按已装备寒气记忆数额外增加 15%，随品质成长。",
            "施放此记忆后暴击率增加 15%，持续 5 秒；受到敌人伤害后结束，随品质成长。",
            "施放此记忆后攻击力增加 10%，攻击效果触发时回复 4 体力，持续 5 秒；随品质成长。",
            "首次进入新房间时，随机提升同记忆槽另一精粹 10 品质并获得 15 金币；金币随品质成长，返回旧房间不重复触发。",
            "自身光属性命中按命中系数返还此记忆 4% 剩余冷却，终极槽效果为 40%；同时返还槽内精粹冷却，随品质成长。",
            "此记忆每次命中获得 5 攻速，普通命中最多 10，暗命中最多 20；持续 3 秒，随品质成长。"
        };
        private static object UI(string method,params object[] args)=>typeof(OriginalMemorySetup).GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
        public static string Connect()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null)throw new Exception("Open WorldPrototype");
            var p=flow.progression;var catalog=p.catalog;var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/buildcraft-schema.json"));var list=catalog.gems.ToList();
            foreach(var row in schema.gems)
            {
                var d=new GemDefinition{kind=(GemKind)row.kind,title=row.title,source=row.source,rarity=row.rarity,icon=AssetDatabase.LoadAssetAtPath<Sprite>(Art+row.icon),description=Descriptions[row.kind-3],parameters=row.parameters,constants=row.constants,visuals=row.effects.Select(e=>new GemVisual{name=e.name,prefab=Visual(e,row.kind)}).ToArray()};
                if(d.icon==null)throw new Exception("Missing original gem icon "+row.icon);
                int at=list.FindIndex(g=>g.kind==d.kind);if(at<0)list.Add(d);else list[at]=d;
            }
            catalog.gems=list.ToArray();EditorUtility.SetDirty(catalog);
            var runtime=flow.GetComponent<GemRuntime>()??flow.gameObject.AddComponent<GemRuntime>();runtime.progression=p;p.gemRuntime=runtime;EditorUtility.SetDirty(runtime);EditorUtility.SetDirty(p);
            var view=p.view;var content=flow.skills.transform.Find("Content");
            UI("Rect",flow.skills.transform,new Vector2(1400,880),new Vector2(0,10));UI("Rect",content,new Vector2(1300,770),Vector2.zero);UI("Rect",flow.skills.transform.Find("Title"),new Vector2(1380,60),new Vector2(0,430));
            view.growthWallet=(TMP_Text)UI("Text",flow,content,"GrowthWallet",new Vector2(1250,32),new Vector2(0,360),18);
            view.upgrade=(Button)UI("Button",flow,content,"UpgradeItem",new Vector2(270,46),new Vector2(-380,-310),"升级");
            view.merge=(Button)UI("Button",flow,content,"MergeGem",new Vector2(270,46),new Vector2(0,-310),"合并同类精粹");
            view.dismantle=(Button)UI("Button",flow,content,"DismantleItem",new Vector2(270,46),new Vector2(380,-310),"拆解");
            UI("Rect",view.notice.transform,new Vector2(1250,40),new Vector2(0,-365));
            var guide=flow.guide.transform.Find("Generic Window/CombatInstructions")?.GetComponent<TMP_Text>();
            if(guide!=null && !guide.text.Contains("梦尘升级")){guide.text+="\nK：梦尘升级、同类精粹合并、背包拆解\n地面物品：靠近 E 拾取，F 连按三次拆解\n普通/稀有精粹：元素转化、治疗护盾和施放增益";EditorUtility.SetDirty(guide);PrefabUtility.RecordPrefabInstancePropertyModifications(guide);}
            foreach(var t in flow.skills.GetComponentsInChildren<Transform>(true)){EditorUtility.SetDirty(t);PrefabUtility.RecordPrefabInstancePropertyModifications(t);foreach(var c in t.GetComponents<Component>())if(c!=null){EditorUtility.SetDirty(c);PrefabUtility.RecordPrefabInstancePropertyModifications(c);}}
            EditorUtility.SetDirty(view);PrefabUtility.RecordPrefabInstancePropertyModifications(view);PrefabUtility.RecordPrefabInstancePropertyModifications(p);
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);
            return "Connected 23 gems, source effects, original rarity pool and growth controls";
        }
    }
}
