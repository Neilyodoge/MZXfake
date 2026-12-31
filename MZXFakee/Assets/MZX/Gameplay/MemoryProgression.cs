using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using MZXFake.Combat;
using MZXFake.World;

namespace MZXFake.Gameplay
{
    public sealed partial class MemoryProgression : MonoBehaviour
    {
        public GameplayFlow flow;
        public MemoryCatalog catalog;
        public ProgressionUI view;
        public readonly List<DreamItem> items=new List<DreamItem>();
        public DreamItem Pending {get;private set;}
        public int PlatinumCoins {get;private set;}
        public int RewardRooms {get;private set;}
        public int SelectedId {get;private set;}=-1;
        public string Notice {get;private set;}="选择记忆或宝石，再选择装备位置";
        private int nextId;
        private readonly Queue<int> rewardFlow=new Queue<int>();
        private readonly Dictionary<int,DreamItem> roomRewards=new Dictionary<int,DreamItem>();
        private readonly HashSet<int> claimed=new HashSet<int>();
        private readonly Dictionary<int,DreamStock[]> shops=new Dictionary<int,DreamStock[]>();
        private readonly float[] readyAt=new float[4],lockedCooldown=new float[4];
        private readonly int[] cooldownLocks=new int[4],chargeOwner=new int[4];
        private readonly Dictionary<int,SkillCharges> chargeBanks=new Dictionary<int,SkillCharges>();
        private SkillCharges Bank(DreamItem item)
        {
            if(item==null || catalog.memories[item.definition].maxCharges<=1)return null;
            if(!chargeBanks.TryGetValue(item.id,out var bank)){bank=new SkillCharges(catalog.memories[item.definition].maxCharges,catalog.memories[item.definition].cooldown/(1+.06f*(item.level-1)));chargeBanks[item.id]=bank;}return bank;
        }
        private void Update()
        {
            foreach(var item in items){if(item.isGem)continue;var bank=Bank(item);if(bank==null)continue;bank.SetRecharge(item.slot>=0?Duration(item.slot):catalog.memories[item.definition].cooldown/(1+.06f*(item.level-1)));bank.Tick(Time.deltaTime);}
        }
        public int MaxCharges(int slot){var item=Equipped(slot);return item==null?1:Mathf.Max(1,catalog.memories[item.definition].maxCharges);}
        public int Charges(int slot){var bank=Bank(Equipped(slot));return bank==null?(Remaining(slot)>0?0:1):bank.Available;}
        public float RechargeRemaining(int slot){var bank=Bank(Equipped(slot));return bank==null?Remaining(slot):bank.RechargeRemaining;}
        private readonly GameObject[] ranges=new GameObject[3];
        public LacertaCombat Combat=>flow.run.round.player.GetComponent<LacertaCombat>();
        public DreamItem Selected=>items.FirstOrDefault(x=>x.id==SelectedId);
        public DreamItem Equipped(int slot)=>items.FirstOrDefault(x=>!x.isGem && x.slot==slot);
        public IEnumerable<DreamItem> Gems(int slot)=>items.Where(x=>x.isGem && x.slot==slot);
        public Sprite Icon(DreamItem item)=>item==null?null:item.isGem?catalog.gems[item.definition].icon:catalog.memories[item.definition].icon;
        public string Name(DreamItem item)=>item==null?"":item.isGem?catalog.gems[item.definition].title:catalog.memories[item.definition].title;
        public string Caption(DreamItem item)=>item==null?"":Name(item)+(Rarity(item)==10?" · 独特":"")+(item.isGem?" · 品质 "+item.quality:" · Lv."+item.level);
        public string Description(DreamItem item)
        {
            if(item==null)return "选择下方物品，装备或镶嵌到技能上";
            return Caption(item)+"\n"+(item.isGem?catalog.gems[item.definition].description:catalog.memories[item.definition].description)+"\n"+(item.slot<0?"在背包中":"已装备 "+SlotName(item.slot));
        }
        public static string SlotName(int slot)=>new[]{"Q","W","E","R","D","空格"}[Mathf.Clamp(slot,0,5)];
        public void ResetProgress()
        {
            Combat?.GetComponent<OriginalHysteria>()?.Cancel(false);items.Clear();chargeBanks.Clear();Array.Clear(chargeOwner,0,4);shops.Clear();roomRewards.Clear();claimed.Clear();rewardFlow.Clear();Array.Clear(readyAt,0,readyAt.Length);
            Array.Clear(cooldownLocks,0,4);Array.Clear(lockedCooldown,0,4);
            gemRuntime?.ResetRun();DreamDust=0;Pending=null;nextId=RewardRooms=PlatinumCoins=0;SelectedId=-1;Notice="清理房间可获得记忆或宝石";
            UpdateRanges();
        }
        public void BeginZone(){Combat?.CancelActions();shops.Clear();roomRewards.Clear();claimed.Clear();Pending=null;SelectedId=-1;UpdateRanges();}
        private DewRandom RandomFor(int salt)=>new DewRandom(unchecked(flow.run.seed+(uint)flow.run.Session.CurrentNode+(uint)salt));
        public DreamItem CreateUnique(MemoryKind kind,int level)
        {int index=Array.FindIndex(catalog.memories,m=>m.kind==kind && m.rarity==10);if(index<0)throw new InvalidOperationException("Missing unique memory "+kind);return new DreamItem{id=++nextId,definition=index,level=Mathf.Clamp(level,1,100)};}
        public DreamItem Roll(bool gem,DewRandom rng)
        {
            // Forest is zone zero: original common skill bounds are both Lv.1.
            int rarity=gem && catalog.gems.Any(g=>g.rarity==1) && rng.NextFloat()<.3f/1.3f?1:0;
            int quality=gem?Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(rarity==0?25:35,rarity==0?30:45,catalog.gemQualityCurve.Evaluate(rng.NextFloat()))/10)*10,10,2000):0;
            int definition=gem?catalog.gems.Select((g,i)=>new{g,i}).Where(x=>x.g.rarity==rarity).Select(x=>x.i).ToArray()[rng.Range(0,catalog.gems.Count(g=>g.rarity==rarity))]:catalog.memories.Select((m,i)=>new{m,i}).Where(x=>x.m.rarity==0).Select(x=>x.i).ToArray()[rng.Range(0,catalog.memories.Count(m=>m.rarity==0))];
            return new DreamItem{id=++nextId,isGem=gem,definition=definition,level=1,quality=quality};
        }
        public bool PrepareReward(int node,bool boss)
        {
            if(claimed.Contains(node)){Pending=null;return false;}
            if(roomRewards.TryGetValue(node,out var existing)){Pending=existing;return existing!=null;}
            if(boss){roomRewards[node]=null;claimed.Add(node);RewardRooms++;Pending=null;return false;}
            var rng=RandomFor(-641);
            if(rewardFlow.Count==0)
            {
                int[] block=RewardRooms==0?new[]{1,1,0,0}:new[]{1,2,0,0};
                // Fisher-Yates follows Dew's forward shuffle.
                for(int i=0;i<block.Length;i++){int j=rng.Range(i,block.Length);int t=block[i];block[i]=block[j];block[j]=t;}
                foreach(int t in block)rewardFlow.Enqueue(t);
            }
            int type=rewardFlow.Dequeue();RewardRooms++;
            Pending=type==0?null:Roll(type==2,rng);roomRewards[node]=Pending;
            if(Pending==null)claimed.Add(node);
            return Pending!=null;
        }
        internal void SetPending(DreamItem item){Pending=item;}
        internal DreamItem ReleaseReward(int node)
        {
            if(claimed.Contains(node) || !roomRewards.TryGetValue(node,out var item) || item==null)return null;
            claimed.Add(node);Pending=null;return item;
        }
        internal bool ReceiveWorldItem(DreamItem item)
        {
            if(item==null || items.Any(x=>x.id==item.id))return false;
            if(item.isGem)
            {
                var same=items.FirstOrDefault(x=>x.isGem && x.slot>=0 && x.definition==item.definition);
                if(same!=null)
                {
                    same.quality=(int)System.Math.Min(int.MaxValue,System.Math.Max((long)same.quality+item.quality,(long)System.Math.Max(same.quality,item.quality)+1));
                    same.maxSellGold=(int)System.Math.Min(int.MaxValue,(long)same.maxSellGold+item.maxSellGold);
                    SelectedId=same.id;Notice="已合并 "+Caption(same);UpdateRanges();Refresh();return true;
                }
            }
            items.Add(item);SelectedId=item.id;Notice="已拾取 "+Caption(item);
            if(!item.isGem){if(Equipped(1)==null)Equip(item.id,1);else if(Equipped(2)==null)Equip(item.id,2);}
            Refresh();return true;
        }
        public bool Claim(int option)
        {
            // Rewards now require physical shrine use and world pickup; UI cannot claim remotely.
            return false;
        }
        public bool Select(int id)
        {if(!items.Any(x=>x.id==id))return false;flow.economy?.SelectItem();flow.bossRewards?.SelectItem();SelectedId=id;Refresh();return true;}
        public bool CanEquip(DreamItem item,int slot)
        {
            if(flow.economy?.UpgradeActive==true || flow.bossRewards?.SelectionActive==true || item==null || slot<0 || slot>3)return false;
            if(!item.isGem)return (slot==1 || slot==2) && item.slot!=slot;
            if(slot==1 || slot==2)if(Equipped(slot)==null)return false;
            return item.slot!=slot && Gems(slot).Count()<3 && !items.Any(x=>x.isGem && x.slot>=0 && x.definition==item.definition && x.id!=item.id);
        }
        public bool Equip(int id,int slot)
        {
            var item=items.FirstOrDefault(x=>x.id==id);
            if(!CanEquip(item,slot)){Notice="无法装备：记忆需放入 W/E；宝石需有空槽且全身不能重复同类";Refresh();return false;}
            if(!item.isGem)
            {
                if(item.slot>=0)foreach(var gem in Gems(item.slot).ToArray())gem.slot=-1;
                var hysteria=Combat.GetComponent<OriginalHysteria>();if(hysteria!=null && (hysteria.Socket==slot || hysteria.Socket==item.slot))hysteria.Cancel(false);
                var former=Equipped(slot);if(former!=null)former.slot=-1;
                // Keep the socket's cooldown when swapping memories to prevent free resets.
            }
            gemRuntime?.Forget(item.id);item.slot=slot;SelectedId=id;Notice=Caption(item)+" → "+SlotName(slot);UpdateRanges();Refresh();return true;
        }
        public bool Unequip(int id)
        {
            var item=items.FirstOrDefault(x=>x.id==id);if(flow.economy?.UpgradeActive==true || flow.bossRewards?.SelectionActive==true || item==null || item.slot<0)return false;
            if(!item.isGem){var hysteria=Combat.GetComponent<OriginalHysteria>();if(hysteria?.Socket==item.slot)hysteria.Cancel(false);foreach(var gem in Gems(item.slot).ToArray())gem.slot=-1;}
            gemRuntime?.Forget(item.id);item.slot=-1;Notice="已卸下 "+Name(item);UpdateRanges();Refresh();return true;
        }
        public int Value(DreamItem item)=>Mathf.Max(1,Mathf.RoundToInt(item.isGem?(Rarity(item)==1?110:85)*(1+.01f*item.quality):115*(1+.175f*(item.level-1))));
        public int SellPrice(DreamItem item)=>Mathf.Min(item.maxSellGold,Mathf.Max(1,Mathf.RoundToInt(Value(item)*.7f)));
        public bool Sell(int id)
        {
            if(flow.economy?.UpgradeActive==true || flow.bossRewards?.SelectionActive==true || flow.run.Session.Layout.nodes[flow.run.Session.CurrentNode].type!=WorldNodeType.Merchant)return false;
            var item=items.FirstOrDefault(x=>x.id==id);if(item==null || item.slot>=0)return false;
            flow.AddGold(SellPrice(item));items.Remove(item);Notice="已出售 "+Name(item);SelectedId=-1;Refresh();return true;
        }
        public DreamStock[] Stock()
        {
            if(flow.run.Session==null)return Array.Empty<DreamStock>();
            int node=flow.run.Session.CurrentNode;
            if(flow.run.Session.Layout.nodes[node].type!=WorldNodeType.Merchant)return Array.Empty<DreamStock>();
            if(!shops.TryGetValue(node,out var stock)){stock=MakeStock(RandomFor(-84737));shops[node]=stock;}
            return stock;
        }
        private DreamStock[] MakeStock(DewRandom rng)
        {
            var stock=new DreamStock[6];
            for(int i=0;i<6;i++)
            {var item=Roll(i>=3,rng);stock[i]=new DreamStock{item=item,count=Mathf.Max(1,Mathf.RoundToInt(rng.NextFloat(i>=3?.7f:.2f,i>=3?2:1.8f))),price=Value(item)};}
            return stock;
        }
        public bool Buy(int index)
        {
            var stock=Stock();if(index<0 || index>=stock.Length)return false;var entry=stock[index];
            if(entry.count<=0 || !flow.SpendGold(entry.price))return false;
            entry.count--;var source=entry.item;
            var item=new DreamItem{id=++nextId,definition=source.definition,isGem=source.isGem,quality=source.quality,level=source.level,maxSellGold=Mathf.Min(SellPrice(source),entry.price)};
            items.Add(item);SelectedId=item.id;Notice="购买成功，打开 K 装备 "+Name(item);Refresh();return true;
        }
        public bool RefreshShop()
        {
            if(PlatinumCoins<=0 || Stock().Length==0)return false;
            PlatinumCoins--;int node=flow.run.Session.CurrentNode;shops[node]=MakeStock(RandomFor(109+nextId));Refresh();return true;
        }
        public float Remaining(int slot)
        {
            if(cooldownLocks[slot]>0)return lockedCooldown[slot];var item=Equipped(slot);var bank=Bank(item);
            if(bank!=null && chargeOwner[slot]==item.id)return bank.Available>0?0:bank.RechargeRemaining;
            return Mathf.Max(0,readyAt[slot]-Time.time);
        }
        public void LockCooldown(int slot){if(cooldownLocks[slot]++==0)lockedCooldown[slot]=Duration(slot);}
        public void UnlockCooldown(int slot){if(cooldownLocks[slot]<=0)return;if(--cooldownLocks[slot]==0)readyAt[slot]=Time.time+lockedCooldown[slot];}
        public void ReduceCooldownRatio(int slot,float ratio){if(slot<0 || slot>3)return;gemRuntime?.ReduceGemCooldowns(slot,ratio);if(slot==0 || slot==3){Combat.ReduceSkillCooldownRatio(slot,ratio);return;}if(cooldownLocks[slot]>0)lockedCooldown[slot]*=1-Mathf.Clamp01(ratio);else {var bank=Bank(Equipped(slot));if(bank!=null && chargeOwner[slot]==Equipped(slot).id){bank.ReduceRemainingRatio(ratio);readyAt[slot]=Time.time+bank.RechargeRemaining;}else readyAt[slot]=Time.time+Remaining(slot)*(1-Mathf.Clamp01(ratio));}}
        public float Duration(int slot)
        {
            var memory=Equipped(slot);float baseTime=slot==0?Combat.handCannonCooldown:slot==3?Combat.burstCooldown:memory==null?1:catalog.memories[memory.definition].cooldown;
            float haste=slot==0?6*(Combat.cannonLevel-1):slot==3?6*(Combat.burstLevel-1):memory==null?0:6*(memory.level-1);
            float result=baseTime/(1+.01f*haste);
            foreach(var gem in Gems(slot))if(catalog.gems[gem.definition].kind==GemKind.Efficiency)result/=1+.01f*GemValue(gem);
            return result;
        }
        public float GemValue(DreamItem gem)=>catalog.gems[gem.definition].value*(1+.00999999f*Mathf.Max(1,gem.quality));
        public float Damage(int slot,float amount,CombatEntity target)
        {
            foreach(var gem in Gems(slot))
            {
                var d=catalog.gems[gem.definition];bool amplify=d.kind==GemKind.Confidence && Vector2.Distance(new Vector2(Combat.transform.position.x,Combat.transform.position.z),new Vector2(target.transform.position.x,target.transform.position.z))<=d.radius+(target.GetComponent<CharacterController>()?.radius??.4f)
                    || d.kind==GemKind.Lethality && target.Health/target.maxHealth>=d.healthThreshold;
                if(amplify){amount*=1+GemValue(gem);if(d.impact!=null)CombatEffects.Spawn(d.impact,target.transform.position+Vector3.up,Quaternion.identity,2);}
            }
            return amount;
        }
        public bool TryCast(int slot,Vector3 direction)
        {
            if(slot!=1 && slot!=2 || flow.BlocksInput || flow.run.round.player.IsStunned || Combat.ActionLocked || Combat.Hysteria?.BlocksAbilities==true || !flow.run.round.player.IsAlive || Remaining(slot)>0 || cooldownLocks[slot]>0)return false;
            var item=Equipped(slot);if(item==null)return false;
            var definition=catalog.memories[item.definition];if(definition.kind==MemoryKind.Hysteria && definition.hysteria==null)return false;if(definition.kind==MemoryKind.Starfall && !OriginalStarfall.HasTargets(Combat.GetComponent<CombatEntity>(),definition.castRange))return false;
            var bank=Bank(item);if(bank!=null){if(!bank.TrySpend())return false;chargeOwner[slot]=item.id;readyAt[slot]=Time.time+bank.RechargeRemaining;}else{chargeOwner[slot]=0;readyAt[slot]=Time.time+Duration(slot);}if(definition.kind==MemoryKind.IceBlock)LockCooldown(slot);Combat.CastMemory(definition,item.level,slot,direction);return true;
        }
        private void UpdateRanges()
        {
            for(int i=0;i<ranges.Length;i++){if(ranges[i]!=null)Destroy(ranges[i]);ranges[i]=null;}
            if(catalog==null || flow==null)return;
            foreach(var gem in items.Where(x=>x.isGem && x.slot>=0))
            {
                var d=catalog.gems[gem.definition];if(d.rangeEffect==null)continue;
                ranges[gem.definition]=Instantiate(d.rangeEffect,Combat.transform);ranges[gem.definition].transform.localPosition=Vector3.zero;ranges[gem.definition].SetActive(true);
            }
        }
        public void Refresh()
        {
            if(view!=null)view.Refresh();
            if(flow!=null)
            {
                flow.Refresh();
                foreach(var display in flow.hud.GetComponentsInChildren<MZXFake.UI.OriginalSkillHud>(true))display.RefreshNow();
            }
        }
    }
}
