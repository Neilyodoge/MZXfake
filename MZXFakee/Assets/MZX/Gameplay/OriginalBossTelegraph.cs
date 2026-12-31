using UnityEngine;
namespace MZXFake.Gameplay
{
    public sealed class OriginalBossBoxTelegraph : MonoBehaviour
    {
        public float duration=1,width,height;
        public int animateX,animateY;
        public SpriteRenderer[] whites,reds,outers,inners;
        public float Value {get;private set;}
        private float age;
        private bool complete;
        private MaterialPropertyBlock block;
        private void OnEnable(){age=0;Value=0;complete=false;SetVisible(false);}
        private void OnDisable(){SetVisible(false);}
        private void SetVisible(bool visible)
        {foreach(var r in whites??System.Array.Empty<SpriteRenderer>())if(r!=null)r.gameObject.SetActive(visible);foreach(var r in reds??System.Array.Empty<SpriteRenderer>())if(r!=null)r.gameObject.SetActive(visible);}
        private void Update()
        {
            if(Time.deltaTime<=0||complete)return;age+=Time.deltaTime;Value=Mathf.Clamp01(age/Mathf.Max(.001f,duration));
            if(Value>=1){complete=true;Value=0;SetVisible(false);return;}SetVisible(true);
            float t=Mathf.Clamp01(Value*1.5f),outer=t>=1?1:1-Mathf.Pow(2,-10*t);
            t=Mathf.Clamp01(Value*1.3f-.3f);float inner=1-(1-t)*(1-t);
            Resize(outers,outer);Resize(inners,inner);
            foreach(var r in reds)Alpha(r,.125f+.15f*Mathf.Clamp01(Value*3)+Value*.2f);
            foreach(var r in whites)Alpha(r,Value*.35f);
        }
        private void Alpha(SpriteRenderer r,float value){if(r==null)return;if(block==null)block=new MaterialPropertyBlock();r.GetPropertyBlock(block);block.SetFloat("_Alpha",value);r.SetPropertyBlock(block);block.Clear();}
        private void Resize(SpriteRenderer[] renderers,float value)
        {
            var size=new Vector2(width,height)/Mathf.Max(.0001f,transform.localScale.x);if(animateX!=0)size.x*=value;if(animateY!=0)size.y*=value;
            foreach(var r in renderers)
            {
                if(r==null)continue;r.size=size;
                if(animateX==2||animateX==3)r.transform.localPosition=new Vector3((animateX==2?-1:1)*width*.5f*(1-value)/r.transform.lossyScale.x*r.transform.localScale.x,.1f,0);
                if(animateY==2||animateY==3)r.transform.localPosition=new Vector3(0,.1f,(animateY==2?-1:1)*height*.5f*(1-value)/r.transform.lossyScale.z*r.transform.localScale.x);
            }
        }
    }
    public sealed class OriginalBossCastTelegraph : MonoBehaviour
    {
        public int position=2,offset,rotation=3;
        public bool adjustSimulationSpeed;
        public Vector3 initialPosition;
        public Quaternion initialRotation=Quaternion.identity;
        private Transform caster;
        private Quaternion castRotation;
        public void Setup(Transform entity,Quaternion direction,float duration)
        {
            caster=entity;castRotation=direction;
            if(duration>0 && adjustSimulationSpeed)
            {foreach(var p in GetComponentsInChildren<ParticleSystem>(true)){var main=p.main;main.simulationSpeed=1/duration;}foreach(var box in GetComponentsInChildren<OriginalBossBoxTelegraph>(true))box.duration=duration;}
            Apply();
        }
        private void LateUpdate(){if(Time.deltaTime>0)Apply();}
        private void Apply()
        {
            if(caster==null)return;
            if(position==0)transform.position=caster.position+(offset==0?initialPosition:castRotation*initialPosition);
            if(rotation==0)transform.rotation=Quaternion.identity;
            else if(rotation==1)transform.rotation=initialRotation;
            else if(rotation==2)transform.rotation=castRotation*initialRotation;
        }
    }
}

