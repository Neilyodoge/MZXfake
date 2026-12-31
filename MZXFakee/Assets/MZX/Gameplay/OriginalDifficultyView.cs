using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
namespace MZXFake.Gameplay
{
    public sealed class OriginalDifficultyView : MonoBehaviour
    {
        public RunDifficulty difficulty;
        public OriginalDifficultyOption[] options;
        public TMP_Text heading,description;
        public Image hudIcon;
        public TMP_Text hudName;
        private void Awake()
        {
            foreach(var option in options){var id=option.id;option.view=this;option.button.onClick.RemoveAllListeners();option.button.onClick.AddListener(()=>difficulty.Select(id));}
        }
        private void Start()=>Refresh();
        public void Describe(string id)
        {
            var d=difficulty.catalog.Find(id);if(d==null)return;
            heading.text=d.name;heading.color=d.difficultyColor;
            description.text=d.description+(d.bossKillBonusStardust>0?"\n击败英雄首领额外获得 "+d.bossKillBonusStardust+" 星尘":"");
        }
        public void Refresh()
        {
            var chosen=difficulty.Selected;
            foreach(var option in options)
            {
                var d=difficulty.catalog.Find(option.id);option.icon.sprite=d.icon;option.icon.preserveAspect=true;option.icon.transform.localScale=Vector3.one*d.iconScale;
                Color.RGBToHSV(d.difficultyColor,out var h,out _,out _);option.icon.color=Color.HSVToRGB(h,.4f,1);
                bool selected=d.id==chosen.id;option.selected.SetActive(selected);option.iconGroup.alpha=selected ? .2f : 1;
            }
            Describe(chosen.id);var current=difficulty.Active??chosen;
            if(hudIcon!=null){hudIcon.sprite=current.icon;hudIcon.color=current.difficultyColor;hudIcon.preserveAspect=true;}
            if(hudName!=null){hudName.text=current.name;hudName.color=current.difficultyColor;}
        }
    }
}
