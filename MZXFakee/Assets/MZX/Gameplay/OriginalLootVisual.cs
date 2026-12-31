using UnityEngine;

namespace MZXFake.Gameplay
{
    public sealed class OriginalLootVisual : MonoBehaviour
    {
        public MeshRenderer iconQuad;
        public GameObject prepare,appear,loop;
        public float prepareDuration;
        private bool gem,prepared,appeared;
        private float spawnAt,readyAt;
        private Vector3 originalPosition;
        private Material material;
        public void Configure(Sprite icon,bool isGem,float spawn,float ready)
        {
            gem=isGem;spawnAt=spawn;readyAt=ready;originalPosition=iconQuad.transform.localPosition;
            material=new Material(iconQuad.sharedMaterial);
            if(material.HasProperty("_MainTex"))material.SetTexture("_MainTex",icon.texture);
            if(material.HasProperty("_BaseMap"))material.SetTexture("_BaseMap",icon.texture);
            iconQuad.sharedMaterial=material;prepare.SetActive(false);appear.SetActive(false);loop.SetActive(false);
            // Revisiting restores the loop without replaying an already completed spawn.
            if(Time.time>=readyAt){prepared=appeared=true;Play(loop);}
        }
        public static void Play(GameObject effect)
        {
            if(effect==null)return;effect.SetActive(true);
            foreach(var p in effect.GetComponentsInChildren<ParticleSystem>(true))
            {p.gameObject.SetActive(true);p.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);p.Play(false);}
            foreach(var a in effect.GetComponentsInChildren<AudioSource>(true))if(AudioListener.volume>0)a.Play();
        }
        private void Update()
        {
            if(!prepared && Time.time>=spawnAt){prepared=true;Play(prepare);}
            if(!appeared && Time.time>=readyAt){appeared=true;prepare.SetActive(false);Play(appear);Play(loop);}
            if(!appeared)return;
            float elapsed=Time.time-readyAt;
            if(!gem)iconQuad.transform.localPosition=Vector3.up*(2+Mathf.Sin(elapsed*2)*.125f);
            else iconQuad.transform.localPosition=new Vector3(originalPosition.x,Mathf.Lerp(2,originalPosition.y,OutBounce(Mathf.Clamp01(elapsed/.8f))),originalPosition.z);
        }
        private void LateUpdate()
        {
            if(appeared && Camera.main!=null)
                iconQuad.transform.rotation=Quaternion.LookRotation(iconQuad.transform.position-Camera.main.transform.position,Camera.main.transform.up);
        }
        private static float OutBounce(float t)
        {
            const float n=7.5625f,d=2.75f;
            if(t<1/d)return n*t*t;
            if(t<2/d){t-=1.5f/d;return n*t*t+.75f;}
            if(t<2.5f/d){t-=2.25f/d;return n*t*t+.9375f;}
            t-=2.625f/d;return n*t*t+.984375f;
        }
        private void OnDestroy(){if(material!=null)Destroy(material);}
    }
}
