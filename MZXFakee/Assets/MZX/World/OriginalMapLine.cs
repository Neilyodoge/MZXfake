using UnityEngine;
using UnityEngine.UI;

namespace MZXFake.World
{
    // The original edge has a single two-point line and an original textured sprite.
    public sealed class OriginalMapLine : MaskableGraphic
    {
        [SerializeField] private Sprite m_Sprite;
        [SerializeField] private Vector2[] m_points;
        public float lineThickness=30;
        public override Texture mainTexture => m_Sprite!=null?m_Sprite.texture:base.mainTexture;
        public Sprite OriginalSprite => m_Sprite;
        public void SetPoints(Vector2 a,Vector2 b)
        {
            if(m_points!=null && m_points.Length==2 && m_points[0]==a && m_points[1]==b)return;
            m_points=new[]{a,b};SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();if(m_points==null || m_points.Length<2 || m_Sprite==null)return;
            var a=m_points[0];var b=m_points[1];var dir=b-a;
            if(dir.sqrMagnitude<.00001f)return;
            var side=new Vector2(-dir.y,dir.x).normalized*lineThickness*.5f;
            Vector4 uv=UnityEngine.Sprites.DataUtility.GetOuterUV(m_Sprite);
            vh.AddVert(a-side,color,new Vector2(uv.x,uv.y));vh.AddVert(a+side,color,new Vector2(uv.x,uv.w));
            vh.AddVert(b+side,color,new Vector2(uv.z,uv.w));vh.AddVert(b-side,color,new Vector2(uv.z,uv.y));
            vh.AddTriangle(0,1,2);vh.AddTriangle(2,3,0);
        }
    }
}
