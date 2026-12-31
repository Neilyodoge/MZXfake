using System.Collections;
using UnityEngine;
using UnityEngine.UI;
namespace MZXFake.UI
{
    public sealed class OriginalRoomTransition : MonoBehaviour
    {
        public Sprite backdrop;
        public Material glowSource,blackSource;
        public const float Duration=.5f; // Original GlobalLogicPackage / TransitionManager and FxMaterialProperty.
        private Material glow,black;
        private CanvasGroup group;
        private readonly System.Collections.Generic.List<Image> layers=new System.Collections.Generic.List<Image>();
        public float Progress {get;private set;}
        public bool Visible=>group!=null&&group.gameObject.activeSelf;
        public Canvas PresentationCanvas {get;private set;}
        private void Awake()
        {
            var obj=new GameObject("Original Room Transition",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(CanvasGroup));obj.transform.SetParent(null,false);
            var fullRect=obj.GetComponent<RectTransform>();fullRect.anchorMin=Vector2.zero;fullRect.anchorMax=Vector2.one;fullRect.offsetMin=fullRect.offsetMax=Vector2.zero;
            PresentationCanvas=obj.GetComponent<Canvas>();PresentationCanvas.renderMode=RenderMode.ScreenSpaceOverlay;PresentationCanvas.sortingOrder=500;
            var scaler=obj.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            group=obj.GetComponent<CanvasGroup>();group.blocksRaycasts=false;group.interactable=false;
            glow=Layer(obj.transform,"Backdrop - Glow",glowSource,Color.white);
            black=Layer(obj.transform,"Backdrop - Black",blackSource,new Color(.16470589f,.18431373f,.29803923f,1));
            obj.SetActive(false);
        }
        private Material Layer(Transform parent,string name,Material source,Color color)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));obj.transform.SetParent(parent,false);
            var rect=obj.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            var image=obj.GetComponent<Image>();image.sprite=backdrop;image.color=color;image.raycastTarget=false;
            var material=new Material(source){name=source.name+" (Room transition)"};image.material=material;
            // Original standalone transition texture uses its clamp sampler after the original UV offset.
            obj.AddComponent<MZXFake.Rendering.OriginalUIAtlasBounds>().preserveFullTextureWrap=true;layers.Add(image);
            material.SetFloat("_MZXUI_ALPHAROUND",1);material.SetFloat("_MZXUITestTime",-1);return material;
        }
        public IEnumerator Cover(bool cover)
        {
            group.transform.SetAsLastSibling();group.gameObject.SetActive(true);
            float from=Progress,target=cover?1:0,elapsed=0;
            while(elapsed<Duration)
            {
                elapsed+=Time.unscaledDeltaTime;Progress=Mathf.Lerp(from,target,Mathf.Clamp01(elapsed/Duration));
                // Original linear valueCurve: _AlphaRoundThreshold goes from 1 to 0.
                glow.SetFloat("_AlphaRoundThreshold",1-Progress);black.SetFloat("_AlphaRoundThreshold",1-Progress);
                foreach(var image in layers)image.SetMaterialDirty();
                yield return null;
            }
            Progress=target;if(!cover)group.gameObject.SetActive(false);
        }
        public void Cancel(){Progress=0;if(group!=null)group.gameObject.SetActive(false);}
        private void OnDestroy(){if(group!=null)Destroy(group.gameObject);if(glow!=null)Destroy(glow);if(black!=null)Destroy(black);}
    }
}



