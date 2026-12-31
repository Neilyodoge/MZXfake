using System.Linq;
using UnityEngine;
using MZXFake.Combat;

namespace MZXFake.Gameplay
{
    public sealed partial class MemoryProgression
    {
        public GemRuntime gemRuntime;
        public int DreamDust {get;private set;}
        public GemCast BeginCast(int slot)=>gemRuntime?.Begin(slot);
        public int Rarity(DreamItem item)=>item==null?0:item.isGem?catalog.gems[item.definition].rarity:catalog.memories[item.definition].rarity;
        public int UpgradeCost(DreamItem item)=>item==null?int.MaxValue:Mathf.Max(1,Mathf.RoundToInt(item.isGem?35+.1f*item.quality:30+10*item.level));
        public int DismantleValue(DreamItem item)=>item==null?0:Mathf.Max(1,Mathf.RoundToInt((item.isGem?30+.07f*item.quality:30+1.5f*item.level)*(Rarity(item)==1?1.25f:.75f)));
        public bool CanEdit=>flow.economy?.UpgradeActive!=true && flow.bossRewards?.SelectionActive!=true && flow.HasStarted && flow.run.round.player.IsAlive && !flow.run.IsTransitioning && !flow.run.MapVisible && (flow.Window==GameplayWindow.None || flow.Window==GameplayWindow.Skills);
        public void AddDreamDust(int amount){DreamDust=(int)System.Math.Min(int.MaxValue,(long)DreamDust+Mathf.Max(0,amount));Refresh();}
        public bool SpendDreamDust(int amount){if(amount<0 || DreamDust<amount)return false;DreamDust-=amount;Refresh();return true;}
        public bool Upgrade(int id)=>CanEdit && UpgradeInternal(id);
        internal bool UpgradeFromWell(int id)=>flow.economy!=null && flow.economy.CanUpgrade && SelectedId==id && UpgradeInternal(id);
        internal bool UpgradeFromSoul(int id,int quality,int levels)
        {
            if(flow.bossRewards?.UpgradeInFlight!=true)return false;var item=items.FirstOrDefault(i=>i.id==id && i.slot>=0)??items.FirstOrDefault(i=>i.slot>=0);if(item==null)return false;
            if(item.isGem)item.quality=(int)System.Math.Min(int.MaxValue,(long)item.quality+quality);else item.level=(int)System.Math.Min(int.MaxValue,(long)item.level+levels);
            Notice="灵魂已免费强化 "+Caption(item);UpdateRanges();Refresh();return true;
        }
        private bool UpgradeInternal(int id)
        {
            var item=items.FirstOrDefault(i=>i.id==id);if(item==null || DreamDust<UpgradeCost(item))return false;
            if(item.isGem && item.quality>int.MaxValue-50 || !item.isGem && item.level==int.MaxValue)return false;
            DreamDust-=UpgradeCost(item);if(item.isGem)item.quality+=50;else item.level++;
            Notice="已升级 "+Caption(item);UpdateRanges();Refresh();return true;
        }
        public bool Dismantle(int id)
        {
            var item=items.FirstOrDefault(i=>i.id==id);if(!CanEdit || item==null || item.slot>=0)return false;
            int amount=DismantleValue(item);items.Remove(item);gemRuntime?.Forget(item.id);SelectedId=-1;Notice="拆解 "+Name(item)+" · 获得 "+amount+" 梦尘";AddDreamDust(amount);UpdateRanges();Refresh();return true;
        }
        public DreamItem MergeTarget(DreamItem item)=>item==null || !item.isGem?null:items.FirstOrDefault(i=>i!=item && i.isGem && i.definition==item.definition);
        public bool Merge(int id)
        {
            var source=items.FirstOrDefault(i=>i.id==id);var target=MergeTarget(source);
            if(!CanEdit || source==null || source.slot>=0 || target==null)return false;
            target.quality=(int)System.Math.Min(int.MaxValue,System.Math.Max((long)target.quality+source.quality,(long)System.Math.Max(target.quality,source.quality)+1));
            target.maxSellGold=(int)System.Math.Min(int.MaxValue,(long)target.maxSellGold+source.maxSellGold);
            items.Remove(source);gemRuntime?.Forget(source.id);SelectedId=target.id;Notice="已合并 "+Caption(target);UpdateRanges();Refresh();return true;
        }
    }
}
