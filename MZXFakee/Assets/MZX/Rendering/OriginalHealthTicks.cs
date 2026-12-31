using UnityEngine;
using UnityEngine.UI;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.Rendering
{
    [DisallowMultipleComponent]
    public sealed class OriginalHealthTicks : MonoBehaviour
    {
        private Image image;
        private Material original, instance;
        private OriginalWorldHealthBar worldBar;
        private OriginalCombatHud hud;
        private float lastMaximum=-1;
        public CombatEntity Entity => worldBar!=null&&worldBar.target!=null?worldBar.target:hud!=null?hud.player:null;
        public Material MaterialInstance => instance;
        private void Awake()
        {
            image=GetComponent<Image>();
            if(image==null||image.material==null||image.material.shader.name!="UI/TickedBar"){enabled=false;return;}
            original=image.material;instance=new Material(original){name=original.name+" (Entity health ticks)"};image.material=instance;
            worldBar=GetComponentInParent<OriginalWorldHealthBar>(true);hud=GetComponentInParent<OriginalCombatHud>(true);
        }
        private void LateUpdate()
        {
            var entity=Entity;if(entity==null||instance==null)return;
            float maximum=Mathf.Max(0,Mathf.Max(entity.maxHealth,entity.Health+entity.Shield));if(Mathf.Approximately(maximum,lastMaximum))return;lastMaximum=maximum;
            // Original UI_TickedBar.SetMaxValue: 500/50 intervals and a limit of forty major ticks.
            int large=500,small=50,majorCount=(int)maximum/large;float largeWidth=1;
            bool showSmall=(int)maximum/small-majorCount<=40;
            while(majorCount>40){majorCount/=10;large*=10;largeWidth+=1;}
            instance.SetColor("_TickColor",Color.black);instance.SetFloat("_MaxValue",maximum);instance.SetFloat("_BigTickSepValue",large);
            instance.SetFloat("_SmallTickSepValue",showSmall?small:0);instance.SetFloat("_BigTickPixelWidth",largeWidth);instance.SetFloat("_SmallTickPixelWidth",1);
        }
        private void OnDestroy()
        {
            if(image!=null&&image.material==instance)image.material=original;
            if(instance!=null)Destroy(instance);
        }
    }
}
