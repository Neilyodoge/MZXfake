using System.Linq;
using UnityEngine;
using MZXFake.Combat;

namespace MZXFake.Rendering
{
    public sealed class OriginalEntityRendering : MonoBehaviour
    {
        private CombatEntity entity;
        private ElementalState elements;
        private Renderer[] renderers=System.Array.Empty<Renderer>();
        private bool[] initialEnabled=System.Array.Empty<bool>();
        private MaterialPropertyBlock block;
        private float fire,cold,light,dark,deathAt;
        private bool dying;
        public float Dissolve {get;private set;}
        public GameObject DeathEffect {get;private set;}
        public float DeathVisualLifetime => Mathf.Max(3,(entity?.visuals?.art?.deathDelay??0)+(entity?.visuals?.art?.deathDuration??0)+.25f);
        private void Awake()
        {
            entity=GetComponent<CombatEntity>();block=new MaterialPropertyBlock();
            if(entity!=null)entity.Died+=OnDeath;
        }
        private void Start(){RefreshRenderers();Apply();}
        public void RefreshRenderers()
        {
            // Body materials receive status and dissolve; detached/attached FX
            // retain their own visibility and property blocks.
            renderers=GetComponentsInChildren<Renderer>(true).Where(r=>!(r is ParticleSystemRenderer)&&r.sharedMaterials.Any(m=>m!=null&&m.HasProperty("_DissolveStrength")&&m.HasProperty("_FireStrength"))).ToArray();
            initialEnabled=renderers.Select(r=>r.enabled).ToArray();
        }
        private void OnDeath(CombatEntity dead)
        {
            var art=entity.visuals?.art;if(art==null)return;
            dying=true;deathAt=Time.time;Dissolve=0;
            if(art.deathBehavior==1)foreach(var renderer in renderers)if(renderer!=null)renderer.enabled=false;
            if(art.deathEffect!=null){
                DeathEffect=Instantiate(art.deathEffect,transform.position,transform.rotation);
                MZXFake.Gameplay.OriginalLootVisual.Play(DeathEffect);
                Destroy(DeathEffect,8);
            }
            Apply();
        }
        public void ResetVisuals()
        {
            dying=false;Dissolve=fire=cold=light=dark=0;
            for(int i=0;i<renderers.Length;i++)if(renderers[i]!=null)renderers[i].enabled=initialEnabled[i];
            if(DeathEffect!=null){DeathEffect.SetActive(false);Destroy(DeathEffect);DeathEffect=null;}
            Apply();
        }
        private void LateUpdate()
        {
            if(entity==null)return;
            if(entity.IsAlive){
                if(elements==null)elements=GetComponent<ElementalState>();
                bool boss=entity.elementalKind==ElementalVictimKind.Boss;float strength=boss?.4f:1;
                fire=Mathf.MoveTowards(fire,elements!=null&&elements.FireStacks>0?(boss?.4f:.8f):0,8*Time.deltaTime);
                cold=Mathf.MoveTowards(cold,elements!=null&&elements.ColdStacks>0?strength:0,8*Time.deltaTime);
                dark=Mathf.MoveTowards(dark,(elements?.DarkStacks??0)*strength,8*Time.deltaTime);
                light=Mathf.MoveTowards(light,(elements?.LightStacks??0)*strength,8*Time.deltaTime);
            }
            var art=entity.visuals?.art;
            if(dying&&art!=null&&art.deathBehavior==2)
                Dissolve=Mathf.Clamp01((Time.time-deathAt-art.deathDelay)/Mathf.Max(.001f,art.deathDuration));
            Apply();
        }
        private void Apply()
        {
            if(block==null)return;
            var art=entity?.visuals?.art;
            foreach(var renderer in renderers){
                if(renderer==null)continue;
                renderer.GetPropertyBlock(block);
                block.SetFloat("_FireStrength",fire);block.SetFloat("_ColdStrength",cold);
                block.SetFloat("_VoidStrength",dark);block.SetFloat("_LightStrength",light);
                block.SetFloat("_DissolveStrength",Dissolve);
                block.SetColor("_CMDissolveColor",art!=null&&art.goldDissolve?new Color(1,.8f,.3f):new Color(.4f,.85f,1));
                renderer.SetPropertyBlock(block);block.Clear();
            }
        }
        private void OnDestroy(){if(entity!=null)entity.Died-=OnDeath;if(DeathEffect!=null)Destroy(DeathEffect);}
    }
}
