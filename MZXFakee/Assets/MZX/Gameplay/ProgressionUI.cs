using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace MZXFake.Gameplay
{
    public sealed class ProgressionUI : MonoBehaviour
    {
        public MemoryProgression progression;
        public TMP_Text[] slots,inventoryLabels;
        public Image[] slotIcons,inventoryIcons;
        public Button[] slotButtons,inventoryButtons;
        public TMP_Text itemDescription,notice,pageLabel,shopWallet;
        public Button unequip,sell,drop,previous,next,refreshShop,openInventory,upgrade,merge,dismantle;
        public TMP_Text growthWallet;
        private int page;
        private bool InSoul=>progression.flow.bossRewards?.SelectionActive==true;
        private bool InProvider=>InWell || InSoul;
        private int ProviderBase=>InSoul?progression.flow.bossRewards.BaseSlot:progression.flow.economy.BaseSlot;
        private bool InWell=>progression.flow.economy?.UpgradeActive==true;
        private DreamItem[] VisibleItems=>progression.items.Where(i=>!InProvider || i.slot>=0).ToArray();
        private void Awake()
        {
            for(int i=0;i<slotButtons.Length;i++){int slot=i;slotButtons[i].onClick.AddListener(()=>{if(InProvider){var item=progression.Equipped(slot);if((slot==1 || slot==2) && item!=null)progression.Select(item.id);else if(InSoul)progression.flow.bossRewards.SelectBase(slot);else progression.flow.economy.SelectBase(slot);return;}var s=progression.Selected;if(s!=null)progression.Equip(s.id,slot);});}
            for(int i=0;i<inventoryButtons.Length;i++){int index=i;inventoryButtons[i].onClick.AddListener(()=>{var list=VisibleItems;int at=page*inventoryButtons.Length+index;if(at<list.Length)progression.Select(list[at].id);});}
            unequip.onClick.AddListener(()=>{if(progression.Selected!=null)progression.Unequip(progression.Selected.id);});
            sell.onClick.AddListener(()=>{if(progression.Selected!=null)progression.Sell(progression.Selected.id);});
            if(drop!=null)drop.onClick.AddListener(()=>{if(progression.Selected!=null)progression.flow.worldRewards.DropInventory(progression.Selected.id);});
            if(upgrade!=null)upgrade.onClick.AddListener(()=>{if(InSoul)progression.flow.bossRewards.Confirm();else if(InWell)progression.flow.economy.ConfirmUpgrade();else if(progression.Selected!=null)progression.Upgrade(progression.Selected.id);});
            if(merge!=null)merge.onClick.AddListener(()=>{if(progression.Selected!=null)progression.Merge(progression.Selected.id);});
            if(dismantle!=null)dismantle.onClick.AddListener(()=>{if(progression.Selected!=null)progression.Dismantle(progression.Selected.id);});
            previous.onClick.AddListener(()=>{page=Mathf.Max(0,page-1);Refresh();});next.onClick.AddListener(()=>{page++;Refresh();});
            refreshShop.onClick.AddListener(()=>progression.RefreshShop());openInventory.onClick.AddListener(()=>progression.flow.Show(GameplayWindow.Skills));
        }
        public void Refresh()
        {
            var p=progression;if(p==null || p.flow==null || p.flow.run.round==null)return;
            var combat=p.Combat;
            for(int i=0;i<6;i++)
            {
                var memory=p.Equipped(i);Sprite icon=i==0?p.flow.icons[0]:i==3?p.flow.icons[1]:i==4?p.catalog.identityIcon:i==5?p.flow.hud.skills.First(s=>s.skillType==5).icon.sprite:p.Icon(memory);
                string title=i==0?"手炮":i==3?"三连射":i==4?"火蜥粉末":i==5?"灵巧闪避":memory==null?"空记忆槽":p.Name(memory);
                string gems=i<4?string.Join(" / ",p.Gems(i).Select(p.Name)):i==4?"每第四次普攻爆炸":"2 次充能";
                if(i==0 || i==3 || i==4)title+=" · Lv."+p.flow.ranks[i==0?0:i==3?1:2];else if(memory!=null)title+=" · Lv."+memory.level;
                slots[i].text=MemoryProgression.SlotName(i)+(i==1?" · 1":i==2?" · 2":"")+"  "+title+"\n"+(i<4?"宝石 "+p.Gems(i).Count()+"/3\n":"")+gems;
                slotIcons[i].sprite=icon;slotIcons[i].gameObject.SetActive(icon!=null);slotButtons[i].interactable=InProvider?i==0||i==3||i==4||memory!=null:p.CanEquip(p.Selected,i);
            }
            var visible=VisibleItems;int pages=Mathf.Max(1,Mathf.CeilToInt((float)visible.Length/inventoryButtons.Length));page=Mathf.Clamp(page,0,pages-1);
            for(int i=0;i<inventoryButtons.Length;i++)
            {
                int at=page*inventoryButtons.Length+i;bool has=at<visible.Length;inventoryButtons[i].gameObject.SetActive(has);
                if(!has)continue;var item=visible[at];inventoryLabels[i].text=(item.id==p.SelectedId?"▶ ":"")+p.Caption(item)+"\n"+(item.slot<0?"背包":"已装备 "+MemoryProgression.SlotName(item.slot));inventoryIcons[i].sprite=p.Icon(item);
            }
            pageLabel.text=p.items.Count==0?"背包为空 · 清场或商店可获得记忆与宝石":"背包 "+(page+1)+" / "+pages;
            previous.interactable=page>0;next.interactable=page<pages-1;
            itemDescription.text=InProvider && ProviderBase>=0?MemoryProgression.SlotName(ProviderBase)+"  角色记忆 · Lv."+p.flow.ranks[ProviderBase==0?0:ProviderBase==3?1:2]:p.Description(p.Selected);notice.text=InSoul?"首领灵魂 · 免费强化一件已装备物品 · Esc 返回":InWell?"闪耀之井 · 请选择要强化的物品 · Esc 返回":p.Notice;
            foreach(var button in new[]{unequip,sell,drop,merge,dismantle})if(button!=null)button.gameObject.SetActive(!InProvider);
            unequip.interactable=p.Selected!=null && p.Selected.slot>=0;
            if(drop!=null)drop.interactable=p.Selected!=null && p.Selected.slot<0 && p.flow.HasStarted && p.flow.run.round.player.IsAlive;
            sell.interactable=p.Selected!=null && p.Selected.slot<0 && p.Stock().Length>0;
            sell.GetComponentInChildren<TMP_Text>().text=p.Selected==null?"出售": "出售 · "+p.SellPrice(p.Selected)+" 金币";
            shopWallet.text="金币 "+p.flow.Gold+"     白金币 "+p.PlatinumCoins+"     梦之尘 "+p.DreamDust;
            if(growthWallet!=null)growthWallet.text="梦之尘 "+p.DreamDust+(InSoul?" · 首领灵魂：记忆 +1 级，精粹 +80 品质 · 免费":InWell?" · 闪耀之井：记忆 +1 级，精粹 +50 品质":" · 升级记忆提高伤害，升级精粹增加 50 品质");
            if(upgrade!=null){upgrade.interactable=InSoul?p.flow.bossRewards.CanConfirm:InWell?p.flow.economy.CanUpgrade:p.CanEdit && p.Selected!=null && p.DreamDust>=p.UpgradeCost(p.Selected);upgrade.GetComponentInChildren<TMP_Text>().text=InSoul?"灵魂强化 · 免费":InWell?"强化 · "+(p.flow.economy.Cost==int.MaxValue?"请选择":p.flow.economy.Cost+" 梦之尘"):p.Selected==null?"升级":"升级 · "+p.UpgradeCost(p.Selected)+" 梦之尘";}
            if(merge!=null){merge.interactable=p.CanEdit && p.Selected!=null && p.Selected.slot<0 && p.MergeTarget(p.Selected)!=null;}
            if(dismantle!=null){dismantle.interactable=p.CanEdit && p.Selected!=null && p.Selected.slot<0;dismantle.GetComponentInChildren<TMP_Text>().text=p.Selected==null?"拆解":"拆解 · +"+p.DismantleValue(p.Selected)+" 梦之尘";}
            refreshShop.interactable=p.PlatinumCoins>0;refreshShop.GetComponentInChildren<TMP_Text>().text="刷新 · 1 白金币";
        }
    }
}
