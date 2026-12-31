using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.World;

namespace MZXFake.Gameplay
{
    public sealed class WorldRewardManager : MonoBehaviour
    {
        public GameplayFlow flow;
        public WorldRewardCatalog catalog;
        public sealed class Drop
        {
            public DreamItem item;
            public Vector3 position;
            public float spawnAt,readyAt;
            public bool collected,reward;
            public float dismantleProgress,lastTap=-100;
        }
        private sealed class RoomReward
        {
            public DreamItem item;
            public Vector3 position;
            public bool unlocked,spent;
            public readonly List<Drop> drops=new List<Drop>();
        }
        private readonly Dictionary<int,RoomReward> rooms=new Dictionary<int,RoomReward>();
        private RoomReward current;
        private GameObject visuals;
        private OriginalShrineVisual shrine;
        private readonly Dictionary<Drop,OriginalLootVisual> dropVisuals=new Dictionary<Drop,OriginalLootVisual>();
        public Vector3 ShrinePosition=>current==null?Vector3.zero:current.position;
        public bool HasShrine=>current?.item!=null;
        public bool Locked=>HasShrine && !current.unlocked;
        public bool Spent=>current!=null && current.spent;
        public IEnumerable<Drop> Drops=>current==null?Enumerable.Empty<Drop>():current.drops.Where(d=>!d.collected);
        public int SavedRooms=>rooms.Count;
        public bool Unclaimed=>current!=null && (current.item!=null && !current.spent || current.drops.Any(d=>d.reward&&!d.collected));
        private Vector3 Player=>flow.run.round.player.transform.position;
        private bool CanAct=>flow.HasStarted && !flow.BlocksInput && flow.run.round.player.IsAlive && !flow.run.IsTransitioning;
        private bool Near(Vector3 p)=>Vector3.Distance(Player,p)<=catalog.focusDistance;
        public bool HasNearbyTarget=>current!=null && (HasShrine&&!Spent&&Near(current.position) || Drops.Any(d=>Near(d.position)));
        public void ResetRewards(){rooms.Clear();current=null;ClearVisuals();}
        private void ClearVisuals(){if(visuals!=null){visuals.SetActive(false);Destroy(visuals);}dropVisuals.Clear();shrine=null;}
        public void EnterRoom()
        {
            ClearVisuals();var run=flow.run;int node=run.Session.CurrentNode;
            if(!rooms.TryGetValue(node,out current))
            {
                current=new RoomReward();rooms[node]=current;
                var type=run.Session.Layout.nodes[node].type;
                if(type==WorldNodeType.Combat || type==WorldNodeType.ExitBoss)
                {
                    flow.progression.PrepareReward(node,type==WorldNodeType.ExitBoss);current.item=flow.progression.Pending;
                    if(current.item!=null)current.position=FindShrineFloor(run.CurrentEnvironment.GetComponent<ForestRoomGameplay>());
                }
            }
            flow.progression.SetPending(current.spent?null:current.item);
            current.unlocked=run.Session.Cleared[node];
            visuals=new GameObject("OriginalWorldRewards");visuals.transform.SetParent(run.CurrentEnvironment.transform,false);
            if(HasShrine)
            {
                var prefab=current.item.isGem?catalog.gemShrine:catalog.memoryShrine;
                shrine=Instantiate(prefab,current.position,Quaternion.identity,visuals.transform);shrine.SetState(!current.unlocked,current.spent);
            }
            foreach(var drop in Drops)CreateDropVisual(drop);
            Sync();
        }
        private Vector3 FindShrineFloor(ForestRoomGameplay room)
        {
            var area=room.areas.LastOrDefault(a=>a.selected);
            if(area==null)throw new InvalidOperationException("Reward room has no selected combat area");
            var candidates=new[]{area.Center}.Concat(area.nodes??Array.Empty<Vector3>());
            foreach(var point in candidates)
                if(NavMesh.SamplePosition(point,out var floor,20,NavMesh.AllAreas) && area.Contains(floor.position))return floor.position;
            throw new InvalidOperationException("Reward shrine has no floor inside "+area.sourcePath);
        }
        public void Unlock()
        {
            if(current==null)return;current.unlocked=true;
            if(shrine!=null)shrine.SetState(false,current.spent,true);Sync();
        }
        public bool UseShrine()
        {
            if(!CanAct || !HasShrine || !current.unlocked || current.spent || !Near(current.position))return false;
            // Commit once before the appearance animation, so travelling cannot duplicate a reward.
            current.spent=true;
            var item=flow.progression.ReleaseReward(flow.run.Session.CurrentNode);
            if(item==null)throw new InvalidOperationException("World shrine lost its prepared reward");
            var drop=new Drop{item=item,position=current.position,spawnAt=Time.time+catalog.useDelay,reward=true};
            drop.readyAt=drop.spawnAt+(item.isGem?catalog.gemModel:catalog.memoryModel).prepareDuration;
            current.drops.Add(drop);CreateDropVisual(drop);shrine.SetState(false,true,true);Sync();return true;
        }
        public Drop DropUnique(DreamItem item,Vector3 position)
        {
            if(current==null || item==null || item.isGem || flow.progression.Rarity(item)!=10)return null;
            if(NavMesh.SamplePosition(position,out var floor,5,NavMesh.AllAreas))position=floor.position;else position=Player;
            var drop=new Drop{item=item,position=position,spawnAt=Time.time,readyAt=Time.time+catalog.memoryModel.prepareDuration,reward=true};current.drops.Add(drop);CreateDropVisual(drop);Sync();return drop;
        }
        public bool Pickup(Drop drop)
        {
            if(!CanAct || current==null || !current.drops.Contains(drop) || drop.collected || Time.time<drop.readyAt || !Near(drop.position))return false;
            if(!flow.progression.ReceiveWorldItem(drop.item))return false;
            drop.collected=true;
            if(dropVisuals.TryGetValue(drop,out var visual)){visual.gameObject.SetActive(false);Destroy(visual.gameObject);dropVisuals.Remove(drop);}
            if(drop.reward)flow.RecordWorldReward();Sync();return true;
        }
        public bool Interact()
        {
            var nearest=Drops.Where(d=>Near(d.position)).OrderBy(d=>Vector3.Distance(Player,d.position)).FirstOrDefault();
            if(nearest!=null)return Pickup(nearest);
            return UseShrine();
        }
        public bool DropInventory(int id)
        {
            if(flow.economy?.UpgradeActive==true || current==null || !flow.HasStarted || !flow.run.round.player.IsAlive || flow.run.MapVisible || flow.run.IsTransitioning || flow.Window!=GameplayWindow.None && flow.Window!=GameplayWindow.Skills)return false;
            var item=flow.progression.items.FirstOrDefault(i=>i.id==id);
            if(item==null || item.slot>=0 || !NavMesh.SamplePosition(Player,out var floor,2,NavMesh.AllAreas))return false;
            var drop=new Drop{item=item,position=floor.position,spawnAt=Time.time,readyAt=Time.time};
            current.drops.Add(drop);flow.progression.items.Remove(item);CreateDropVisual(drop);Sync();return true;
        }
        public bool TapDismantle(Drop drop)
        {
            if(!CanAct || current==null || !current.drops.Contains(drop) || drop.collected || Time.time<drop.readyAt || !Near(drop.position) || Time.time-drop.lastTap<.075f)return false;
            if(Time.time-drop.lastTap>1)drop.dismantleProgress=0;drop.lastTap=Time.time;drop.dismantleProgress+=.4f;
            if(drop.dismantleProgress<1)return true;
            drop.collected=true;int dust=flow.progression.DismantleValue(drop.item);
            if(flow.economy!=null)flow.economy.DropCurrency(false,dust,drop.position);else flow.progression.AddDreamDust(dust);
            if(dropVisuals.TryGetValue(drop,out var visual)){visual.gameObject.SetActive(false);Destroy(visual.gameObject);dropVisuals.Remove(drop);}
            if(drop.reward)flow.RecordWorldReward();Sync();return true;
        }
        private void Update()
        {
            if(!CanAct || !Input.GetKeyDown(KeyCode.F))return;
            var drop=Drops.Where(d=>Near(d.position)).OrderBy(d=>Vector3.Distance(Player,d.position)).FirstOrDefault();if(drop!=null)TapDismantle(drop);
        }
        private void CreateDropVisual(Drop drop)
        {
            var prefab=drop.item.isGem?catalog.gemModel:catalog.memoryModel;
            var visual=Instantiate(prefab,drop.position,Quaternion.identity,visuals.transform);
            visual.Configure(flow.progression.Icon(drop.item),drop.item.isGem,drop.spawnAt,drop.readyAt);dropVisuals.Add(drop,visual);
        }
        private void Sync(){flow.SyncRewardState(Unclaimed);flow.Refresh();}
        public string Hint
        {
            get
            {
                var nearest=Drops.OrderBy(d=>Vector3.Distance(Player,d.position)).FirstOrDefault();
                if(nearest!=null)
                {
                    string text=flow.progression.Caption(nearest.item);
                    return Time.time<nearest.readyAt?text+" · 正在出现":Near(nearest.position)?"E 拾取 / F 拆解 "+text:text+" · 距离 "+Vector3.Distance(Player,nearest.position).ToString("0")+" 米";
                }
                if(!HasShrine || Spent)return null;
                string title=current.item.isGem?"精粹神龛":"记忆神龛";
                if(Locked)return title+"已锁定 · 清理所有战斗区后解锁";
                return Near(current.position)?"E 使用 "+title:title+"已解锁 · 距离 "+Vector3.Distance(Player,current.position).ToString("0")+" 米 · M 选路";
            }
        }
    }
}
