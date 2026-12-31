using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MZXFake.World
{
    public sealed class OriginalWorldNode : MonoBehaviour
    {
        [Serializable] public sealed class IconSettings { public GameObject gobj; public Sprite[] sprites; }
        public bool isMiniMapVariant;
        public Button button;
        public GameObject youAreHereObject,selectedObject,canTraverseObject,gamepadHoverObject,omenOfPainObject,hunterStart;
        public GameObject[] hunterLevelObjects;
        public IconSettings visitedObject,unexplored,normal,merchant,quest,exitBoss;
        public Image[] changedMaterialImages,modifierDots;
        public Material matVisited,matVisitedHover,matNotVisited,matNotVisitedHover;
        public TMP_Text debugText;
        public int Index { get; private set; }
        private OriginalWorldMap map;
        public void Setup(int index,OriginalWorldMap parent)
        {
            Index=index;map=parent;
            var data=map.run.Session.Layout.nodes[index];
            var rect=(RectTransform)transform;
            var anchor=new Vector2(-.06f,-.06f)+new Vector2(data.position.x/240f,data.position.y/120f)*1.12f;
            rect.anchorMin=rect.anchorMax=anchor;rect.anchoredPosition=Vector2.zero;rect.localScale=Vector3.one;
            button.onClick.RemoveAllListeners();button.onClick.AddListener(()=>map.run.RequestTravel(Index));
            Set(gamepadHoverObject,false);Set(selectedObject,false);Set(omenOfPainObject,false);
            if(debugText!=null)debugText.gameObject.SetActive(false);
            if(modifierDots!=null)foreach(var dot in modifierDots)if(dot!=null)dot.gameObject.SetActive(false);
            if(hunterLevelObjects!=null)foreach(var obj in hunterLevelObjects)Set(obj,false);
            Set(hunterStart,index==map.run.Session.Layout.hunterStartNode);
            bool unknown=data.status==WorldNodeStatus.Unexplored;
            if(!unknown && map.run.flow?.economy!=null && map.run.flow.economy.IsWellNode(index) && modifierDots!=null && modifierDots.Length>0 && modifierDots[0]!=null){var dot=modifierDots[0];dot.sprite=map.run.flow.economy.catalog.wellMapIcon;dot.color=Color.white;dot.gameObject.SetActive(true);}
            Icon(unexplored,unknown);Icon(normal,!unknown && (data.type==WorldNodeType.Start || data.type==WorldNodeType.Combat || data.type==WorldNodeType.Event));
            Icon(merchant,!unknown && data.type==WorldNodeType.Merchant);Icon(quest,!unknown && data.type==WorldNodeType.Quest);
            Icon(exitBoss,!unknown && data.type==WorldNodeType.ExitBoss);
            Icon(visitedObject,index!=map.run.Session.CurrentNode && data.status==WorldNodeStatus.HasVisited);
            Set(youAreHereObject,index==map.run.Session.CurrentNode);
            // The original uses its own raycast graphic; the active original icon supplies that hit area here.
            foreach(var image in GetComponentsInChildren<Image>())image.raycastTarget=true;
            if(changedMaterialImages!=null)foreach(var image in changedMaterialImages)
                if(image!=null)image.material=data.status==WorldNodeStatus.HasVisited?matVisited:matNotVisited;
            var group=GetComponent<CanvasGroup>();if(group!=null){group.alpha=1;group.interactable=true;group.blocksRaycasts=true;}
            Refresh();
        }
        public void Refresh()
        {
            bool available=map!=null && map.run.CanTravel(Index);
            if(button!=null)button.interactable=available;
            Set(canTraverseObject,available);
        }
        private void Icon(IconSettings icon,bool active)
        {
            if(icon==null || icon.gobj==null)return;
            icon.gobj.SetActive(active);
            if(active && icon.sprites!=null && icon.sprites.Length>0)
            {var image=icon.gobj.GetComponent<Image>();if(image!=null)image.sprite=icon.sprites[Index%icon.sprites.Length];}
        }
        private static void Set(GameObject obj,bool active){if(obj!=null)obj.SetActive(active);}
    }
}
