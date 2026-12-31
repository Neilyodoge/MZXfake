using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.World;
using MZXFake.Combat;
using MZXFake.UI;
namespace MZXFake.Gameplay
{
    public enum BossSoulPhase {None,Waiting,Preparing,Ready,Releasing,Unlocked}
    public sealed class BossRewardService : MonoBehaviour
    {
        public GameplayFlow flow;
        public BossRewardCatalog catalog;
        public HysteriaCatalog uniqueReward;
        public int UniqueRolls {get;private set;}
        public int UniqueDrops {get;private set;}
        public float LastUniqueRoll {get;private set;}=-1;
        private DewRandom uniqueRandom;
        public BossSoulPhase Phase {get;private set;}
        public bool SelectionActive {get;private set;}
        public int BaseSlot {get;private set;}=-1;
        public bool Used {get;private set;}
        public bool UpgradeInFlight {get;private set;}
        public int Stardust {get;private set;}
        public int GoldReleased {get;private set;}
        public int DustReleased {get;private set;}
        public int StardustReleased {get;private set;}
        public int HealArrivals {get;private set;}
        public Vector3 SoulPosition {get;private set;}
        public bool ExitLocked=>Phase==BossSoulPhase.Waiting || Phase==BossSoulPhase.Preparing || Phase==BossSoulPhase.Ready || Phase==BossSoulPhase.Releasing;
        public bool CanTick=>flow.HasStarted && !flow.BlocksInput && !flow.run.IsTransitioning && Time.deltaTime>0;
        public CombatEntity Player=>flow.run.round.player;
        public bool CanAct=>flow.HasStarted && !flow.BlocksInput && !flow.run.IsTransitioning && Player.IsAlive;
        public bool NearbySoul=>Phase==BossSoulPhase.Ready && Vector3.Distance(Player.transform.position,SoulPosition)<=4.25f;
        public IEnumerable<RegenOrb> RegenOrbs=>orbs.Where(o=>o!=null && !o.Collected);
        public IEnumerable<StardustVisual> Stars=>stars.Where(s=>s!=null && !s.Collected);
        public int Projectiles=>projectiles.Count;
        private readonly HashSet<RegenOrb> orbs=new HashSet<RegenOrb>();
        private readonly HashSet<StardustVisual> stars=new HashSet<StardustVisual>();
        private readonly HashSet<DirectedRewardProjectile> projectiles=new HashSet<DirectedRewardProjectile>();
        private readonly List<GameObject> effects=new List<GameObject>();
        private BossSoulVisual soul;
        private DirectedRewardProjectile upgradeFlight;
        private DewRandom random;
        private sealed class StarBatch {public int remaining,total;public Vector3 position;public float timer;}
        private readonly List<StarBatch> starBatches=new List<StarBatch>();
        private int generation,releaseStep;
        private int resolvedBossNode=-1;
        private bool soulResolved;
        private float timer;
        private TMPro.TMP_Text starLabel;
        private Vector3 dropPosition;
        private void Start(){starLabel=flow.hud.transform.Find("Playing View/Hero InfoBar/Currency Display/Stardust Group/Stardust Text").GetComponent<TMPro.TMP_Text>();RefreshWallet();}
        private void RefreshWallet(){if(starLabel!=null)starLabel.text=Stardust.ToString();}
        private DewRandom Random=>random??(random=new DewRandom(flow.run.seed^0x55b37a91u));
        public float RegenChance(ForestMonsterKind kind,float healthRatio)
        {int type=flow.growthCatalog.monsterTypes[(int)kind];return Mathf.Lerp(catalog.regenLow[type],catalog.regenMax[type],Mathf.Clamp01(healthRatio))*(flow.difficulty?.Active?.regenOrbChanceMultiplier??1);}
        public void MonsterDied(ForestMonsterKind kind,Vector3 position)
        {
            if(!flow.HasStarted || !Player.IsAlive || flow.run.IsTransitioning)return;
            if(Random.NextFloat()<RegenChance(kind,Player.Health/Player.maxHealth))SpawnRegen(position);
            int type=flow.growthCatalog.monsterTypes[(int)kind];if(Random.NextFloat()<catalog.stardustChance[type])DropStardust(catalog.deathStardust,position);
            if(kind==ForestMonsterKind.BossDemon || kind==ForestMonsterKind.BossSkoll)dropPosition=position;
        }
        private Vector3 Floor(Vector3 position)
        {return NavMesh.SamplePosition(position,out var hit,5,NavMesh.AllAreas)?hit.position:Player.transform.position;}
        public RegenOrb SpawnRegen(Vector3 position)
        {var orb=Instantiate(catalog.regen,Floor(position),Quaternion.identity);orb.Initialize(this,Random);orbs.Add(orb);return orb;}
        public void RegenCollected(RegenOrb orb)
        {
            if(!orbs.Remove(orb))return;
            int epoch=generation;var pos=orb.transform.position;
            foreach(var ally in FindObjectsOfType<CombatEntity>().Where(e=>e.IsAlive && !e.isResource && e.faction==Player.faction && FlatDistance(e.transform.position,pos)<=catalog.healRange))
            {
                var target=ally;Launch(catalog.healProjectile,pos,target,()=>
                {if(epoch!=generation || target==null || !target.IsAlive)return;target.Heal(target.maxHealth*catalog.healRatio);HealArrivals++;var fx=Instantiate(catalog.healEffect,target.transform.position,Quaternion.identity);effects.Add(fx);OriginalLootVisual.Play(fx);Destroy(fx,2);});
            }
        }
        internal void RegenDiscarded(RegenOrb orb){orbs.Remove(orb);}
        private static float FlatDistance(Vector3 a,Vector3 b){a.y=b.y=0;return Vector3.Distance(a,b);}
        private DirectedRewardProjectile Launch(DirectedRewardProjectile prefab,Vector3 position,CombatEntity target,Action action)
        {var obj=Instantiate(prefab,position,Quaternion.identity);projectiles.Add(obj);obj.Initialize(this,target,action,Random);return obj;}
        internal void ProjectileFinished(DirectedRewardProjectile obj){projectiles.Remove(obj);if(obj==upgradeFlight){UpgradeInFlight=false;upgradeFlight=null;}}
        public void BeginSoul()
        {
            if(Phase!=BossSoulPhase.None || soulResolved)return;
            var position=Floor(dropPosition);var path=new NavMeshPath();
            if(Vector3.Distance(position,Player.transform.position)>5 || !NavMesh.CalculatePath(Player.transform.position,position,NavMesh.AllAreas,path) || path.status!=NavMeshPathStatus.PathComplete)position=Floor(Player.transform.position+Vector3.forward*2);
            SoulPosition=position;Phase=BossSoulPhase.Waiting;timer=0;flow.run.SyncExits();
        }
        public bool OpenSoul()
        {if(!CanAct || !NearbySoul || Used)return false;SelectionActive=true;BaseSlot=-1;flow.Show(GameplayWindow.Skills);flow.progression.view.Refresh();return true;}
        public void CancelSelection(){SelectionActive=false;BaseSlot=-1;}
        public void SelectBase(int slot){if(!SelectionActive)return;BaseSlot=slot==0||slot==3||slot==4?slot:-1;flow.progression.view.Refresh();}
        public void SelectItem(){BaseSlot=-1;}
        public bool CanConfirm=>SelectionActive && NearbySoul && !Used && flow.HasStarted && Player.IsAlive && !flow.run.IsTransitioning && !flow.run.MapVisible && flow.Window==GameplayWindow.Skills && (BaseSlot>=0 || flow.progression.Selected!=null && flow.progression.Selected.slot>=0);
        public bool Confirm()
        {
            if(!CanConfirm)return false;int selectedSlot=BaseSlot,id=flow.progression.SelectedId,epoch=generation;
            var item=selectedSlot<0?flow.progression.Selected:null;
            if(item!=null && (item.isGem?item.quality>int.MaxValue-catalog.addedQuality:item.level>int.MaxValue-catalog.addedLevel))return false;
            if(selectedSlot>=0 && flow.ranks[selectedSlot==0?0:selectedSlot==3?1:2]>int.MaxValue-catalog.addedLevel)return false;
            Used=true;UpgradeInFlight=true;SelectionActive=false;Phase=BossSoulPhase.Releasing;timer=0;releaseStep=0;
            upgradeFlight=Launch(catalog.upgradeProjectile,SoulPosition+Vector3.up*catalog.upgradeHeight,Player,()=>
            {
                if(epoch!=generation || !Player.IsAlive)return;
                if(selectedSlot>=0){int index=selectedSlot==0?0:selectedSlot==3?1:2;flow.ranks[index]+=catalog.addedLevel;var c=flow.progression.Combat;c.cannonLevel=flow.ranks[0];c.burstLevel=flow.ranks[1];c.IdentityLevel=flow.ranks[2];flow.Refresh();}
                else flow.progression.UpgradeFromSoul(id,catalog.addedQuality,catalog.addedLevel);
                UpgradeInFlight=false;
            });
            flow.Show(GameplayWindow.None);return true;
        }
        private void Update()
        {
            if(!CanTick)return;float dt=Time.deltaTime;
            foreach(var batch in starBatches.ToArray()){batch.timer-=dt;if(batch.timer<=0){SpawnNextStar(batch);if(batch.remaining==0)starBatches.Remove(batch);}}
            timer+=dt;
            if(Phase==BossSoulPhase.Waiting && timer>=catalog.deathDelay)
            {soul=Instantiate(catalog.soul,SoulPosition,Quaternion.identity);Phase=BossSoulPhase.Preparing;timer=0;}
            else if(Phase==BossSoulPhase.Preparing && timer>=catalog.soulDelay){Phase=BossSoulPhase.Ready;soul.Ready();timer=0;}
            else if(Phase==BossSoulPhase.Releasing)
            {
                if(releaseStep==0 && timer>=catalog.rewardDelay)
                {
                    soul.Explode();GoldReleased=Round(Random.NextFloat(catalog.goldMin,catalog.goldMax));DustReleased=Round(Random.NextFloat(catalog.dustMin,catalog.dustMax));
                    if(Player.IsAlive){flow.economy.DropRewardOrbs(false,GoldReleased,SoulPosition);flow.economy.DropCurrency(false,DustReleased,SoulPosition);}
                    releaseStep=1;timer=0;
                }
                else if(releaseStep==1 && timer>=catalog.stardustDelay){StardustReleased=catalog.bossStardust-2+(flow.difficulty?.Active?.bossKillBonusStardust??2);DropStardust(StardustReleased,SoulPosition);releaseStep=2;timer=0;}
                else if(releaseStep==2 && timer>=catalog.uniqueDelay){ReleaseUnique();releaseStep=3;timer=0;}
                else if(releaseStep==3 && timer>=catalog.unlockDelay)
                {Phase=BossSoulPhase.Unlocked;soulResolved=true;resolvedBossNode=flow.run.Session.CurrentNode;flow.BossRewardsUnlocked();flow.run.SyncExits();if(soul!=null)Destroy(soul.gameObject,2);}
            }
        }
        private void ReleaseUnique()
        {
            if(uniqueReward==null || !Player.IsAlive || flow.run.zoneId!="Zone_Forest")return;
            if(uniqueRandom==null)uniqueRandom=new DewRandom(flow.run.seed^0x68797374u);LastUniqueRoll=uniqueRandom.NextFloat();UniqueRolls++;
            if(LastUniqueRoll>=uniqueReward.dropChance)return;
            var direction=Player.transform.position-SoulPosition;direction.y=0;direction.Normalize();
            var item=flow.progression.CreateUnique(MemoryKind.Hysteria,uniqueReward.forestLevelMin);
            if(flow.worldRewards.DropUnique(item,Floor(SoulPosition+direction*3))!=null)UniqueDrops++;
        }
        private int Round(float value){int whole=Mathf.FloorToInt(value);return whole+(Random.NextFloat()<value-whole?1:0);}
        public void DropStardust(int amount,Vector3 position){if(amount<=0)return;starBatches.Add(new StarBatch{remaining=amount,total=amount,position=position});}
        private void SpawnNextStar(StarBatch batch)
        {int amount=Mathf.Min(batch.remaining,Mathf.Max(Random.Range(2,4),batch.total/6));batch.remaining-=amount;var offset=Random.OnUnitSphere()*2.5f;offset.y=0;var pos=Floor(batch.position+offset);var obj=Instantiate(catalog.stardust,pos,Quaternion.identity);obj.Initialize(this,amount,Random);stars.Add(obj);batch.timer=Random.NextFloat(.05f,.15f);}
        internal void CreditStardust(StardustVisual star){if(!stars.Remove(star))return;Stardust=(int)Math.Min(int.MaxValue,(long)Stardust+star.Amount);RefreshWallet();}
        public bool InteractStardust(){var star=Stars.Where(s=>s.CanCollect).OrderBy(s=>Vector3.Distance(s.transform.position,Player.transform.position)).FirstOrDefault();return star!=null && star.Collect();}
        public bool ReadyToFinish=>soulResolved && flow.run.Session.CurrentNode==resolvedBossNode && !UpgradeInFlight && starBatches.Count==0 && !Stars.Any();
        public string SoulName=>flow.run.zoneId=="Zone_SnowMountain"?"斯科尔的灵魂":catalog.soulName;
        public string Hint=>ExitLocked?(Phase==BossSoulPhase.Waiting?"首领灵魂正在凝聚 · 出口封锁":Phase==BossSoulPhase.Preparing?"首领灵魂即将苏醒":Phase==BossSoulPhase.Releasing?"灵魂正在释放奖励 · 出口封锁":NearbySoul?"E 触碰 "+SoulName+" · 免费强化一件已装备物品":"靠近 "+SoulName+" · 免费强化一次") : Stars.Any(s=>s.CanCollect)?"E 拾取星尘":soulResolved && flow.run.Session.CurrentNode==resolvedBossNode?(ReadyToFinish?flow.run.HasNextZone?"E 前往破碎雪山 · 已领取灵魂奖励":"E 完成梦境 · 已领取灵魂奖励":"拾取附近星尘 · E 领取"):null;
        public void ClearRoomTransient()
        {
            generation++;CancelSelection();foreach(var orb in orbs.ToArray())if(orb!=null)orb.Discard();orbs.Clear();foreach(var projectile in projectiles.ToArray())if(projectile!=null)projectile.Discard();projectiles.Clear();UpgradeInFlight=false;
            foreach(var fx in effects)if(fx!=null)Destroy(fx);effects.Clear();
            // Stardust is an interactable shrine: no currency is credited by leaving the room.
            foreach(var star in stars.ToArray())if(star!=null)star.Discard();stars.Clear();starBatches.Clear();
            if(soul!=null){Destroy(soul.gameObject);soul=null;}Phase=BossSoulPhase.None;
        }
        public void BeginZone(){ClearRoomTransient();Used=soulResolved=false;resolvedBossNode=-1;random=null;dropPosition=Vector3.zero;timer=0;}
        public void ResetRun(){ClearRoomTransient();Used=soulResolved=false;resolvedBossNode=-1;Stardust=GoldReleased=DustReleased=StardustReleased=HealArrivals=0;random=null;uniqueRandom=null;UniqueRolls=UniqueDrops=0;LastUniqueRoll=-1;dropPosition=Vector3.zero;timer=0;RefreshWallet();}
    }
}
