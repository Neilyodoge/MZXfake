using System;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MZXFake.World;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.Gameplay
{
    public enum GameplayWindow { None,Title,Pause,Settings,Guide,Detail,Shop,Reward,Skills,Victory }
    public sealed partial class GameplayFlow : MonoBehaviour
    {
        public WorldRun run;
        public RunDifficulty difficulty;
        public OriginalCombatHud hud;
        public GameObject title,pause,settings,guide,detail,shop,reward,skills;
        public GameObject healthBarPrefab;
        public Transform healthBarParent;
        public Button startButton,continueButton,closeButton,mapButton,detailButton,skillButton;
        public Button[] rewardButtons,shopButtons;
        public TMP_Text[] rewardNames,shopNames,shopPrices,skillDescriptions;
        public Image[] rewardIcons,shopIcons;
        public Sprite[] icons;
        public TMP_Text currencyText,summaryText;
        public OriginalNumberLabel goldAmount;
        public MemoryProgression progression;
        public WorldRewardManager worldRewards;
        public WorldEconomy economy;
        public BossRewardService bossRewards;
        public GameplayWindow Window {get;private set;}
        private OriginalNumberLabel dreamDustAmount;
        public int Gold {get;private set;}
        public int Level {get;private set;}=1;
        public int RewardsClaimed {get;private set;}
        public bool RewardPending {get;private set;}
        public bool RunCompleted {get;private set;}
        public bool HasStarted {get;private set;}
        public int[] ranks={1,1,1};
        private readonly HashSet<int> rewardedRooms=new HashSet<int>();
        private readonly List<GameObject> bars=new List<GameObject>();
        private int experience;
        public bool BlocksInput=>Window!=GameplayWindow.None || run.MapVisible || run.UITravelPending;
        private void Awake()
        {
            goldAmount=hud.GetComponentsInChildren<OriginalNumberLabel>(true).FirstOrDefault(t=>t.name=="Gold Text");
            currencyText=null;
            if(goldAmount!=null)
                for(var current=goldAmount.transform;current!=null && current!=hud.transform;current=current.parent)current.gameObject.SetActive(true);
            for(int i=0;i<rewardButtons.Length;i++){int index=i;rewardButtons[i].onClick.AddListener(()=>ClaimReward(index));}
            for(int i=0;i<shopButtons.Length;i++){int index=i;shopButtons[i].onClick.AddListener(()=>Buy(index));}
            startButton.onClick.AddListener(Begin);continueButton.onClick.AddListener(()=>{HasStarted=true;Show(GameplayWindow.None);});
            closeButton.onClick.AddListener(Back);mapButton.onClick.AddListener(()=>run.ShowMap(!run.MapVisible));
            detailButton.onClick.AddListener(()=>Show(GameplayWindow.Detail));skillButton.onClick.AddListener(()=>Show(GameplayWindow.Skills));
            Bind(title,"Main Section/Main Buttons/Settings",()=>Show(GameplayWindow.Settings));
            Bind(title,"Main Section/Main Buttons/Recollections",()=>Show(GameplayWindow.Skills));
            Bind(title,"Main Section/Main Buttons/Exit Game",()=>Application.Quit());
            Bind(pause,"Main Section Buttons/Resume",()=>Show(GameplayWindow.None));
            Bind(pause,"Main Section Buttons/Settings",()=>Show(GameplayWindow.Settings));
            Bind(pause,"Main Section Buttons/Guide",()=>Show(GameplayWindow.Guide));
            Bind(pause,"Main Section Buttons/Recollections",()=>Show(GameplayWindow.Skills));
            Bind(pause,"Main Section Buttons/Exit To Menu",()=>{continueButton.gameObject.SetActive(true);Show(GameplayWindow.Title);});
            Bind(pause,"Main Section Buttons/Exit To Desktop",()=>Application.Quit());
        }
        private void Bind(GameObject root,string path,UnityEngine.Events.UnityAction action)
        {var button=root.transform.Find(path)?.GetComponent<Button>();if(button!=null){button.onClick.RemoveAllListeners();button.onClick.AddListener(action);}}
        private void Start(){dreamDustAmount=hud.GetComponentsInChildren<OriginalNumberLabel>(true).FirstOrDefault(t=>t.name=="DreamDust Text");Show(GameplayWindow.Title);Refresh();}
        public void Begin(){HasStarted=true;run.RestartRun();Show(GameplayWindow.None);run.ShowMap(true);}
        public void RestartProgress()
        {
            HasStarted=true;Gold=0;Level=1;experience=RewardsClaimed=0;ranks=new[]{1,1,1};RewardPending=RunCompleted=false;
            rewardedRooms.Clear();if(progression!=null)progression.ResetProgress();worldRewards?.ResetRewards();economy?.ResetRun();
            bossRewards?.ResetRun();ResetGrowth();
            run.round.player.GetComponent<LacertaCombat>().cannonLevel=1;run.round.player.GetComponent<LacertaCombat>().burstLevel=1;run.round.player.GetComponent<LacertaCombat>().IdentityLevel=1;
        }
        public void Show(GameplayWindow window)
        {
            if(window!=GameplayWindow.Skills){economy?.CancelUpgrade();bossRewards?.CancelSelection();}
            run.map.gameObject.SetActive(false);Window=window;
            title.SetActive(window==GameplayWindow.Title);pause.SetActive(window==GameplayWindow.Pause || window==GameplayWindow.Victory);
            settings.SetActive(window==GameplayWindow.Settings);guide.SetActive(window==GameplayWindow.Guide);
            detail.SetActive(window==GameplayWindow.Detail);shop.SetActive(window==GameplayWindow.Shop);
            reward.SetActive(window==GameplayWindow.Reward);skills.SetActive(window==GameplayWindow.Skills);
            closeButton.gameObject.SetActive(window!=GameplayWindow.None && window!=GameplayWindow.Title && window!=GameplayWindow.Pause && window!=GameplayWindow.Victory);
            if(window==GameplayWindow.Title)HasStarted=false;
            if(healthBarParent!=null)healthBarParent.gameObject.SetActive(HasStarted && window==GameplayWindow.None);
            hud.transform.Find("Playing View").gameObject.SetActive(HasStarted && window!=GameplayWindow.Title);
            run.statusText.gameObject.SetActive(HasStarted && window!=GameplayWindow.Title);
            foreach(var button in new[]{mapButton,detailButton,skillButton})button.gameObject.SetActive(HasStarted && window==GameplayWindow.None);
            difficulty?.GetComponent<OriginalDifficultyView>()?.Refresh();
            if(summaryText!=null)summaryText.text=window==GameplayWindow.Victory?run.ZoneName+"梦境已完成 · "+(difficulty?.Active?.name??"沉睡")+"\n首领奖励已领取，当前区域流程结束": "梦境已暂停";
            ApplyPause();Refresh();
        }
        public void SetMap(bool visible)
        {
            if(visible){Show(GameplayWindow.None);run.map.gameObject.SetActive(true);run.map.RefreshNodes();}
            else run.map.gameObject.SetActive(false);
            if(healthBarParent!=null)healthBarParent.gameObject.SetActive(HasStarted && !visible && Window==GameplayWindow.None);
            ApplyPause();
        }
        public void SyncControls()=>ApplyPause();
        private void ApplyPause()
        {
            Time.timeScale=BlocksInput?0:1;
            run.round.player.GetComponent<CombatInput>().enabled=!BlocksInput && run.round.player.IsAlive;
            if(BlocksInput)run.round.player.GetComponent<LacertaCombat>().Submit(default);
        }
        public void Back()
        {
            if(Window==GameplayWindow.Title)return;
            if(Window==GameplayWindow.Reward){Show(GameplayWindow.None);return;}
            if(Window==GameplayWindow.Settings || Window==GameplayWindow.Guide){Show(HasStarted?GameplayWindow.Pause:GameplayWindow.Title);return;}
            if(run.MapVisible){SetMap(false);return;}
            Show(HasStarted?GameplayWindow.None:GameplayWindow.Title);
        }
        public void RoomEntered()
        {
            RewardPending=false;worldRewards?.EnterRoom();economy?.EnterRoom();
            foreach(var bar in bars)if(bar!=null)Destroy(bar);bars.Clear();
            if(run.Session.Layout.nodes[run.Session.CurrentNode].type==WorldNodeType.Merchant)Show(GameplayWindow.Shop);
            else Show(GameplayWindow.None);
            Refresh();
        }
        public void RoomCleared()
        {
            int node=run.Session.CurrentNode;
            if(rewardedRooms.Contains(node))return;
            rewardedRooms.Add(node);
            bool boss=run.Session.Layout.nodes[node].type==WorldNodeType.ExitBoss;
            if(boss){bossRewards.BeginSoul();worldRewards?.Unlock();Show(GameplayWindow.None);return;}
            worldRewards?.Unlock();
            Show(GameplayWindow.None);
        }
        public void BossRewardsUnlocked(){RunCompleted=true;Refresh();}
        public void BeginZone(){rewardedRooms.Clear();RewardPending=RunCompleted=false;worldRewards?.ResetRewards();economy?.BeginZone();progression?.BeginZone();bossRewards?.BeginZone();}
        public bool ContinueDream(){if(!RunCompleted || bossRewards==null || !bossRewards.ReadyToFinish)return false;return run.HasNextZone?run.AdvanceZone():FinishForest();}
        public bool FinishForest(){if(!RunCompleted || bossRewards==null || !bossRewards.ReadyToFinish)return false;economy.FlushPickups();Show(GameplayWindow.Victory);return true;}
        public bool ClaimReward(int index)
        {
            if(!RewardPending || progression==null || !progression.Claim(index))return false;
            RewardPending=false;RewardsClaimed++;
            Show(RunCompleted?GameplayWindow.Victory:GameplayWindow.None);return true;
        }
        public void SyncRewardState(bool pending){RewardPending=pending;}
        public void RecordWorldReward(){RewardsClaimed++;}
        public int Price(int index)=>progression==null || index<0 || index>=progression.Stock().Length?0:progression.Stock()[index].price;
        public bool Buy(int index)=>progression!=null && progression.Buy(index);
        public bool SpendGold(int value){if(value<0 || Gold<value)return false;Gold-=value;return true;}
        public void AddGold(int value){Gold+=Mathf.Max(0,value);Refresh();}
        public void AttachHealthBar(CombatEntity entity,ForestMonsterKind kind)
        {
            var obj=Instantiate(healthBarPrefab,healthBarParent,false);obj.name=entity.name+"_HealthBar";obj.SetActive(true);bars.Add(obj);
            var bar=obj.GetComponent<OriginalWorldHealthBar>();bar.target=entity;bar.view=Camera.main;bar.offset=Vector3.up*(kind==ForestMonsterKind.BossDemon || kind==ForestMonsterKind.BossSkoll?5:2);
            if(bar.nameText!=null)bar.nameText.text=kind==ForestMonsterKind.Scarab?"甲虫":kind==ForestMonsterKind.SpiderSpitter?"吐丝蜘蛛":kind==ForestMonsterKind.SpiderWarrior?"战士蜘蛛":kind==ForestMonsterKind.Hound?"森林猎犬":kind==ForestMonsterKind.Treant?"树人":kind==ForestMonsterKind.BossDemon?"森林首领":new[]{"雪山狼","拾荒者","活跃碎片","冰之精灵","被遗忘的战士","斯科尔"}[(int)kind-6];
        }
        public void Refresh()
        {
            if(goldAmount!=null)goldAmount.Text=Gold.ToString();if(dreamDustAmount!=null)dreamDustAmount.Text=(progression?.DreamDust??0).ToString();
            if(progression!=null)
            {
                var item=progression.Pending;
                for(int i=0;i<rewardButtons.Length;i++)
                {
                    rewardNames[i].text=item==null?"奖励已领取":progression.Caption(item)+"\n"+(i==0?"收入背包":(item.isGem?"镶嵌到 ":"装备到 ")+MemoryProgression.SlotName(i));
                    rewardIcons[i].sprite=progression.Icon(item);rewardIcons[i].gameObject.SetActive(item!=null);
                    rewardButtons[i].interactable=item!=null && (i==0 || progression.CanEquip(item,i));
                }
                var stock=progression.Stock();
                for(int i=0;i<shopButtons.Length;i++)
                {
                    bool available=i<stock.Length;shopButtons[i].gameObject.SetActive(available);
                    if(!available)continue;var s=stock[i];shopNames[i].text=progression.Caption(s.item)+"\n剩余 "+s.count;shopIcons[i].sprite=progression.Icon(s.item);
                    shopPrices[i].text=s.count==0?"售罄":s.price+" 金币";shopButtons[i].interactable=s.count>0 && Gold>=s.price;
                }
                if(progression.view!=null)progression.view.Refresh();
            }
            if(skillDescriptions!=null && skillDescriptions.Length>=3)
            {
                skillDescriptions[0].text="Q  手炮  等级 "+ranks[0]+"\n扇形轰击，近处伤害更高\n冷却 "+run.round.player.GetComponent<LacertaCombat>().handCannonCooldown+" 秒";
                skillDescriptions[1].text="R  三连射  等级 "+ranks[1]+"\n三发穿透射击，最多储存 3 次充能";
                skillDescriptions[2].text="空格  灵巧闪避\n闪避期间短暂无敌，储存 2 次充能\nD 火蜥蜴火药：每第四次普攻触发爆炸";
            }
            if(detail!=null && run.round!=null)
            {
                var c=run.round.player.GetComponent<LacertaCombat>();
                SetStat("Health",Mathf.CeilToInt(run.round.player.Health)+" / "+run.round.player.maxHealth);
                SetStat("AD",c.EffectiveAD.ToString("0"));SetStat("AP",c.abilityPower.ToString("0"));
                SetStat("Movement Speed",(c.movementSpeed*run.round.player.MovementMultiplier).ToString("0.0"));SetStat("Attack Speed",(1/c.EffectiveAttackInterval).ToString("0.00"));
                SetStat("Critical Strike Chance",(c.EffectiveCriticalChance*100).ToString("0.#")+"%");SetStat("Armor",run.round.player.armor.ToString("0.#"));SetStat("Fire Amp",(run.round.player.ElementAmp(CombatElement.Fire)*100).ToString("0.#")+"%");SetStat("Skill Haste",(progression?.gemRuntime?.Haste??0).ToString("0.#"));
            }
        }
        private void SetStat(string field,string value){var t=detail.transform.Find(field+"/GameObject/Value")?.GetComponent<TMP_Text>();if(t!=null)t.text=value;}
        private void Update()
        {
            if(run.Session==null)return;
            if(Input.GetKeyDown(KeyCode.Escape))
            {if(run.MapVisible || Window!=GameplayWindow.None)Back();else Show(GameplayWindow.Pause);}
            if(HasStarted && run.round.player.IsAlive && !run.MapVisible && Window==GameplayWindow.None)
            {
                if(Input.GetKeyDown(KeyCode.C))Show(GameplayWindow.Detail);
                if(Input.GetKeyDown(KeyCode.K))Show(GameplayWindow.Skills);
                if(Input.GetKeyDown(KeyCode.E))
                {if(bossRewards!=null && bossRewards.InteractStardust()){}else if(bossRewards!=null && bossRewards.NearbySoul)bossRewards.OpenSoul();else if(bossRewards!=null && bossRewards.ReadyToFinish)ContinueDream();else if(worldRewards!=null && worldRewards.HasNearbyTarget)worldRewards.Interact();else if(economy!=null && economy.NearbyWell)economy.OpenUpgrade();else if(run.Session.Layout.nodes[run.Session.CurrentNode].type==WorldNodeType.Merchant)Show(GameplayWindow.Shop);else if(run.Session.Cleared[run.Session.CurrentNode])run.ShowMap(true);}
            }
            if(!run.round.player.IsAlive && Window!=GameplayWindow.None && Window!=GameplayWindow.Title)Show(GameplayWindow.None);
            foreach(var bar in bars)if(bar!=null && bar.GetComponent<OriginalWorldHealthBar>().target==null)Destroy(bar);
        }
        private void OnDestroy(){Time.timeScale=1;}
    }
}
