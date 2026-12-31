using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MZXFake.Gameplay
{
    public sealed class OriginalSettingsController : MonoBehaviour
    {
        public GameplayFlow flow;
        public Slider masterVolume,uiScale;
        public TMP_Dropdown frameLimit;
        public GameObject[] sections;
        public Button[] categories;
        public Button apply,undo,reset,back;
        private float savedVolume,savedScale;
        private int savedFps;
        private bool Testing=>Environment.GetCommandLineArgs().Any(a=>a.StartsWith("--mzx-"));
        private void Awake()
        {
            savedVolume=PlayerPrefs.GetFloat("MZX.MasterVolume",.7f);savedScale=PlayerPrefs.GetFloat("MZX.UIScale",1);savedFps=PlayerPrefs.GetInt("MZX.FrameLimit",60);
            masterVolume.minValue=0;masterVolume.maxValue=1;uiScale.minValue=.75f;uiScale.maxValue=1.25f;
            frameLimit.ClearOptions();frameLimit.AddOptions(new System.Collections.Generic.List<string>{"30","60","120","无限制"});
            Undo();for(int i=0;i<categories.Length;i++){int n=i;categories[i].onClick.AddListener(()=>Category(n));}
            masterVolume.onValueChanged.AddListener(v=>{if(!Testing)AudioListener.volume=v;});
            uiScale.onValueChanged.AddListener(v=>flow.hud.GetComponent<CanvasScaler>().referenceResolution=new Vector2(1920,1080)/v);
            apply.onClick.AddListener(Apply);undo.onClick.AddListener(Undo);reset.onClick.AddListener(()=>{masterVolume.value=.7f;uiScale.value=1;frameLimit.value=1;});back.onClick.AddListener(flow.Back);Category(0);
        }
        public void Category(int index){for(int i=0;i<sections.Length;i++)sections[i].SetActive(i==index);}
        public void Apply()
        {
            savedVolume=masterVolume.value;savedScale=uiScale.value;savedFps=new[]{30,60,120,-1}[frameLimit.value];
            if(!Testing){PlayerPrefs.SetFloat("MZX.MasterVolume",savedVolume);PlayerPrefs.SetFloat("MZX.UIScale",savedScale);PlayerPrefs.SetInt("MZX.FrameLimit",savedFps);PlayerPrefs.Save();}
            if(!Testing)AudioListener.volume=savedVolume;Application.targetFrameRate=savedFps;
        }
        public void Undo(){masterVolume.value=savedVolume;uiScale.value=savedScale;frameLimit.value=savedFps==30?0:savedFps==120?2:savedFps==-1?3:1;}
        private void LateUpdate()
        {
            var volumeText=masterVolume.GetComponentInChildren<TMP_Text>();if(volumeText!=null)volumeText.text=Mathf.RoundToInt(masterVolume.value*100)+"%";
            var scaleText=uiScale.GetComponentInChildren<TMP_Text>();if(scaleText!=null)scaleText.text=Mathf.RoundToInt(uiScale.value*100)+"%";
        }
    }
}
