using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.World;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    public sealed partial class WorldEconomy : MonoBehaviour
    {
        [Serializable] public sealed class StoneState {public bool gold,destroyed;public int hits;public Vector3 position;}
        private sealed class SavedRoom {public readonly List<StoneState> stones=new List<StoneState>();public Vector3 wellPosition;public int upgrades;}
        public GameplayFlow flow;
        public WorldEconomyCatalog catalog;
        private WorldSession session;
        private readonly HashSet<int> wellNodes=new HashSet<int>();
        private readonly Dictionary<int,SavedRoom> rooms=new Dictionary<int,SavedRoom>();
        private readonly HashSet<CurrencyPickup> pickups=new HashSet<CurrencyPickup>();
        private SavedRoom current;
        private UpgradeWellVisual well;
        public bool UpgradeActive {get;private set;}
        public int BaseSlot {get;private set;}=-1;
        public CombatEntity Player=>flow.run.round.player;
        public bool CanAct=>flow.HasStarted && !flow.BlocksInput && Player.IsAlive && !flow.run.IsTransitioning;
        public int PendingDust=>pickups.Where(p=>p!=null && !p.Collected && !p.gold && !p.experience).Sum(p=>p.Amount);
        public int PendingGold=>pickups.Where(p=>p!=null && !p.Collected && p.gold).Sum(p=>p.Amount)+QueuedGold;
        public int Upgrades=>current?.upgrades??0;
        public Vector3 WellPosition=>current?.wellPosition??Vector3.zero;
        public bool HasWell=>well!=null;
        public bool NearbyWell=>HasWell && Vector3.Distance(Player.transform.position,WellPosition)<=catalog.focusDistance;
        public IEnumerable<int> WellNodes {get{EnsurePlan();return wellNodes;}}
        public bool IsWellNode(int node){EnsurePlan();return wellNodes.Contains(node);}
        public IEnumerable<ResourceStone> Stones=>flow.run.CurrentEnvironment.GetComponentsInChildren<ResourceStone>();
        public void ResetRun()
        {
            CancelUpgrade();ResetMonsterDrops();foreach(var pickup in pickups.ToArray())if(pickup!=null)pickup.Discard();pickups.Clear();
            rooms.Clear();wellNodes.Clear();session=null;current=null;well=null;
        }
        private static uint StableHash(string name)
        {uint value=2166136261;foreach(byte b in System.Text.Encoding.UTF8.GetBytes(name)){value^=b;value=unchecked(value*16777619);}return value;}
        public void BeginZone(){FlushPickups();CancelUpgrade();rooms.Clear();wellNodes.Clear();session=null;current=null;well=null;}
        private void EnsurePlan()
        {
            if(flow.run.Session==null || ReferenceEquals(session,flow.run.Session))return;
            session=flow.run.Session;wellNodes.Clear();
            var candidates=Enumerable.Range(0,session.Layout.nodes.Length).Where(i=>session.Layout.nodes[i].type==WorldNodeType.Combat && i!=session.Layout.hunterStartNode).ToArray();
            var random=new DewRandom(unchecked(flow.run.seed+StableHash("RoomMod_SpawnWell")));float amount=catalog.wellRatio*candidates.Length;int count=Mathf.FloorToInt(amount)+(random.NextFloat()<amount-Mathf.Floor(amount)?1:0);
            // Original SpawnWithCount takes the first compatible node. Other modifier pools are still pending.
            foreach(int node in candidates.Take(count))wellNodes.Add(node);
        }
        private Vector3 Floor(ForestRoomGameplay room,DewRandom random,List<Vector3> used)
        {
            var areas=room.areas.Where(a=>a.nodes!=null && a.nodes.Length>0).ToArray();
            if(areas.Length==0)throw new InvalidOperationException("No original prop nodes in "+room.name);
            for(int attempt=0;attempt<100;attempt++)
            {
                var area=areas[random.Range(0,areas.Length)];var point=area.nodes[random.Range(0,area.nodes.Length)];
                if(!NavMesh.SamplePosition(point,out var floor,3,NavMesh.AllAreas) || !area.Contains(floor.position) || used.Any(p=>Vector3.Distance(p,floor.position)<2))continue;
                used.Add(floor.position);return floor.position;
            }
            var fallback=areas.SelectMany(a=>a.nodes).FirstOrDefault(p=>NavMesh.SamplePosition(p,out var floor,3,NavMesh.AllAreas));
            if(!NavMesh.SamplePosition(fallback,out var sampled,3,NavMesh.AllAreas))throw new InvalidOperationException("No floor for original prop "+room.name);
            used.Add(sampled.position);return sampled.position;
        }
        public void EnterRoom()
        {
            CancelUpgrade();EnsurePlan();well=null;int node=session.CurrentNode;var type=session.Layout.nodes[node].type;
            var room=flow.run.CurrentEnvironment.GetComponent<ForestRoomGameplay>();
            if(!rooms.TryGetValue(node,out current))
            {
                current=new SavedRoom();rooms[node]=current;var used=new List<Vector3>();var random=new DewRandom(unchecked(flow.run.seed+(uint)node+(uint)-16116));
                if(type==WorldNodeType.Start || type==WorldNodeType.Combat)
                {
                    bool start=type==WorldNodeType.Start;
                    int goldCount=start?1:random.NextFloat()<.35f?random.Range(1,4):0;
                    int dustCount=start?1:random.NextFloat()<.75f?random.Range(1,3):0;
                    for(int i=0;i<goldCount+dustCount;i++){bool gold=i<goldCount;current.stones.Add(new StoneState{gold=gold,hits=gold?2:3,position=Floor(room,random,used)});}
                }
                if(wellNodes.Contains(node))current.wellPosition=Floor(room,new DewRandom(unchecked(flow.run.seed+(uint)node+(uint)-10000)),used);
            }
            var root=new GameObject("OriginalExplorationProps");root.transform.SetParent(room.transform,false);
            foreach(var stone in current.stones.Where(s=>!s.destroyed))
            {var obj=Instantiate(stone.gold?catalog.goldStone:catalog.dustStone,stone.position,Quaternion.identity,root.transform);obj.Initialize(this,stone);}
            if(wellNodes.Contains(node))well=Instantiate(catalog.well,current.wellPosition,Quaternion.identity,root.transform);
        }
        public void DropCurrency(bool gold,int amount,Vector3 position)
        {
            if(amount<=0)return;var random=new DewRandom(unchecked(flow.run.seed+(uint)session.CurrentNode+(uint)pickups.Count+1927));
            int per=gold?Mathf.Max(1,amount/3):Mathf.Max(amount/5,10);int initial=amount;
            while(amount>0)
            {int value=gold && amount==initial?Mathf.Min(amount,per+initial%3):Mathf.Min(amount,per);amount-=value;var pickup=Instantiate(gold?catalog.gold:catalog.dust,position,Quaternion.identity);pickup.Initialize(this,value,random);pickups.Add(pickup);}
        }
        internal void Credit(CurrencyPickup pickup)
        {if(!pickups.Remove(pickup))return;if(pickup.experience)flow.ReceiveExperience(pickup.Amount);else if(pickup.gold)flow.AddGold(pickup.Amount);else flow.progression.AddDreamDust(pickup.Amount);}
        public void FlushPickups()
        {
            if(!flow.HasStarted || !Player.IsAlive)return;
            FlushQueuedOrbs();foreach(var pickup in pickups.ToArray())if(pickup!=null && !pickup.Collected)pickup.Collect();
        }
        public bool OpenUpgrade()
        {
            if(!CanAct || !NearbyWell)return false;UpgradeActive=true;BaseSlot=-1;well.Open();flow.Show(GameplayWindow.Skills);flow.progression.view.Refresh();return true;
        }
        public void CancelUpgrade(){UpgradeActive=false;BaseSlot=-1;}
        public void SelectBase(int slot)
        {if(!UpgradeActive)return;BaseSlot=slot==0||slot==3||slot==4?slot:-1;flow.progression.view.Refresh();}
        public void SelectItem(){BaseSlot=-1;}
        private bool ValidProvider=>UpgradeActive && NearbyWell && flow.HasStarted && Player.IsAlive && !flow.run.IsTransitioning && !flow.run.MapVisible && flow.Window==GameplayWindow.Skills;
        private int BaseIndex=>BaseSlot==0?0:BaseSlot==3?1:BaseSlot==4?2:-1;
        public int Cost=>BaseIndex>=0?(int)Math.Min(int.MaxValue,40L+10L*(flow.ranks[BaseIndex]-1)):flow.progression.UpgradeCost(flow.progression.Selected);
        public bool CanUpgrade=>ValidProvider && (BaseIndex>=0 || flow.progression.Selected!=null && flow.progression.Selected.slot>=0) && flow.progression.DreamDust>=Cost;
        public bool ConfirmUpgrade()
        {
            if(!CanUpgrade)return false;bool result;
            if(BaseIndex>=0)
            {
                int index=BaseIndex;if(flow.ranks[index]==int.MaxValue)return false;
                result=flow.progression.SpendDreamDust(Cost);if(!result)return false;flow.ranks[index]++;
                var combat=flow.progression.Combat;combat.cannonLevel=flow.ranks[0];combat.burstLevel=flow.ranks[1];combat.IdentityLevel=flow.ranks[2];
            }
            else result=flow.progression.UpgradeFromWell(flow.progression.Selected.id);
            if(!result)return false;current.upgrades++;well.Upgrade();flow.Refresh();return true;
        }
        public string Hint
        {
            get
            {
                if(NearbyWell)return "E 使用闪耀之井 · 梦之尘强化记忆与精粹";
                if(flow.run.CurrentEnvironment==null)return null;
                var stone=Stones.FirstOrDefault(s=>s.GetComponent<CombatEntity>().IsAlive && Vector3.Distance(s.transform.position,Player.transform.position)<4);
                return stone==null?null:(stone.gold?"黄金碎片":"梦之尘碎片")+" · 左键攻击击碎 · 剩余 "+Mathf.CeilToInt(stone.GetComponent<CombatEntity>().Health)+" 次命中";
            }
        }
    }
}
