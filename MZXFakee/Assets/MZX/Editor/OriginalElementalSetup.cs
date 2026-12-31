using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using MZXFake.Combat;
using MZXFake.Gameplay;
using MZXFake.UI;

namespace MZXFake.Editor
{
    public static class OriginalElementalSetup
    {
        private const string Art="Assets/OriginalArt/",Output="Assets/MZX/Generated/Gameplay/";
        [Serializable] private sealed class Definition
        {public string kind,source,icon,effectPath;public int maxStacks;public float duration,heroMultiplier,bossMultiplier;}
        [Serializable] private sealed class Schema {public Definition[] elements;public float identityOnFireAmp,identityProcCoefficient;}
        private static GameObject Effect(Definition source)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Art+source.source);
            var visual=prefab.transform.Find(source.effectPath);if(visual==null)throw new Exception("Missing original elemental effect "+source.source);
            var copy=UnityEngine.Object.Instantiate(visual.gameObject);copy.name="Original"+source.kind+"Element";copy.SetActive(false);copy.transform.SetParent(null,false);
            copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;
            // Remove unavailable logic only from this newly generated visual copy.
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            foreach(var collider in copy.GetComponentsInChildren<Collider>(true))collider.enabled=false;
            // Reuse the scoped material translation already used by original world loot visuals.
            typeof(OriginalWorldRewardSetup).GetMethod("AdaptMaterials",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{copy,null});
            foreach(var renderer in copy.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                bool fire=source.kind=="Fire" && renderer.name=="Particle System",dark=(source.kind=="Dark" || source.kind=="Cold") && renderer.name=="Ice Smoke (1)";
                bool other=source.kind=="Cold" && renderer.name=="Ice Dust (1)" || source.kind=="Light";
                if(!fire && !dark && !other)continue;
                var original=renderer.sharedMaterial;var texture=original.GetTexture(fire?"_MVMainMask":"_BaseMap");
                if(texture==null)throw new Exception("Original elemental mask missing "+source.kind);
                string path=Output+"Original"+source.kind+(other?renderer.name.Replace(" ",""):"")+"MaskMaterial.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(mat==null){mat=new Material(Shader.Find("MZX/Original Elemental Mask"));AssetDatabase.CreateAsset(mat,path);}
                mat.SetTexture("_MainTex",texture);mat.SetFloat("_UseRamp",fire?1:0);mat.SetColor("_Tint",Color.white);
                if(fire)mat.SetTexture("_Ramp",original.GetTexture("_Ramp"));EditorUtility.SetDirty(mat);renderer.sharedMaterial=mat;
            }
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){p.gameObject.SetActive(true);var main=p.main;main.playOnAwake=true;main.loop=true;}
            copy.SetActive(true);var saved=PrefabUtility.SaveAsPrefabAsset(copy,Output+copy.name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return saved;
        }
        private static void Rect(RectTransform r,Vector2 size,Vector2 position)
        {r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.localScale=Vector3.one;r.localRotation=Quaternion.identity;r.anchoredPosition=position;r.sizeDelta=size;}
        private static void AddHud(GameObject root,GameplayFlow flow,ElementalCatalog catalog)
        {
            AddShield(root);var hud=root.GetComponent<OriginalElementHud>()??root.AddComponent<OriginalElementHud>();
            var group=root.transform.Find("Status Effects");if(group==null)throw new Exception("Missing original healthbar status group");
            group.gameObject.SetActive(true);foreach(var layout in group.GetComponents<LayoutGroup>())layout.enabled=false;
            foreach(var fitter in group.GetComponents<ContentSizeFitter>())fitter.enabled=false;
            Rect((RectTransform)group,new Vector2(200,30),new Vector2(0,32));
            for(int i=0;i<4;i++)
            {
                string name=new[]{"Fire","Cold","Light","Dark"}[i];var elementalDefinition=catalog.Definition((CombatElement)Enum.Parse(typeof(CombatElement),name));var image=group.Find(name+"ElementIcon")?.GetComponent<Image>();
                if(image==null)image=new GameObject(name+"ElementIcon",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
                image.transform.SetParent(group,false);image.sprite=elementalDefinition.icon;image.preserveAspect=true;image.raycastTarget=false;
                Rect(image.rectTransform,new Vector2(25,25),new Vector2(-85+i*50,0));
                var text=group.Find(name+"ElementStacks")?.GetComponent<TMP_Text>();if(text==null)text=UnityEngine.Object.Instantiate(flow.hud.resultSubtitle,group);
                text.name=name+"ElementStacks";Rect(text.rectTransform,new Vector2(26,25),new Vector2(-63+i*50,0));text.fontSize=17;text.color=Color.white;text.alignment=TextAlignmentOptions.Center;text.raycastTarget=false;text.enableWordWrapping=false;text.text="";
                if(i==0){hud.fireIcon=image;hud.fireText=text;}else if(i==1){hud.coldIcon=image;hud.coldText=text;}else if(i==2){hud.lightIcon=image;hud.lightText=text;}else{hud.darkIcon=image;hud.darkText=text;}
                image.gameObject.SetActive(false);text.gameObject.SetActive(false);
            }
        }
        private static void AddShield(GameObject root)
        {
            var bar=root.GetComponent<OriginalWorldHealthBar>();if(bar==null || bar.fill==null)return;
            if(bar.shieldFill==null){bar.shieldFill=UnityEngine.Object.Instantiate(bar.fill,bar.fill.transform.parent);bar.shieldFill.name="OriginalShieldFill";}
            bar.shieldFill.color=new Color(.7f,.95f,1,1);bar.shieldFill.raycastTarget=false;bar.shieldFill.transform.SetAsLastSibling();bar.shieldFill.gameObject.SetActive(false);
        }
        private static void Record(GameObject root)
        {
            foreach(var t in root.GetComponentsInChildren<Transform>(true))
            {EditorUtility.SetDirty(t.gameObject);PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);foreach(var c in t.GetComponents<Component>())if(c!=null){EditorUtility.SetDirty(c);PrefabUtility.RecordPrefabInstancePropertyModifications(c);}}
        }
        public static string Connect()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null)throw new Exception("Open WorldPrototype");
            var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/elemental-schema.json"));
            var catalog=AssetDatabase.LoadAssetAtPath<ElementalCatalog>(Output+"ElementalCatalog.asset");
            if(catalog==null){catalog=ScriptableObject.CreateInstance<ElementalCatalog>();AssetDatabase.CreateAsset(catalog,Output+"ElementalCatalog.asset");}
            foreach(var d in schema.elements)
            {
                var definition=new ElementalDefinition{icon=AssetDatabase.LoadAssetAtPath<Sprite>(Art+d.icon),effect=Effect(d),maxStacks=d.maxStacks,duration=d.duration,heroMultiplier=d.heroMultiplier,bossMultiplier=d.bossMultiplier};
                if(definition.icon==null)throw new Exception("Missing original element icon "+d.icon);
                switch(d.kind){case "Fire":catalog.fire=definition;break;case "Dark":catalog.dark=definition;break;case "Cold":catalog.cold=definition;break;case "Light":catalog.light=definition;break;}
            }
            catalog.identityOnFireAmp=schema.identityOnFireAmp;catalog.identityProcCoefficient=schema.identityProcCoefficient;EditorUtility.SetDirty(catalog);
            var player=flow.run.round.player;player.elementalCatalog=catalog;player.elementalKind=ElementalVictimKind.Hero;Record(player.gameObject);
            foreach(var monster in flow.run.encounter.catalog.monsters)
            {
                var path=AssetDatabase.GetAssetPath(monster.prefab);var root=PrefabUtility.LoadPrefabContents(path);
                var entity=root.GetComponent<CombatEntity>();entity.elementalCatalog=catalog;entity.elementalKind=monster.kind==ForestMonsterKind.BossDemon?ElementalVictimKind.Boss:ElementalVictimKind.Regular;
                PrefabUtility.SaveAsPrefabAsset(root,path);PrefabUtility.UnloadPrefabContents(root);
            }
            var barPath=AssetDatabase.GetAssetPath(flow.healthBarPrefab);var enemyBar=PrefabUtility.LoadPrefabContents(barPath);AddHud(enemyBar,flow,catalog);PrefabUtility.SaveAsPrefabAsset(enemyBar,barPath);PrefabUtility.UnloadPrefabContents(enemyBar);
            foreach(var bar in flow.hud.GetComponentsInChildren<OriginalWorldHealthBar>(true))if(bar.target==player){AddHud(bar.gameObject,flow,catalog);Record(bar.gameObject);}
            var memory=flow.progression.catalog;memory.memories[0].description="发射暗影箭，造成 245% AD 暗伤害并附加暗元素；每层暗元素提高后续暗伤害 5%，最多 5 层。强化箭额外增伤 80%，返还一半冷却。";EditorUtility.SetDirty(memory);
            var guide=flow.guide.transform.Find("Generic Window/CombatInstructions")?.GetComponent<TMP_Text>();
            if(guide!=null){if(!guide.text.Contains("手炮与火蜥粉末附加火焰"))guide.text+="\n手炮与火蜥粉末附加火焰，燃烧目标使粉末增伤\n暗影之箭叠加暗元素，敌人血条显示层数";EditorUtility.SetDirty(guide);PrefabUtility.RecordPrefabInstancePropertyModifications(guide);}
            AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);
            return "Connected original Fire/Dark status effects, typed skill damage and healthbar elemental stacks";
        }
    }
}
