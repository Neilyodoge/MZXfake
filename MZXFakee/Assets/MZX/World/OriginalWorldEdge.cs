using UnityEngine;

namespace MZXFake.World
{
    public sealed class OriginalWorldEdge : MonoBehaviour
    {
        public OriginalMapLine lineRenderer;
        public Material matNormal,matHover,matAdjacentCanMove,matAdjacentCantMove,matTravel;
        private OriginalWorldNode a,b;
        private OriginalWorldMap map;
        public void Setup(OriginalWorldNode a,OriginalWorldNode b,OriginalWorldMap map)
        {
            this.a=a;this.b=b;this.map=map;
            var rect=(RectTransform)transform;rect.anchorMin=rect.anchorMax=Vector2.zero;rect.anchoredPosition=Vector2.zero;
            transform.SetSiblingIndex(0);lineRenderer.raycastTarget=false;
        }
        private void LateUpdate()
        {
            if(a==null || b==null)return;
            lineRenderer.SetPoints(transform.InverseTransformPoint(a.transform.position),transform.InverseTransformPoint(b.transform.position));
            bool adjacent=map.run.Session.CurrentNode==a.Index || map.run.Session.CurrentNode==b.Index;
            bool available=map.run.CanTravel(a.Index)||map.run.CanTravel(b.Index);
            lineRenderer.material=adjacent?(available?matAdjacentCanMove:matAdjacentCantMove):matNormal;
        }
    }
}
