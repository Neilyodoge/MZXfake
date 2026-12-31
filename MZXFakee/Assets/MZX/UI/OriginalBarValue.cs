using UnityEngine;
using UnityEngine.UI;
namespace MZXFake.UI
{
    public static class OriginalBarValue
    {
        public static float Maximum(float health,float shield,float max)=>Mathf.Max(1,Mathf.Max(health+shield,max));
        public static void Fill(Image image,float value)
        {if(image==null)return;image.type=Image.Type.Filled;image.fillMethod=Image.FillMethod.Horizontal;image.fillOrigin=0;image.transform.localScale=Vector3.one;image.fillAmount=Mathf.Clamp01(value);}
        // UI_GenericBar always scales the delta images and anchors their left edge.
        public static void Delta(Image image,float value)
        {if(image==null)return;image.fillAmount=1;image.transform.localScale=new Vector3(Mathf.Clamp01(value),1,1);}
    }
}
