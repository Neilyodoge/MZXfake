using UnityEngine;
using MZXFake.Gameplay;

namespace MZXFake.Combat
{
    public sealed class OriginalStarProjectile : MonoBehaviour
    {
        private CombatEntity owner,target;
        private MemoryDefinition definition;
        private MemoryProgression progression;
        private int level,slot;private GemCast cast;
        private Vector3 start,bend;
        private float elapsed,duration;
        public void Initialize(CombatEntity caster,CombatEntity victim,MemoryDefinition d,int l,MemoryProgression p,int s,GemCast context=null)
        {owner=caster;target=victim;definition=d;level=l;progression=p;slot=s;cast=context;start=transform.position;duration=d.startHeight/d.speed;bend=Random.insideUnitSphere*d.randomCurveMagnitude;bend.y=Mathf.Abs(bend.y);}
        private void Update()
        {
            if(definition==null)return;
            if(owner==null || !owner.IsAlive || target==null || !target.IsAlive){Destroy(gameObject);return;}
            elapsed+=Time.deltaTime;float t=Mathf.Clamp01(elapsed/duration);var end=target.transform.position+Vector3.up*.7f;
            var next=Vector3.Lerp(start,end,t)+bend*Mathf.Sin(t*Mathf.PI);var delta=next-transform.position;
            if(delta.sqrMagnitude>0 && Physics.Linecast(transform.position,next,out var hit,~0,QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<CombatEntity>()==null)
            {Complete(hit.point,false);return;}
            if(delta.sqrMagnitude>.0001f)transform.rotation=Quaternion.LookRotation(delta);
            transform.position=next;if(t>=1)Complete(end,true);
        }
        private void Complete(Vector3 point,bool hit)
        {
            if(hit)
            {
                float amount=definition.apFactor*owner.GetComponent<LacertaCombat>().abilityPower*definition.DamageMultiplier(level);
                target.Damage(amount,owner,CombatElement.Light,definition.procCoefficient,cast:cast);
                if(definition.impact!=null)CombatEffects.Spawn(definition.impact,point,Quaternion.identity,3);
            }
            if(definition.endEffect!=null)CombatEffects.Spawn(definition.endEffect,point,Quaternion.identity,3);
            Destroy(gameObject);
        }
    }
}
