using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace MZXFake.Gameplay
{
    public sealed class OriginalDifficultyOption : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISelectHandler
    {
        public OriginalDifficultyView view;
        public string id;
        public Image icon;
        public CanvasGroup iconGroup;
        public GameObject selected;
        public Button button;
        public void OnPointerEnter(PointerEventData e)=>view.Describe(id);
        public void OnPointerExit(PointerEventData e)=>view.Describe(view.difficulty.selectedId);
        public void OnSelect(BaseEventData e)=>view.Describe(id);
    }
}
