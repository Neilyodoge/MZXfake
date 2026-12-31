using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using MZXFake.Gameplay;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.Editor
{
    public static class OriginalMemorySetup
    {
        private const string Art="Assets/OriginalArt/",Output="Assets/MZX/Generated/Gameplay/";
        [Serializable] private sealed class CurveKey {public float time,value,inSlope,outSlope;}
        [Serializable] private sealed class MemorySchema
        {
            public int kind,hitCount;
            public string title,description,source,abilitySource,icon,flightChild,impactChild,castChild,animationPath;
            public float cooldown,windup,range,speed,targetSpeed,acceleration,collisionRadius,adFactor,apFactor,animationSpeed;
            public bool collideTerrain;
            public Vector2 animationTrim;
            public Vector2[] polygon;
            public CurveKey[] horizontalCurve;
        }
        [Serializable] private sealed class GemSchema {public int kind;public string title,description,source,icon,rangeChild,impactChild;public float value,radius,healthThreshold;}
        [Serializable] private sealed class Schema {public MemorySchema[] memories;public GemSchema[] gems;public string identityIcon;public CurveKey[] gemCurve;}
        private static AnimationCurve Curve(CurveKey[] keys)=>new AnimationCurve(keys.Select(k=>new Keyframe(k.time,k.value,k.inSlope,k.outSlope)).ToArray());
        private static Sprite Icon(string path)
        {var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Art+path);if(sprite==null)throw new Exception("Original icon missing "+path);return sprite;}
        private static GameObject Effect(string source,string path,string name)
        {
            if(string.IsNullOrEmpty(path))return null;
            string output=Output+name+".prefab";
            var previous=AssetDatabase.LoadAssetAtPath<GameObject>(output);if(previous!=null)return previous;
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Art+source);
            var visual=prefab.transform.Find(path);if(visual==null)throw new Exception("Original effect missing "+source+"/"+path);
            var copy=UnityEngine.Object.Instantiate(visual.gameObject);copy.name=name;copy.transform.SetParent(null,false);copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;
            // Remove only missing logic on this new visual copy, retaining the imported source asset.
            foreach(var t in copy.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.playOnAwake=true;main.loop=false;p.gameObject.SetActive(true);p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}
            copy.SetActive(true);var result=PrefabUtility.SaveAsPrefabAsset(copy,output);UnityEngine.Object.DestroyImmediate(copy);return result;
        }
        public static string PrepareCatalog()
        {
            var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/memory-progression-schema.json"));
            var catalog=AssetDatabase.LoadAssetAtPath<MemoryCatalog>(Output+"MemoryCatalog.asset");
            if(catalog==null){catalog=ScriptableObject.CreateInstance<MemoryCatalog>();AssetDatabase.CreateAsset(catalog,Output+"MemoryCatalog.asset");}
            catalog.memories=schema.memories.Select(s=>new MemoryDefinition{kind=(MemoryKind)s.kind,title=s.title,description=s.description,source=s.source,icon=Icon(s.icon),cooldown=s.cooldown,windup=s.windup,range=s.range,speed=s.speed,targetSpeed=s.targetSpeed,acceleration=s.acceleration,collisionRadius=s.collisionRadius,adFactor=s.adFactor,apFactor=s.apFactor,hitCount=s.hitCount,collideTerrain=s.collideTerrain,polygon=s.polygon,horizontalCurve=Curve(s.horizontalCurve),animation=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+s.animationPath),animationTrim=s.animationTrim,animationSpeed=s.animationSpeed,flight=Effect(s.abilitySource,s.flightChild,"Memory"+s.kind+"Flight"),impact=Effect(s.abilitySource,s.impactChild,"Memory"+s.kind+"Impact"),castEffect=Effect(s.abilitySource,s.castChild,"Memory"+s.kind+"Cast")}).ToArray();
            catalog.gems=schema.gems.Select(s=>new GemDefinition{kind=(GemKind)s.kind,title=s.title,description=s.description,source=s.source,icon=Icon(s.icon),value=s.value,radius=s.radius,healthThreshold=s.healthThreshold,rangeEffect=Effect(s.source,s.rangeChild,"Gem"+s.kind+"Range"),impact=Effect(s.source,s.impactChild,"Gem"+s.kind+"Impact")}).ToArray();
            catalog.memories[0].empoweredFlight=Effect(schema.memories[0].abilitySource,"Empowered Fly","DarkBoltEmpoweredFlight");catalog.memories[0].empoweredImpact=Effect(schema.memories[0].abilitySource,"Fx Empowered Hit","DarkBoltEmpoweredImpact");
            const string identity="Dew/Heroes/Hero_Lacerta/D_SalamanderPowder/";
            catalog.identityIcon=Icon(schema.identityIcon);catalog.identityExplosion=Effect(identity+"St_D_SalamanderPowder.prefab","Big","SalamanderExplosion");catalog.identityCharge=Effect(identity+"St_D_SalamanderPowder.prefab","Weapon Charge Effect","SalamanderCharge");
            catalog.identityFlight=Effect(identity+"Ai_D_SalamanderPowder_Projectile.prefab","FX_Shoot_06_projectile","SalamanderFlight");catalog.identityImpact=Effect(identity+"Ai_D_SalamanderPowder_Projectile.prefab","Hit","SalamanderImpact");catalog.gemQualityCurve=Curve(schema.gemCurve);
            EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();return "Prepared original memory/gem icons, animations and effects";
        }
        private static void Rect(Transform target,Vector2 size,Vector2 position)
        {
            foreach(var layout in target.GetComponents<LayoutGroup>())layout.enabled=false;
            foreach(var fit in target.GetComponents<ContentSizeFitter>())fit.enabled=false;
            var rect=(RectTransform)target;rect.localScale=Vector3.one;rect.localRotation=Quaternion.identity;rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);rect.sizeDelta=size;rect.anchoredPosition=position;
        }
        private static TMP_Text Text(GameplayFlow flow,Transform parent,string name,Vector2 size,Vector2 position,int font=20)
        {
            var existing=parent.Find(name)?.GetComponent<TMP_Text>();
            var text=existing??UnityEngine.Object.Instantiate(flow.hud.resultSubtitle,parent);text.name=name;Rect(text.transform,size,position);text.fontSize=font;text.color=Color.white;text.alignment=TextAlignmentOptions.Center;text.enableWordWrapping=true;text.raycastTarget=false;text.gameObject.SetActive(true);return text;
        }
        private static Button Button(GameplayFlow flow,Transform parent,string name,Vector2 size,Vector2 position,string label)
        {
            var button=parent.Find(name)?.GetComponent<Button>();if(button==null){button=UnityEngine.Object.Instantiate(flow.closeButton,parent);button.name=name;}
            button.onClick.RemoveAllListeners();Rect(button.transform,size,position);button.gameObject.SetActive(true);button.interactable=true;
            foreach(var layout in button.GetComponentsInChildren<LayoutGroup>(true))layout.enabled=false;
            foreach(var fit in button.GetComponentsInChildren<ContentSizeFitter>(true))fit.enabled=false;
            foreach(var t in button.GetComponentsInChildren<TMP_Text>(true))t.gameObject.SetActive(false);
            var text=Text(flow,button.transform,"ActionLabel",size-Vector2.one*12,Vector2.zero,20);text.text=label;
            foreach(var g in button.GetComponentsInChildren<Graphic>(true))g.raycastTarget=false;
            var background=button.GetComponent<Graphic>();background.raycastTarget=true;
            return button;
        }
        private static Image Picture(GameplayFlow flow,Transform parent,string name,Vector2 position,Vector2 size)
        {
            var icon=parent.Find(name)?.GetComponent<Image>();if(icon==null){icon=UnityEngine.Object.Instantiate(flow.rewardIcons[0],parent);icon.name=name;}
            Rect(icon.transform,size,position);icon.preserveAspect=true;icon.raycastTarget=false;icon.color=Color.white;icon.gameObject.SetActive(true);return icon;
        }
        private static void Record(GameObject root)
        {
            foreach(var t in root.GetComponentsInChildren<Transform>(true))
            {EditorUtility.SetDirty(t.gameObject);PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);foreach(var c in t.GetComponents<Component>())if(c!=null){EditorUtility.SetDirty(c);PrefabUtility.RecordPrefabInstancePropertyModifications(c);}}
        }
        public static string ConnectUI()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();if(flow==null)throw new Exception("Open WorldPrototype first");
            var p=flow.GetComponent<MemoryProgression>()??flow.gameObject.AddComponent<MemoryProgression>();flow.progression=p;p.flow=flow;p.catalog=AssetDatabase.LoadAssetAtPath<MemoryCatalog>(Output+"MemoryCatalog.asset");
            var combat=flow.run.round.player.GetComponent<LacertaCombat>();combat.progression=p;
            var view=flow.GetComponent<ProgressionUI>()??flow.gameObject.AddComponent<ProgressionUI>();p.view=view;view.progression=p;
            Rect(flow.skills.transform,new Vector2(1400,790),new Vector2(0,20));Rect(flow.skills.transform.Find("Title"),new Vector2(1380,60),new Vector2(0,395));
            foreach(var t in flow.skills.transform.Find("Title").GetComponentsInChildren<TMP_Text>(true)){Rect(t.transform,new Vector2(1300,60),Vector2.zero);t.text="拉塞尔塔 · 记忆与宝石";t.fontSize=30;t.enableWordWrapping=false;}
            var content=flow.skills.transform.Find("Content");Rect(content,new Vector2(1300,680),Vector2.zero);
            foreach(Transform child in content)child.gameObject.SetActive(false);
            view.slots=new TMP_Text[6];view.slotIcons=new Image[6];view.slotButtons=new Button[6];
            for(int i=0;i<6;i++)
            {var b=Button(flow,content,"EquipmentSlot_"+i,new Vector2(200,155),new Vector2((i-2.5f)*212,258),"");view.slotButtons[i]=b;view.slots[i]=b.GetComponentInChildren<TMP_Text>();Rect(view.slots[i].transform,new Vector2(180,85),new Vector2(0,-30));view.slots[i].fontSize=18;view.slotIcons[i]=Picture(flow,b.transform,"SlotIcon",new Vector2(0,48),new Vector2(48,48));}
            view.inventoryButtons=new Button[8];view.inventoryIcons=new Image[8];view.inventoryLabels=new TMP_Text[8];
            for(int i=0;i<8;i++)
            {var b=Button(flow,content,"Inventory_"+i,new Vector2(285,95),new Vector2((i%4-1.5f)*304,115-(i/4)*105),"");view.inventoryButtons[i]=b;view.inventoryLabels[i]=b.GetComponentInChildren<TMP_Text>();Rect(view.inventoryLabels[i].transform,new Vector2(208,82),new Vector2(34,0));view.inventoryLabels[i].fontSize=18;view.inventoryIcons[i]=Picture(flow,b.transform,"InventoryIcon",new Vector2(-107,0),new Vector2(60,60));}
            view.pageLabel=Text(flow,content,"InventoryPage",new Vector2(900,40),new Vector2(0,-66),19);
            view.previous=Button(flow,content,"PreviousPage",new Vector2(120,40),new Vector2(-540,-66),"上一页");view.next=Button(flow,content,"NextPage",new Vector2(120,40),new Vector2(540,-66),"下一页");
            view.itemDescription=Text(flow,content,"ItemDescription",new Vector2(1150,125),new Vector2(0,-150),22);
            view.notice=Text(flow,content,"EquipmentNotice",new Vector2(1250,45),new Vector2(0,-308),20);
            view.unequip=Button(flow,content,"Unequip",new Vector2(270,50),new Vector2(-180,-247),"卸下到背包");view.sell=Button(flow,content,"Sell",new Vector2(270,50),new Vector2(180,-247),"出售");
            // Extend the current original shop by cloning its three existing merchandise cards.
            var buttons=flow.shopButtons.ToList();var labels=flow.shopNames.ToList();var icons=flow.shopIcons.ToList();var prices=flow.shopPrices.ToList();
            for(int i=buttons.Count;i<6;i++)
            {var card=UnityEngine.Object.Instantiate(buttons[0],flow.shop.transform.Find("Content"));card.name="Choice_"+i;card.onClick.RemoveAllListeners();buttons.Add(card);labels.Add(card.transform.Find("ChoiceName").GetComponent<TMP_Text>());icons.Add(card.transform.Find("Icon Group/Skill Icon").GetComponent<Image>());prices.Add(card.transform.Find("Price Group/Cost Display/Gold Cost/Text (TMP)").GetComponent<TMP_Text>());}
            flow.shopButtons=buttons.ToArray();flow.shopNames=labels.ToArray();flow.shopIcons=icons.ToArray();flow.shopPrices=prices.ToArray();
            Rect(flow.shop.transform,new Vector2(1460,570),new Vector2(0,45));Rect(flow.shop.transform.Find("Content"),new Vector2(1400,310),new Vector2(0,30));
            for(int i=0;i<6;i++)
            {
                var card=flow.shopButtons[i].transform;
                Rect(card,new Vector2(210,275),new Vector2((i-2.5f)*226,0));
                Rect(card.Find("Icon Group"),new Vector2(190,130),new Vector2(0,55));
                Rect(flow.shopIcons[i].transform,new Vector2(100,100),Vector2.zero);flow.shopIcons[i].preserveAspect=true;
                Rect(flow.shopNames[i].transform,new Vector2(195,70),new Vector2(0,-40));flow.shopNames[i].fontSize=19;flow.shopNames[i].alignment=TextAlignmentOptions.Center;flow.shopNames[i].color=Color.white;
                var price=card.Find("Price Group");Rect(price,new Vector2(195,40),new Vector2(0,-110));
                Rect(price.Find("Cost Display"),new Vector2(195,40),Vector2.zero);
                var gold=price.Find("Cost Display/Gold Cost");Rect(gold,new Vector2(170,40),Vector2.zero);
                Rect(flow.shopPrices[i].transform,new Vector2(125,40),new Vector2(18,0));flow.shopPrices[i].fontSize=19;flow.shopPrices[i].alignment=TextAlignmentOptions.Center;
                foreach(var image in gold.GetComponentsInChildren<Image>(true))Rect(image.transform,new Vector2(24,24),new Vector2(-65,0));
            }
            var shopTitle=Text(flow,flow.shop.transform,"ShopTitle",new Vector2(1380,60),new Vector2(0,270),30);shopTitle.text="商人 · 记忆与宝石";
            view.shopWallet=Text(flow,flow.shop.transform,"ShopWallet",new Vector2(1000,45),new Vector2(0,-175),23);
            view.openInventory=Button(flow,flow.shop.transform,"OpenInventory",new Vector2(270,50),new Vector2(-180,-235),"背包与装备  K");view.refreshShop=Button(flow,flow.shop.transform,"RefreshStock",new Vector2(270,50),new Vector2(180,-235),"刷新 · 1 白金币");
            foreach(var t in flow.reward.transform.Find("Title").GetComponentsInChildren<TMP_Text>(true))t.text="清场奖励 · 获得一件物品";
            var instructions=flow.guide.transform.Find("Generic Window/CombatInstructions")?.GetComponent<TMP_Text>();
            if(instructions!=null)instructions.text="WASD 移动 · 鼠标瞄准 · 左键射击\nQ 手炮 · R 三连射 · 空格闪避\n1 / 2 施放 W / E 槽的记忆 · D 为被动\n进入战斗区触发多波敌人，清场可能获得记忆或精粹\nK 打开背包，选物品后点击技能槽装备或镶嵌\nM 地图 · E 奖励 / 商店 / 推进 · C 角色 · Esc 返回";
            // Original HUD W/E/Identity slots already exist; bind their recovered display components.
            foreach(var slot in new[]{1,2,4})
            {
                var source=flow.hud.skills.First(s=>s.skillType==0);
                var group=flow.hud.transform.Find("Playing View/UI_InGameSkillButtons/QWERDs");
                var name=slot==1?"W":slot==2?"E":"D";
                var target=group.Find(name+"/Skill Button");
                if(target==null)throw new Exception("Original HUD slot missing "+name+" under "+group.name);
                var display=target.GetComponent<OriginalSkillHud>()??target.gameObject.AddComponent<OriginalSkillHud>();display.combat=combat;display.skillType=slot;
                display.icon=target.Find("Icon")?.GetComponent<Image>()??target.GetComponentsInChildren<Image>(true).FirstOrDefault(t=>t.name==source.icon.name);
                display.cooldownFill=target.GetComponentsInChildren<Image>(true).FirstOrDefault(t=>t.name==source.cooldownFill.name);
                display.cooldownText=target.GetComponentsInChildren<OriginalNumberLabel>(true).FirstOrDefault(t=>t.name==source.cooldownText.name);
                display.multipleCharges=target.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name==source.multipleCharges.name)?.gameObject;
                target.gameObject.SetActive(true);
                var originalMask=source.icon.transform.parent.GetComponent<Image>();var iconGroup=target.Find("Icon Mask (Not Actually Mask)");
                var maskImage=iconGroup.GetComponent<Image>()??iconGroup.gameObject.AddComponent<Image>();maskImage.sprite=originalMask.sprite;maskImage.material=null;maskImage.color=Color.white;
                var mask=iconGroup.GetComponent<Mask>()??iconGroup.gameObject.AddComponent<Mask>();mask.showMaskGraphic=false;
                foreach(var graphic in new[]{display.icon,display.cooldownFill})if(graphic!=null)graphic.gameObject.SetActive(true);
                if(display.cooldownText!=null)display.cooldownText.gameObject.SetActive(true);
                foreach(var disabled in new[]{"No Ability Borders","Passive Borders","Icon Mask (Not Actually Mask)/Icon Placeholder","Icon Mask (Not Actually Mask)/Disabled Indicator","Icon Mask (Not Actually Mask)/Special Overlay Mask","Locked Object","Hover Object","Cost Group"}){var t=target.Find(disabled);if(t!=null)t.gameObject.SetActive(false);}
                var activeBorder=target.Find("Active Borders");if(activeBorder!=null)activeBorder.gameObject.SetActive(true);
                foreach(var key in target.GetComponentsInChildren<TMP_Text>(true))if(key.name.Contains("Key"))key.text=slot==1?"1":slot==2?"2":"D";
            }
            foreach(var root in new[]{flow.gameObject,flow.skills,flow.shop,flow.reward,flow.hud.gameObject,combat.gameObject})Record(root);
            EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);AssetDatabase.SaveAssets();return "Connected original inventory, six merchandise cards, memory/gem equipment and HUD slots";
        }
    }
}
