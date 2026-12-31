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
    public static class OriginalGameplaySetup
    {
        private const string Art="Assets/OriginalArt/",Generated="Assets/MZX/Generated/Gameplay/",UI="Assets/OriginalGameplayUI/";
        [Serializable] private sealed class AnimationSchema {public string path;public float start,end,speed,duration;}
        [Serializable] private sealed class ClipSchema {public string idle,run,hit,death;}
        [Serializable] private sealed class AbilitySchema {public string id,source,effectPath;public float cooldown,windup,duration,distance,radius,damageFactor;public AnimationSchema animation;}
        [Serializable] private sealed class MonsterSchema {public string id,kind,source,modelPath,attackSource,projectilePath,hitPath;public float health,damage,speed,radius,population,range,cooldown,windup,projectileSpeed,projectileRange;public ClipSchema clips;public AnimationSchema attack;public AbilitySchema[] specials;}
        [Serializable] private sealed class MonsterSchemas {public MonsterSchema[] monsters;}
        [Serializable] private sealed class AreaSchema {public string path,rule,spawnOverride;public Vector2[] polygon;public Vector3[] nodes;public int combat;public Vector2 addedDelay;}
        [Serializable] private sealed class BarrierSchema {public string path,openPath,closedPath;}
        [Serializable] private sealed class RoomSchema {public string id;public AreaSchema[] sections;public BarrierSchema[] barriers;public int inserted;}
        [Serializable] private sealed class EncounterSchemas {public RoomSchema[] rooms;public ForestSpawnRule[] rules;}
        private static Transform Relative(Transform root,string path)
        {
            if(string.IsNullOrEmpty(path))return null;
            if(path==root.name)return root;
            if(path.StartsWith(root.name+"/"))path=path.Substring(root.name.Length+1);
            return root.Find(path);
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
            foreach(var a in root.GetComponentsInChildren<Animator>(true)){a.runtimeAnimatorController=null;a.applyRootMotion=false;a.cullingMode=AnimatorCullingMode.AlwaysAnimate;}
            foreach(var p in root.GetComponentsInChildren<ParticleSystem>(true))p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        private static GameObject Effect(string source,string child,string name)
        {
            if(string.IsNullOrEmpty(child))return null;
            var original=AssetDatabase.LoadAssetAtPath<GameObject>(Art+source);var tr=Relative(original.transform,child);if(tr==null)throw new Exception("Original effect missing "+source+"/"+child);
            var copy=UnityEngine.Object.Instantiate(tr.gameObject);copy.name=name;copy.transform.SetParent(null,false);copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;
            CleanModel(copy);copy.SetActive(true);
            foreach(var p in copy.GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.playOnAwake=true;main.loop=false;p.gameObject.SetActive(true);}
            var prefab=PrefabUtility.SaveAsPrefabAsset(copy,Generated+name+".prefab");UnityEngine.Object.DestroyImmediate(copy);return prefab;
        }
        public static string PrepareMonsters()
        {
            Directory.CreateDirectory(Generated);
            var schema=JsonUtility.FromJson<MonsterSchemas>(File.ReadAllText("Research/forest-monsters-schema.json"));
            var catalog=AssetDatabase.LoadAssetAtPath<ForestGameplayCatalog>(Generated+"ForestGameplayCatalog.asset");
            if(catalog==null){catalog=ScriptableObject.CreateInstance<ForestGameplayCatalog>();AssetDatabase.CreateAsset(catalog,Generated+"ForestGameplayCatalog.asset");}
            catalog.monsters=new ForestMonsterDefinition[schema.monsters.Length];
            for(int i=0;i<schema.monsters.Length;i++)
            {
                var s=schema.monsters[i];var original=AssetDatabase.LoadAssetAtPath<GameObject>(Art+s.source);if(original==null)throw new Exception("Missing monster source "+s.source);
                var art=AssetDatabase.LoadAssetAtPath<CombatArtSet>(Generated+s.id+"Art.asset");if(art==null){art=ScriptableObject.CreateInstance<CombatArtSet>();AssetDatabase.CreateAsset(art,Generated+s.id+"Art.asset");}
                var model=UnityEngine.Object.Instantiate(Relative(original.transform,s.modelPath).gameObject);model.name=s.id+"Model";model.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);CleanModel(model);
                var animators=model.GetComponentsInChildren<Animator>(true);var animator=animators.FirstOrDefault(a=>a.name=="Model")??animators.First();foreach(var a in animators)a.enabled=a==animator;
                art.idle=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+s.clips.idle);art.run=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+s.clips.run);art.hit=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+s.clips.hit);art.death=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+s.clips.death);
                art.attack=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+s.attack.path);if(art.attack==null)throw new Exception("Original attack animation not restored: "+s.id);
                art.attackTrim=new Vector2(s.attack.start,s.attack.end);art.attackAnimationDuration=s.attack.duration>0?s.attack.duration:Mathf.Max(.2f,s.windup);
                art.projectile=Effect(s.attackSource,s.projectilePath,s.id+"Attack");art.hitEffect=Effect(s.attackSource,s.hitPath,s.id+"Hit");art.sourceAssetPath=s.source;
                art.model=PrefabUtility.SaveAsPrefabAsset(model,Generated+s.id+"Model.prefab");
                var root=new GameObject(s.id);root.SetActive(false);model.transform.SetParent(root.transform,false);
                var motor=root.AddComponent<CharacterController>();motor.radius=Mathf.Min(s.radius,.85f);motor.height=s.kind=="BossDemon"?4:s.kind=="Treant"?3:1.6f;motor.center=Vector3.up*motor.height*.5f;motor.skinWidth=.04f;motor.stepOffset=.4f;
                var animation=root.AddComponent<CombatAnimation>();animation.art=art;animation.animator=animator;
                var entity=root.AddComponent<CombatEntity>();entity.faction=1;entity.maxHealth=s.health;entity.visuals=animation;
                root.AddComponent<PrototypeEnemy>().enabled=false;root.AddComponent<ForestEnemy>();
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,Generated+s.id+".prefab");UnityEngine.Object.DestroyImmediate(root);
                var definition=new ForestMonsterDefinition{id=s.id,kind=(ForestMonsterKind)Enum.Parse(typeof(ForestMonsterKind),s.kind),art=art,prefab=prefab,health=s.health,damage=s.damage,speed=s.speed,radius=s.radius,population=s.population,range=s.range,cooldown=s.cooldown,windup=s.windup,projectileSpeed=s.kind=="SpiderSpitter"?13.5f:s.projectileSpeed,projectileRange=s.kind=="SpiderSpitter"?20:s.projectileRange};
                definition.abilities=s.specials.Select(a=>new ForestAbility{id=a.id,cooldown=a.cooldown,windup=a.windup,duration=a.duration,distance=a.distance,radius=a.radius,damageFactor=a.damageFactor,animation=AssetDatabase.LoadAssetAtPath<AnimationClip>(Art+a.animation.path),effect=Effect(a.source,a.effectPath,a.id+"Effect")}).ToArray();
                if(definition.kind==ForestMonsterKind.Treant)definition.abilities=definition.abilities.Where(a=>a.id.EndsWith("PowerBomb")).ToArray();
                catalog.monsters[i]=definition;EditorUtility.SetDirty(art);
            }
            catalog.rules=JsonUtility.FromJson<EncounterSchemas>(File.ReadAllText("Research/forest-encounters-schema.json")).rules;
            EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();return "Prepared "+catalog.monsters.Length+" original monster prefabs and "+catalog.rules.Length+" original spawn rules";
        }
        public static string PrepareRoom(int index)
        {
            var schema=JsonUtility.FromJson<EncounterSchemas>(File.ReadAllText("Research/forest-encounters-schema.json")).rooms[index];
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
        private static void Active(Transform root,string path,bool active){var child=root.Find(path);if(child!=null)child.gameObject.SetActive(active);}
        private static void Normalize(Transform root)
        {
            foreach(var g in root.GetComponentsInChildren<CanvasGroup>(true)){g.alpha=1;g.interactable=g.blocksRaycasts=true;}
            foreach(var canvas in root.GetComponentsInChildren<Canvas>(true)){canvas.enabled=true;canvas.overrideSorting=false;}
            foreach(var graphic in root.GetComponentsInChildren<Graphic>(true))graphic.raycastTarget=graphic.GetComponent<Button>()!=null || graphic.GetComponent<Slider>()!=null || graphic.GetComponent<TMP_Dropdown>()!=null;
            foreach(var number in root.GetComponentsInChildren<OriginalNumberLabel>(true))if(number.material==null)number.material=AssetDatabase.LoadAssetAtPath<Material>("Assets/OriginalUI/Dependencies/Material/matNumberLabel.mat");
            foreach(var t in root.GetComponentsInChildren<Transform>(true))if(t.name=="Press Overlay" || t.name=="Hover Overlay" || t.name=="New Outline" || t.name=="Gamepad Generic Actions")t.gameObject.SetActive(false);
        }
        private static GameObject Screen(string name,Transform parent,bool full=true)
        {
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(UI+name+".prefab"));obj.name=name;obj.transform.SetParent(parent,false);Normalize(obj.transform);
            var r=(RectTransform)obj.transform;r.localScale=Vector3.one;r.localRotation=Quaternion.identity;
            if(full){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
            else{r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=Vector2.zero;}
            obj.SetActive(false);return obj;
        }
        private static TMP_Text Label(TMP_Text template,Transform parent,string name,string text,int size=22)
        {
            var obj=UnityEngine.Object.Instantiate(template,parent);obj.name=name;obj.text=text;obj.fontSize=size;obj.raycastTarget=false;obj.alignment=TextAlignmentOptions.Center;obj.enableWordWrapping=true;obj.gameObject.SetActive(true);
            var rect=obj.rectTransform;rect.localScale=Vector3.one;rect.localRotation=Quaternion.identity;rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(600,70);
            return obj;
        }
        private static Button Wire(Transform root,string path,string text,UnityEngine.Events.UnityAction action)
        {
            var tr=root.Find(path);if(tr==null)throw new Exception("Missing original UI button: "+root.name+"/"+path);
            tr.gameObject.SetActive(true);var button=tr.GetComponent<Button>();button.interactable=true;button.onClick.RemoveAllListeners();button.onClick.AddListener(action);
            var label=tr.GetComponentInChildren<TMP_Text>(true);if(label!=null){label.text=text;label.gameObject.SetActive(true);}return button;
        }
        public static string AssembleUI()
        {
            var run=UnityEngine.Object.FindObjectOfType<WorldRun>();if(run==null || run.gameObject.scene.path!=OriginalWorldSetup.ScenePath)throw new Exception("Open WorldPrototype first");
            if(run.flow!=null)throw new Exception("Gameplay UI already assembled; use specific follow-up repairs");
            var hud=UnityEngine.Object.FindObjectOfType<OriginalCombatHud>();var flow=run.gameObject.AddComponent<GameplayFlow>();run.flow=flow;flow.run=run;flow.hud=hud;
            var encounter=run.gameObject.AddComponent<ForestEncounter>();run.encounter=encounter;encounter.run=run;encounter.catalog=AssetDatabase.LoadAssetAtPath<ForestGameplayCatalog>(Generated+"ForestGameplayCatalog.asset");
            foreach(var old in run.round.enemies)if(old!=null)old.gameObject.SetActive(false);
            var root=hud.transform;flow.title=Screen("OriginalTitle",root);flow.pause=Screen("OriginalPause",root);flow.settings=Screen("OriginalSettings",root);flow.guide=Screen("OriginalGuide",root);flow.detail=Screen("OriginalHeroDetail",root,false);flow.shop=Screen("OriginalShop",root,false);flow.reward=Screen("OriginalReward",root,false);
            flow.skills=Screen("OriginalReward",root,false);flow.skills.name="OriginalSkillOverview";
            flow.startButton=Wire(flow.title.transform,"Main Section/Main Buttons/Singleplayer","开始梦境",flow.Begin);
            flow.continueButton=Wire(flow.title.transform,"Main Section/Main Buttons/Continue Dreaming","继续梦境",()=>flow.Show(GameplayWindow.None));flow.continueButton.gameObject.SetActive(false);
            Wire(flow.title.transform,"Main Section/Main Buttons/Settings","设置",()=>flow.Show(GameplayWindow.Settings));Wire(flow.title.transform,"Main Section/Main Buttons/Recollections","角色与技能",()=>flow.Show(GameplayWindow.Skills));
            Wire(flow.title.transform,"Main Section/Main Buttons/Exit Game","退出游戏",()=>Application.Quit());
            foreach(var name in new[]{"Online Coop","Mods","Tutorial (For First Timer)","Extras"}){var b=flow.title.transform.Find("Main Section/Main Buttons/"+name)?.GetComponent<Button>();if(b!=null){b.gameObject.SetActive(true);b.interactable=false;var label=b.GetComponentInChildren<TMP_Text>(true);if(label!=null)label.text=name=="Online Coop"?"联机 · 尚未接入":name=="Mods"?"模组 · 尚未接入":name=="Extras"?"其他内容 · 尚未接入":"教程 · 尚未接入";}}
            foreach(var name in new[]{"Blocker","Big Screen Black Effect","Reverie Window","Reverie Blocker","UI_Lobby_ReverieButton","UI_PlayRewardAnnouncer","Top Right Big Group","Bottom Layout/Link Buttons","Main Section/Online Coop Object","Main Section/Game Mode Object","Main Section/Extras Object","Main Section/Go To Main Section"})Active(flow.title.transform,name,false);
            Active(flow.title.transform,"Main Section",true);Active(flow.title.transform,"Main Section/Main Buttons",true);Active(flow.title.transform,"Shape of Dream Logo",true);
            foreach(var logo in new[]{flow.title.transform.Find("Shape of Dream Logo"),flow.pause.transform.Find("Shape of Dream Logo")})if(logo!=null)foreach(Transform child in logo)child.gameObject.SetActive(child.name=="Main Logo China" || child.name=="GameObject");
            Wire(flow.pause.transform,"Main Section Buttons/Resume","继续梦境",()=>flow.Show(GameplayWindow.None));Wire(flow.pause.transform,"Main Section Buttons/Settings","设置",()=>flow.Show(GameplayWindow.Settings));Wire(flow.pause.transform,"Main Section Buttons/Guide","操作说明",()=>flow.Show(GameplayWindow.Guide));Wire(flow.pause.transform,"Main Section Buttons/Recollections","角色与技能",()=>flow.Show(GameplayWindow.Skills));Wire(flow.pause.transform,"Main Section Buttons/Exit To Menu","返回主菜单",()=>{flow.continueButton.gameObject.SetActive(true);flow.Show(GameplayWindow.Title);});Wire(flow.pause.transform,"Main Section Buttons/Exit To Desktop","退出游戏",()=>Application.Quit());
            foreach(var name in new[]{"Chat","Lobby Info","Go Back To Lobby"})Active(flow.pause.transform,"Main Section Buttons/"+name,false);
            var buttonTemplate=flow.pause.transform.Find("Main Section Buttons/Resume").GetComponent<Button>();
            flow.closeButton=UnityEngine.Object.Instantiate(buttonTemplate,root);flow.closeButton.name="CloseWindow";flow.closeButton.onClick.RemoveAllListeners();var closeLabel=flow.closeButton.GetComponentInChildren<TMP_Text>(true);closeLabel.text="返回  Esc";
            var closeRect=(RectTransform)flow.closeButton.transform;closeRect.anchorMin=closeRect.anchorMax=new Vector2(.5f,0);closeRect.anchoredPosition=new Vector2(0,55);closeRect.sizeDelta=new Vector2(250,60);Normalize(flow.closeButton.transform);
            flow.mapButton=UnityEngine.Object.Instantiate(flow.closeButton,root);flow.mapButton.name="OpenWorldMap";flow.mapButton.GetComponentInChildren<TMP_Text>(true).text="地图  M";
            flow.detailButton=UnityEngine.Object.Instantiate(flow.closeButton,root);flow.detailButton.name="OpenHeroDetail";flow.detailButton.GetComponentInChildren<TMP_Text>(true).text="角色  C";
            flow.skillButton=UnityEngine.Object.Instantiate(flow.closeButton,root);flow.skillButton.name="OpenSkills";flow.skillButton.GetComponentInChildren<TMP_Text>(true).text="技能  K";
            int n=0;foreach(var button in new[]{flow.mapButton,flow.detailButton,flow.skillButton}){var r=(RectTransform)button.transform;r.anchorMin=r.anchorMax=new Vector2(1,1);r.pivot=new Vector2(1,1);r.sizeDelta=new Vector2(190,45);r.anchoredPosition=new Vector2(-20-n++*200,-20);button.gameObject.SetActive(true);}
            var detailRect=(RectTransform)flow.detail.transform;detailRect.anchoredPosition=new Vector2(-350,0);Active(flow.detail.transform,"Always Show Toggle",false);
            flow.summaryText=Label(hud.resultSubtitle,flow.pause.transform,"RunSummary","梦境已暂停",28);flow.summaryText.rectTransform.anchoredPosition=new Vector2(370,0);
            var guideContent=flow.guide.transform.Find("Generic Window");foreach(Transform child in guideContent)if(child.name!="Background" && !child.name.StartsWith("Window Deco"))child.gameObject.SetActive(false);
            var instruction=Label(hud.resultSubtitle,guideContent,"CombatInstructions","WASD 移动 · 鼠标瞄准 · 左键射击\nQ 手炮 · R 三连射 · 空格闪避\n进入战斗区触发多波敌人，清理后选择奖励\nM 地图 · E 奖励 / 商店 / 推进 · C 角色 · K 技能\nEsc 暂停与返回",26);instruction.rectTransform.sizeDelta=new Vector2(1000,350);
            flow.rewardNames=new TMP_Text[3];flow.shopNames=new TMP_Text[3];flow.shopPrices=new TMP_Text[3];flow.rewardButtons=new Button[3];flow.shopButtons=new Button[3];flow.rewardIcons=new Image[3];flow.shopIcons=new Image[3];
            flow.icons=new[]{hud.skills[0].icon.sprite,hud.skills[1].icon.sprite,AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath("ce29648907a5aac44932e58c1d715f53"))};
            foreach(var pair in new[]{new[]{flow.reward,flow.shop},new[]{flow.skills}})foreach(var window in pair){var content=window.transform.Find("Content");foreach(Transform child in content)child.gameObject.SetActive(false);var grid=content.GetComponent<GridLayoutGroup>();grid.cellSize=new Vector2(210,275);grid.spacing=new Vector2(16,16);grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=3;grid.childAlignment=TextAnchor.MiddleCenter;((RectTransform)content).sizeDelta=new Vector2(700,310);}
            for(int i=0;i<3;i++)
            {
                foreach(bool shop in new[]{false,true})
                {
                    var window=shop?flow.shop:flow.reward;string item=shop?"UI_InGame_FloatingWindow_Shop_Item":"UI_InGame_FloatingWindow_ChoiceShrine_Item";
                    var obj=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(UI+"Dependencies/GameObject/"+item+".prefab"));obj.name="Choice_"+i;obj.transform.SetParent(window.transform.Find("Content"),false);obj.SetActive(true);Normalize(obj.transform);
                    var icon=obj.transform.Find("Icon Group/Skill Icon").GetComponent<Image>();icon.sprite=flow.icons[i];icon.gameObject.SetActive(true);
                    foreach(var name in new[]{"Gem Icon","Treasure Icon","Upgradeable","Gem Quality Text","Count Text"})Active(obj.transform,"Icon Group/"+name,false);
                    Active(obj.transform,"Overlay",false);Active(obj.transform,"Already Has Object",false);
                    var choiceLabel=Label(hud.resultSubtitle,obj.transform,"ChoiceName","",20);choiceLabel.rectTransform.sizeDelta=new Vector2(190,80);var layout=choiceLabel.gameObject.AddComponent<LayoutElement>();layout.preferredHeight=80;
                    var button=obj.GetComponent<Button>();button.onClick.RemoveAllListeners();button.interactable=true;
                    if(shop){flow.shopNames[i]=choiceLabel;flow.shopButtons[i]=button;flow.shopIcons[i]=icon;var price=obj.transform.Find("Price Group/Cost Display/Gold Cost/Text (TMP)").GetComponent<TMP_Text>();price.gameObject.SetActive(true);flow.shopPrices[i]=price;foreach(Transform cost in obj.transform.Find("Price Group/Cost Display"))cost.gameObject.SetActive(cost.name=="Gold Cost" || cost.name=="Background");}
                    else{flow.rewardNames[i]=choiceLabel;flow.rewardButtons[i]=button;flow.rewardIcons[i]=icon;}
                }
            }
            Active(flow.shop.transform,"Refresh Button",false);flow.skillDescriptions=new TMP_Text[3];
            for(int i=0;i<3;i++){var text=Label(hud.resultSubtitle,flow.skills.transform.Find("Content"),"SkillDescription_"+i,"",21);text.rectTransform.sizeDelta=new Vector2(210,275);flow.skillDescriptions[i]=text;}
            var rewardTitle=flow.reward.transform.Find("Title/Text (TMP)").GetComponent<TMP_Text>();rewardTitle.text="选择一个奖励";flow.skills.transform.Find("Title/Text (TMP)").GetComponent<TMP_Text>().text="拉塞尔塔 · 技能与记忆";
            var currency=root.GetComponentsInChildren<TMP_Text>(true).FirstOrDefault(t=>t.transform.parent!=null && t.transform.parent.name.Contains("Gold"));
            flow.currencyText=currency??Label(hud.resultSubtitle,root,"GoldAmount","0",24);if(currency==null)flow.currencyText.rectTransform.anchoredPosition=new Vector2(720,-460);
            flow.healthBarParent=root.Find("Playing View/HealthBars/UI_EntityHealthBarGroup");var template=flow.healthBarParent.GetComponentsInChildren<OriginalWorldHealthBar>(true).First(b=>b.target!=run.round.player);
            var temp=UnityEngine.Object.Instantiate(template.gameObject);temp.name="ForestEnemyHealthBar";temp.GetComponent<OriginalWorldHealthBar>().target=null;flow.healthBarPrefab=PrefabUtility.SaveAsPrefabAsset(temp,Generated+"ForestEnemyHealthBar.prefab");UnityEngine.Object.DestroyImmediate(temp);
            Settings(flow);flow.closeButton.transform.SetAsLastSibling();flow.title.transform.SetAsLastSibling();
            EditorSceneManager.MarkSceneDirty(run.gameObject.scene);EditorSceneManager.SaveScene(run.gameObject.scene);AssetDatabase.SaveAssets();return "Restored original title, pause, settings, guide, hero details, skills, shop and reward screens";
        }
        private static void Settings(GameplayFlow flow)
        {
            var controller=flow.settings.AddComponent<OriginalSettingsController>();controller.flow=flow;var root=flow.settings.transform;var content=root.Find("Center Group/Window/Scroll View/Viewport/Content");
            controller.sections=new[]{content.Find("Gameplay Section").gameObject,content.Find("Graphics Section").gameObject,content.Find("Audio Section").gameObject,content.Find("Controls Section").gameObject};
            controller.categories=new[]{"Gameplay","Graphics","Audio","Controls"}.Select(n=>root.Find("Center Group/Toggle Group/"+n).GetComponent<Button>()).ToArray();
            foreach(var name in new[]{"Gamepad","Mods","Prev Category","Next Category"})Active(root,"Center Group/Toggle Group/"+name,false);
            foreach(var section in controller.sections)foreach(Transform child in section.transform)child.gameObject.SetActive(false);
            controller.masterVolume=content.Find("Audio Section/Master Volume/Slider").GetComponent<Slider>();controller.uiScale=content.Find("Gameplay Section/UI Scale/Slider").GetComponent<Slider>();
            controller.frameLimit=content.Find("Graphics Section/Game Frame Limit").GetComponentInChildren<TMP_Dropdown>(true);
            foreach(var tr in new[]{controller.masterVolume.transform.parent,controller.uiScale.transform.parent,controller.frameLimit.transform.parent})tr.gameObject.SetActive(true);
            controller.apply=Wire(root,"Center Group/Apply","应用设置",()=>{});controller.undo=Wire(root,"Center Group/Undo Changes","撤销更改",()=>{});controller.reset=Wire(root,"Center Group/Window/Reset To Defaults","恢复默认",()=>{});controller.back=Wire(root,"Center Group/Go Back","返回",()=>{});
            foreach(var pair in new[]{Tuple.Create(controller.categories[0],"游戏"),Tuple.Create(controller.categories[1],"画面"),Tuple.Create(controller.categories[2],"声音"),Tuple.Create(controller.categories[3],"操作")}){var text=pair.Item1.GetComponentInChildren<TMP_Text>(true);if(text!=null)text.text=pair.Item2;pair.Item1.gameObject.SetActive(true);}
            var hint=Label(flow.hud.resultSubtitle,controller.sections[3].transform,"KeyBindings","WASD 移动 · 鼠标瞄准\n左键射击 · Q 手炮 · R 三连射\n空格闪避 · M 地图 · E 交互\nC 角色 · K 技能 · Esc 暂停",24);hint.rectTransform.sizeDelta=new Vector2(850,300);hint.gameObject.AddComponent<LayoutElement>().preferredHeight=300;
        }
        public static string RepairTextMaterials()
        {
            var hud=UnityEngine.Object.FindObjectOfType<OriginalCombatHud>();var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();int count=0;
            foreach(var root in new[]{flow.title,flow.pause,flow.settings,flow.guide,flow.detail,flow.shop,flow.reward,flow.skills,flow.closeButton.gameObject,flow.mapButton.gameObject,flow.detailButton.gameObject,flow.skillButton.gameObject})
                foreach(var text in root.GetComponentsInChildren<TMP_Text>(true))
                {if(text.font!=null){text.fontSharedMaterial=text.font.material;EditorUtility.SetDirty(text);count++;}}
            EditorSceneManager.MarkSceneDirty(hud.gameObject.scene);EditorSceneManager.SaveScene(hud.gameObject.scene);return "Rebound "+count+" original text materials to the adapted original font atlas";
        }
        public static string RepairMenuAndSkins()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();
            foreach(var root in new[]{flow.title,flow.pause,flow.closeButton.gameObject,flow.mapButton.gameObject,flow.detailButton.gameObject,flow.skillButton.gameObject})
            {
                foreach(var button in root.GetComponentsInChildren<Button>(true))
                {
                    Active(button.transform,"GameObject",false);
                    foreach(var t in button.GetComponentsInChildren<Transform>(true))if(t.name.Contains("Selected") || t.name.Contains("Highlighted"))t.gameObject.SetActive(false);
                    foreach(var text in button.GetComponentsInChildren<TMP_Text>(true)){text.fontSharedMaterial=text.font.material;text.fontSize=root==flow.title?32:root==flow.pause?30:21;}
                }
            }
            flow.startButton.transform.SetAsFirstSibling();
            foreach(var monster in UnityEditor.AssetDatabase.LoadAssetAtPath<ForestGameplayCatalog>(Generated+"ForestGameplayCatalog.asset").monsters)
            {
                foreach(var path in new[]{Generated+monster.id+".prefab",Generated+monster.id+"Model.prefab"})
                {
                    var root=PrefabUtility.LoadPrefabContents(path);
                    try{foreach(var t in root.GetComponentsInChildren<Transform>(true))if(t.name.StartsWith("Deco -") || t.name=="Death Effect" || t.name=="Gibs")t.gameObject.SetActive(false);PrefabUtility.SaveAsPrefabAsset(root,path);}
                    finally{PrefabUtility.UnloadPrefabContents(root);}
                }
            }
            EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);return "Restored default monster skins; hid inactive mirage and death displays; simplified menu button states";
        }
        public static string RepairDetailLayout()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();var root=flow.detail.transform;
            var grid=root.GetComponent<GridLayoutGroup>();grid.cellSize=new Vector2(250,65);grid.spacing=new Vector2(10,10);grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=2;grid.childAlignment=TextAnchor.MiddleCenter;grid.padding=new RectOffset(16,16,16,16);
            var rect=(RectTransform)root;rect.anchoredPosition=Vector2.zero;rect.sizeDelta=new Vector2(550,400);
            foreach(var path in new[]{"Background","Shadow","Window Deco - Big Generic","Window Deco - Top Half"})
            {var t=root.Find(path);if(t!=null){t.gameObject.SetActive(true);var r=(RectTransform)t;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}}
            var names=new[]{"Health","AD","AP","Attack Speed","Movement Speed","Armor","Critical Strike Chance","Skill Haste","Fire Amp"};
            var labels=new[]{"生命","攻击力","技能强度","攻速","移速","护甲","暴击率","技能急速","火焰增幅"};
            for(int i=0;i<names.Length;i++)
            {
                var row=root.Find(names[i]);row.gameObject.SetActive(true);var group=row.Find("GameObject");group.gameObject.SetActive(true);var layout=group.GetComponent<HorizontalLayoutGroup>();if(layout!=null)layout.enabled=false;
                var groupRect=(RectTransform)group;groupRect.anchorMin=Vector2.zero;groupRect.anchorMax=Vector2.one;groupRect.offsetMin=groupRect.offsetMax=Vector2.zero;
                var value=group.Find("Value").GetComponent<TMP_Text>();value.gameObject.SetActive(true);value.fontSize=21;value.alignment=TextAlignmentOptions.MidlineRight;value.rectTransform.anchorMin=value.rectTransform.anchorMax=new Vector2(1,.5f);value.rectTransform.pivot=new Vector2(1,.5f);value.rectTransform.anchoredPosition=new Vector2(-12,0);value.rectTransform.sizeDelta=new Vector2(145,45);
                var icon=row.Find("Icon Text");if(icon!=null)icon.gameObject.SetActive(false);
                var label=row.Find("StatName")?.GetComponent<TMP_Text>();if(label==null)label=Label(flow.hud.resultSubtitle,row,"StatName",labels[i],20);
                label.rectTransform.anchorMin=label.rectTransform.anchorMax=new Vector2(0,.5f);label.rectTransform.pivot=new Vector2(0,.5f);label.rectTransform.anchoredPosition=new Vector2(10,0);label.rectTransform.sizeDelta=new Vector2(100,45);label.alignment=TextAlignmentOptions.MidlineLeft;
            }
            foreach(var button in new[]{flow.mapButton,flow.detailButton,flow.skillButton})
            {
                var layout=button.GetComponent<HorizontalLayoutGroup>();if(layout!=null)layout.enabled=false;
                foreach(var text in button.GetComponentsInChildren<TMP_Text>(true)){if(text.gameObject.activeSelf){text.rectTransform.anchorMin=Vector2.zero;text.rectTransform.anchorMax=Vector2.one;text.rectTransform.offsetMin=text.rectTransform.offsetMax=Vector2.zero;text.alignment=TextAlignmentOptions.Center;text.fontSize=22;}}
            }
            EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);return "Adapted original detail grid and top-right HUD button bounds";
        }
        private static void FixedRect(Transform target,Vector2 size,Vector2 position)
        {
            foreach(var layout in target.GetComponents<LayoutGroup>())layout.enabled=false;
            var fitter=target.GetComponent<ContentSizeFitter>();if(fitter!=null)fitter.enabled=false;
            var r=(RectTransform)target;r.localScale=Vector3.one;r.localRotation=Quaternion.identity;
            r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);r.sizeDelta=size;r.anchoredPosition=position;
        }
        public static string RepairVisibleGameplayUI()
        {
            var flow=UnityEngine.Object.FindObjectOfType<GameplayFlow>();
            FixedRect(flow.detail.transform,new Vector2(620,420),new Vector2(0,35));
            var rows=new[]{"Health","AD","AP","Attack Speed","Movement Speed","Armor","Critical Strike Chance","Skill Haste","Fire Amp"};
            for(int i=0;i<rows.Length;i++)FixedRect(flow.detail.transform.Find(rows[i]),new Vector2(285,60),new Vector2(i%2==0?-150:150,150-(i/2)*70));
            FixedRect(flow.skills.transform,new Vector2(960,450),new Vector2(0,35));
            FixedRect(flow.skills.transform.Find("Title"),new Vector2(940,60),new Vector2(0,230));
            foreach(var text in flow.skills.transform.Find("Title").GetComponentsInChildren<TMP_Text>(true))
            {FixedRect(text.transform,new Vector2(880,60),Vector2.zero);text.fontSize=30;text.alignment=TextAlignmentOptions.Center;text.enableWordWrapping=false;}
            FixedRect(flow.skills.transform.Find("Content"),new Vector2(930,360),Vector2.zero);
            for(int i=0;i<3;i++)
            {
                var text=flow.skillDescriptions[i];FixedRect(text.transform,new Vector2(265,240),new Vector2((i-1)*300,-55));
                text.fontSize=23;text.alignment=TextAlignmentOptions.TopLeft;text.color=Color.white;
                var parent=flow.skills.transform.Find("Content");var icon=parent.Find("SkillIcon_"+i)?.GetComponent<Image>();
                if(icon==null){icon=UnityEngine.Object.Instantiate(flow.rewardIcons[i],parent);icon.name="SkillIcon_"+i;}
                icon.sprite=i==2?flow.hud.skills.First(s=>s.skillType==5).icon.sprite:flow.icons[i];icon.gameObject.SetActive(true);icon.raycastTarget=false;
                FixedRect(icon.transform,new Vector2(95,95),new Vector2((i-1)*300,120));
            }
            foreach(var root in new[]{flow.title,flow.pause})foreach(var button in root.GetComponentsInChildren<Button>(true))
            {Active(button.transform,"Tooltip",false);Active(button.transform,"Hover",false);var main=button.transform.Find("Text")?.GetComponent<TMP_Text>();if(main!=null)main.color=Color.white;}
            var titleNames=new[]{"Tutorial (For First Timer)","Online Coop","Extras","Mods"};foreach(var name in titleNames)Active(flow.title.transform,"Main Section/Main Buttons/"+name,false);
            Active(flow.title.transform,"UI_SupporterPackButton",false);Active(flow.title.transform,"UI_SupporterPack",false);
            var settings=flow.settings.GetComponent<OriginalSettingsController>();
            var content=settings.sections[0].transform.parent;
            FixedRect(content,new Vector2(1800,260),Vector2.zero);
            foreach(Transform child in content)if(!settings.sections.Any(section=>section.transform==child))child.gameObject.SetActive(false);
            foreach(var section in settings.sections)FixedRect(section.transform,new Vector2(1700,220),Vector2.zero);
            var labels=new[]{"游戏","画面","声音","操作"};for(int i=0;i<4;i++)foreach(var text in settings.categories[i].GetComponentsInChildren<TMP_Text>(true))text.text=labels[i];
            var masterName=settings.masterVolume.transform.parent.Find("Name Text")?.GetComponent<TMP_Text>();if(masterName!=null){masterName.text="总音量";masterName.gameObject.SetActive(true);masterName.transform.localScale=Vector3.one;}
            var scaleName=settings.uiScale.transform.parent.Find("Name Text")?.GetComponent<TMP_Text>();if(scaleName!=null){scaleName.text="界面缩放";scaleName.gameObject.SetActive(true);scaleName.transform.localScale=Vector3.one;}
            foreach(var slider in new[]{settings.masterVolume,settings.uiScale})
            {
                var row=slider.transform.parent;FixedRect(row,new Vector2(1700,100),Vector2.zero);
                var layout=row.GetComponent<LayoutElement>();if(layout==null)layout=row.gameObject.AddComponent<LayoutElement>();layout.minHeight=layout.preferredHeight=100;
                FixedRect(slider.transform,new Vector2(800,70),new Vector2(400,0));
                var name=row.Find("Name Text");if(name!=null)FixedRect(name,new Vector2(500,70),new Vector2(-560,0));
            }
            FixedRect(settings.frameLimit.transform.parent,new Vector2(1700,100),Vector2.zero);
            FixedRect(settings.frameLimit.transform,new Vector2(650,70),new Vector2(400,0));
            var fpsName=settings.frameLimit.transform.parent.Find("Name Text")?.GetComponent<TMP_Text>();if(fpsName!=null){fpsName.text="帧率限制";fpsName.gameObject.SetActive(true);FixedRect(fpsName.transform,new Vector2(500,70),new Vector2(-560,0));}
            Active(flow.settings.transform,"Center Group/Window/Tooltip",false);
            foreach(var t in flow.settings.GetComponentsInChildren<Transform>(true))if(t.name.Contains("Tooltip"))t.gameObject.SetActive(false);
            foreach(var pair in new[]{Tuple.Create(settings.apply,"应用设置"),Tuple.Create(settings.undo,"撤销更改"),Tuple.Create(settings.reset,"恢复默认"),Tuple.Create(settings.back,"返回")})
                foreach(var text in pair.Item1.GetComponentsInChildren<TMP_Text>(true)){if(text.name=="Key Text")text.gameObject.SetActive(false);else text.text=pair.Item2;}
            var summary=flow.summaryText;FixedRect(summary.transform,new Vector2(600,55),new Vector2(0,-400));summary.color=Color.white;
            foreach(var root in new[]{flow.title,flow.pause,flow.settings,flow.guide,flow.detail,flow.skills,flow.shop,flow.reward})
                foreach(var t in root.GetComponentsInChildren<Transform>(true))
                {
                    EditorUtility.SetDirty(t.gameObject);PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);
                    foreach(var c in t.GetComponents<Component>())if(c!=null){EditorUtility.SetDirty(c);PrefabUtility.RecordPrefabInstancePropertyModifications(c);}
                }
            EditorSceneManager.MarkSceneDirty(flow.gameObject.scene);EditorSceneManager.SaveScene(flow.gameObject.scene);return "Restored visible detail scale and rows, separate skill columns and original icons, cleaned inactive tooltips and settings labels";
        }
        public static string BakeNavigation(int index)
        {
            var schema=JsonUtility.FromJson<EncounterSchemas>(File.ReadAllText("Research/forest-encounters-schema.json")).rooms[index];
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
