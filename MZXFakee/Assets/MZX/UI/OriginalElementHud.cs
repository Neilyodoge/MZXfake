using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MZXFake.Combat;

namespace MZXFake.UI
{
    public sealed class OriginalElementHud : MonoBehaviour
    {
        public Image fireIcon,darkIcon,coldIcon,lightIcon;
        public TMP_Text fireText,darkText,coldText,lightText;
        private OriginalWorldHealthBar bar;
        private void Awake(){bar=GetComponent<OriginalWorldHealthBar>();}
        public void RefreshNow()
        {
            var state=bar==null || bar.target==null?null:bar.target.Elements;
            int fire=state?.FireStacks??0,dark=state?.DarkStacks??0;
            fireIcon.gameObject.SetActive(fire>0);fireText.gameObject.SetActive(fire>0);
            darkIcon.gameObject.SetActive(dark>0);darkText.gameObject.SetActive(dark>0);
            int cold=state?.ColdStacks??0,light=state?.LightStacks??0;
            if(coldIcon!=null){coldIcon.gameObject.SetActive(cold>0);coldText.gameObject.SetActive(cold>0);if(cold>0)coldText.text=cold.ToString();}
            if(lightIcon!=null){lightIcon.gameObject.SetActive(light>0);lightText.gameObject.SetActive(light>0);if(light>0)lightText.text=light.ToString();}
            if(fire>0)fireText.text=fire.ToString();if(dark>0)darkText.text=dark.ToString();
        }
        private void LateUpdate(){RefreshNow();}
    }
}
