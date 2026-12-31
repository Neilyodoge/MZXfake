using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.Editor
{
    public static class OriginalHudSetup
    {
        private const string Skills="Playing View/UI_InGameSkillButtons/";
        private const string Hero="Playing View/Hero InfoBar/";
        private static Transform Find(Transform root,string path) => root.Find(path) ?? throw new Exception("Original UI node missing: "+path);
        private static T At<T>(Transform root,string path) where T:Component => Find(root,path).GetComponent<T>();
        private static Sprite Sprite(string guid) => AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid));
        private static void Active(Transform root,string path,bool active)
        {
            var child=root.Find(path);if(child!=null)child.gameObject.SetActive(active);
        }
        private static void EnableAncestors(Transform node,Transform root)
        {
            for(var t=node;t!=null;t=t.parent){t.gameObject.SetActive(true);if(t==root)break;}
        }
        private static void ClearGroups(Transform root)
        {
            foreach(var g in root.GetComponentsInChildren<CanvasGroup>(true)){g.alpha=1f;g.interactable=true;g.blocksRaycasts=true;}
            foreach(var c in root.GetComponentsInChildren<Canvas>(true)){c.enabled=true;c.worldCamera=null;}
        }
        private static OriginalSkillHud Skill(Transform root,LacertaCombat combat,string slot,int type,string iconGuid,string key)
        {
            string path=Skills+slot+"/Skill Button";var t=Find(root,path);EnableAncestors(t,root);
            var bound=t.gameObject.AddComponent<OriginalSkillHud>();bound.combat=combat;bound.skillType=type;
            bound.icon=At<Image>(t,"Icon Mask (Not Actually Mask)/Icon");bound.icon.sprite=Sprite(iconGuid);
            if(bound.icon.sprite==null)throw new Exception("Missing original skill icon "+iconGuid);
            bound.icon.enabled=true;
            EnableAncestors(bound.icon.transform,t);
            var mask=Find(t,"Icon Mask (Not Actually Mask)");
            var maskImage=mask.GetComponent<Image>()??mask.gameObject.AddComponent<Image>();maskImage.sprite=Sprite("ba2f4d6363b528c459cdddaebc546f83");maskImage.material=null;maskImage.color=Color.white;
            var clipping=mask.GetComponent<Mask>()??mask.gameObject.AddComponent<Mask>();clipping.showMaskGraphic=false;
            bound.cooldownFill=At<Image>(t,"Icon Mask (Not Actually Mask)/Cooldown Fill");
            bound.cooldownText=At<OriginalNumberLabel>(t,"Icon Mask (Not Actually Mask)/Cooldown Text");
            bound.chargesText=At<TMP_Text>(t,"Multiple Charges/Charge Text");bound.chargesFill=At<Image>(t,"Multiple Charges/Charge Fill");
            bound.multipleCharges=Find(t,"Multiple Charges").gameObject;
            foreach(var name in new[]{"No Ability Borders","Passive Borders","Hover Object","Locked Object","Ult Indicator","Ability Fill","Cost Group","Icon Mask (Not Actually Mask)/Icon Placeholder","Icon Mask (Not Actually Mask)/Disabled Indicator","Icon Mask (Not Actually Mask)/Special Overlay Mask"})Active(t,name,false);
            Active(t,"Active Borders",true);
            foreach(var text in t.GetComponentsInChildren<TMP_Text>(true))if(text.transform.name=="Key Text"){text.text=key;EnableAncestors(text.transform,t);}
            foreach(var item in t.GetComponentsInChildren<Transform>(true))if(item.name.Contains("Gem Group")||item.name=="Gems")item.gameObject.SetActive(false);
            return bound;
        }
        public static string Install()
        {
            var round=UnityEngine.Object.FindObjectOfType<PrototypeRound>();if(round==null)throw new Exception("Open CombatPrototype before installing UI.");
            var old=UnityEngine.Object.FindObjectOfType<OriginalCombatHud>();if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OriginalUI/OriginalCombatHUD.prefab");
            var copy=(GameObject)PrefabUtility.InstantiatePrefab(prefab);copy.name="OriginalCombatHUD";var root=copy.transform;
            ClearGroups(root);EnableAncestors(Find(root,"Playing View"),root);
            var canvas=copy.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=20;canvas.worldCamera=null;
            var rect=copy.GetComponent<RectTransform>();rect.localPosition=Vector3.zero;rect.localScale=Vector3.one;rect.localRotation=Quaternion.identity;
            var scaler=copy.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var hud=copy.AddComponent<OriginalCombatHud>();hud.round=round;hud.player=round.player;hud.combat=round.player.GetComponent<LacertaCombat>();
            string health=Hero+"Vertical Group/Bar (Health)/Generic Window/";
            hud.healthFill=At<Image>(root,health+"Mask/Fill");hud.healthDelta=At<Image>(root,health+"Mask/DownDelta");hud.healthText=At<OriginalNumberLabel>(root,health+"Text (TMP)");
            hud.levelText=At<TMP_Text>(root,Hero+"Level/Level Frame/Text (TMP)");hud.attackText=At<TMP_Text>(root,Hero+"Primary Stats/Attack Damage Number");hud.abilityText=At<TMP_Text>(root,Hero+"Primary Stats/Ability Power Number");
            At<Image>(root,Hero+"Avatar Frame/Image/Avatar").sprite=Sprite("ce29648907a5aac44932e58c1d715f53");
            EnableAncestors(Find(root,Hero+"Avatar Frame/Image/Avatar"),root);
            var heroRect=(RectTransform)Find(root,"Playing View/Hero InfoBar");heroRect.localRotation=Quaternion.identity;heroRect.localScale=Vector3.one*.75f;heroRect.anchoredPosition=new Vector2(110,150);
            var skillsRect=(RectTransform)Find(root,"Playing View/UI_InGameSkillButtons");skillsRect.pivot=new Vector2(.5f,.5f);skillsRect.localScale=new Vector3(.8f,.8f,1);skillsRect.anchoredPosition=new Vector2(0,90);
            Canvas.ForceUpdateCanvases();
            foreach(var pair in new[]{new[]{"Q","PC - Q"},new[]{"W","PC - W"},new[]{"E","PC - E"},new[]{"R","PC - R"},new[]{"D","PC - D"}})Find(root,Skills+"QWERDs/"+pair[0]).position=Find(root,Skills+"QWERD Container/"+pair[1]).position;
            Active(root,Skills+"Keys Indicator",false);Active(root,Skills+"InGameSkillButtons Background",false);
            Active(root,Skills+"QWERD Container",false);
            Active(root,"Playing View/Hero InfoBar Background",false);Active(root,"Playing View/UI_InGame_SkillButtonsBottomBar",false);
            foreach(var name in new[]{"Shield","Fake Max Health Fill","Special Fill","UpDelta"})Active(root,health+"Mask/"+name,false);
            Active(root,Hero+"Vertical Group/Bar (Power)",false);Active(root,Hero+"Buffs Grid",false);
            Active(root,"Playing View/Movement Skill Indicator",false);
            foreach(var t in Find(root,Skills+"QWERD Container").GetComponentsInChildren<Transform>(true))if(t.name.StartsWith("Gamepad"))t.gameObject.SetActive(false);
            foreach(var slot in new[]{"W","E","D"})
            {
                var t=Find(root,Skills+"QWERDs/"+slot+"/Skill Button");
                foreach(Transform child in t)child.gameObject.SetActive(child.name=="No Ability Borders"||child.name=="Activation Key Object"||child.name=="Background");
                Active(t,"Icon Mask (Not Actually Mask)",true);
                foreach(Transform child in Find(t,"Icon Mask (Not Actually Mask)"))child.gameObject.SetActive(child.name=="Icon Placeholder");
                foreach(var text in t.GetComponentsInChildren<TMP_Text>(true))if(text.transform.name=="Key Text"){text.text=slot;EnableAncestors(text.transform,t);}
            }
            foreach(var text in Find(root,Hero+"Currency Display").GetComponentsInChildren<TMP_Text>(true))text.text="0";
            hud.skills=new[]{Skill(root,hud.combat,"QWERDs/Q",0,"49e5bb382a663b54c99f1fcd3d94c145","Q"),Skill(root,hud.combat,"QWERDs/R",3,"e11707dfd6b371940bc470a075098e37","R"),Skill(root,hud.combat,"Movement/M",5,"7ee211b3d3d9a32488890284e3c73a34","SPACE")};
            hud.resultView=Find(root,"Result View").gameObject;
            foreach(Transform child in hud.resultView.transform)child.gameObject.SetActive(child.name=="Game Over Heading"||child.name=="Continue Toggle"||child.name=="Window");
            foreach(Transform child in Find(root,"Result View/Window"))if(child.name=="Left Layout"||child.name=="Right Layout")child.gameObject.SetActive(false);
            hud.resultTitle=At<TMP_Text>(root,"Result View/Game Over Heading/Text (TMP)");hud.resultSubtitle=At<TMP_Text>(root,"Result View/Game Over Heading/Subtitle");
            hud.restartButton=At<Button>(root,"Result View/Continue Toggle");hud.restartButton.interactable=true;hud.restartButton.onClick.RemoveAllListeners();
            At<TMP_Text>(root,"Result View/Continue Toggle/Text (TMP)").text="重新开始";Active(root,"Result View/Continue Toggle/Selected",false);hud.resultView.SetActive(false);
            var barRoot=Find(root,"Playing View/HealthBars/UI_EntityHealthBarGroup");foreach(Transform child in barRoot)child.gameObject.SetActive(false);
            CreateBar(barRoot,round.player,Camera.main,true);
            foreach(var enemy in round.enemies)CreateBar(barRoot,enemy.GetComponent<CombatEntity>(),Camera.main,false);
            if(UnityEngine.Object.FindObjectOfType<EventSystem>()==null){var events=new GameObject("UIEventSystem");events.AddComponent<EventSystem>();events.AddComponent<StandaloneInputModule>();}
            foreach(var n in copy.GetComponentsInChildren<OriginalNumberLabel>(true))if(n.material==null)n.material=AssetDatabase.LoadAssetAtPath<Material>("Assets/OriginalUI/Dependencies/Material/matNumberLabel.mat");
            EditorSceneManager.MarkSceneDirty(copy.scene);EditorSceneManager.SaveScene(copy.scene);
            return "Original HUD installed: "+hud.skills.Length+" skills; "+copy.GetComponentsInChildren<OriginalWorldHealthBar>(true).Length+" world health bars; bound="+hud.Bound;
        }
        private static void CreateBar(Transform parent,CombatEntity entity,Camera camera,bool mine)
        {
            string path="Assets/OriginalUI/UI_HealthBar_"+(mine?"Heroic_Mine":"Simple_Monster")+".prefab";
            var bar=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));bar.transform.SetParent(parent,false);bar.name=entity.name+"_HealthBar";bar.SetActive(true);ClearGroups(bar.transform);
            var root=bar.transform;var view=bar.AddComponent<OriginalWorldHealthBar>();view.target=entity;view.view=camera;view.offset=Vector3.up*(mine?2.6f:1.8f);
            view.fill=At<Image>(root,"Bar (Health)/Fill");view.delta=At<Image>(root,"Bar (Health)/DownDelta");view.visibility=bar.GetComponent<CanvasGroup>()??bar.AddComponent<CanvasGroup>();view.visibility.blocksRaycasts=false;
            foreach(Transform child in root)child.gameObject.SetActive(child.name=="Bar (Health)"||child.name=="Name & Crowd Control Group");
            foreach(Transform child in Find(root,"Bar (Health)"))child.gameObject.SetActive(new[]{"Shadow","Background","DownDelta","Fill","Overlay","Deco L","Deco R"}.Contains(child.name));
            var names=root.Find("Name & Crowd Control Group");if(names!=null)
            {
                foreach(Transform child in names)child.gameObject.SetActive(child.name=="Name");view.nameText=names.Find("Name")?.GetComponent<TMP_Text>();
                if(view.nameText!=null)view.nameText.text=mine?"拉塞尔塔":"森林猎犬";
            }
            ((RectTransform)root).localScale=Vector3.one;
            foreach(var graphic in root.GetComponentsInChildren<Graphic>(true))graphic.raycastTarget=false;
        }
    }
}
