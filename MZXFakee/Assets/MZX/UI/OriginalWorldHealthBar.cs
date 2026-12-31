using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MZXFake.Combat;

namespace MZXFake.UI
{
    public sealed class OriginalWorldHealthBar : MonoBehaviour
    {
        public CombatEntity target;
        public Camera view;
        public Image fill, delta,shieldFill,upDelta;
        public TMP_Text nameText;
        public CanvasGroup visibility;
        public Vector3 offset = new Vector3(0,2.2f,0);
        public bool Bound => target != null && view != null && fill != null;
        private float displayed = 1f,downVelocity,upVelocity,shownHealth;
        private CombatEntity previousTarget;
        private uint previousLifeRevision;
        private void Awake(){shieldFill=transform.Find("Bar (Health)/Shield")?.GetComponent<Image>();upDelta=transform.Find("Bar (Health)/UpDelta")?.GetComponent<Image>();}
        public void RefreshNow()
        {
            if (!Bound) return;
            Vector3 screen = view.WorldToScreenPoint(target.transform.position + offset);
            if (visibility != null) visibility.alpha = target.gameObject.activeInHierarchy && target.IsAlive && screen.z > 0f ? 1f : 0f;
            var parent = transform.parent as RectTransform;
            if (parent != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,screen,null,out Vector2 point))
                ((RectTransform)transform).anchoredPosition = point;
            float max=OriginalBarValue.Maximum(target.Health,target.Shield,target.maxHealth);
            float ratio=Mathf.Clamp01(target.Health/max);
            if(previousTarget!=target || previousLifeRevision!=target.LifeRevision)
            {previousTarget=target;previousLifeRevision=target.LifeRevision;displayed=shownHealth=ratio;downVelocity=upVelocity=0;}
            shownHealth=ratio<shownHealth?ratio:Mathf.SmoothDamp(shownHealth,ratio,ref upVelocity,.2f,float.PositiveInfinity,Time.unscaledDeltaTime);
            OriginalBarValue.Fill(fill,shownHealth);
            if(shieldFill!=null){shieldFill.gameObject.SetActive(target.Shield>.01f);OriginalBarValue.Delta(shieldFill,target.Shield>.01f?(target.Health+target.Shield)/max:0);}
            if(upDelta!=null){upDelta.gameObject.SetActive(true);OriginalBarValue.Delta(upDelta,ratio);}
            displayed=Mathf.Max(shownHealth,Mathf.SmoothDamp(displayed,shownHealth,ref downVelocity,.2f,float.PositiveInfinity,Time.unscaledDeltaTime));
            OriginalBarValue.Delta(delta,displayed);
        }
        private void LateUpdate() => RefreshNow();
    }
}
