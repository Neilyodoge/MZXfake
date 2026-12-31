using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MZXFake.Gameplay;

namespace MZXFake.Combat
{
    // Scoped translation of Se_C_IceBlock. Imported source prefabs remain untouched.
    public sealed class OriginalIceShield : MonoBehaviour
    {
        private sealed class Entry
        {
            public CombatEntity owner;
            public MemoryDefinition definition;
            public MemoryProgression progression;
            public GemCast cast;
            public int level,slot;
            public float amount,expires;
            public GameObject effect;
        }
        private readonly List<Entry> entries=new List<Entry>();
        public float Amount {get {float total=0;foreach(var e in entries)total+=e.amount;return total;}}
        public int Count=>entries.Count;
        public int Explosions {get;private set;}
        public int LastHitCount {get;private set;}
        public void Apply(CombatEntity owner,MemoryDefinition definition,int level,MemoryProgression progression,int slot,GemCast cast=null)
        {
            if(entries.Count>=5)End(entries[0],true);
            var combat=owner.GetComponent<LacertaCombat>();
            var e=new Entry{owner=owner,definition=definition,level=level,progression=progression,slot=slot,cast=cast,amount=definition.shieldFactor*combat.abilityPower*(1+.25f*definition.shieldScaling*Mathf.Max(0,level-1)),expires=Time.time+definition.duration};
            if(definition.startEffect!=null){e.effect=Instantiate(definition.startEffect,transform);e.effect.transform.localPosition=Vector3.zero;e.effect.SetActive(true);}
            entries.Add(e);owner.NotifyShield(e.amount,cast);
        }
        public float Absorb(float damage,float multiplier=1)
        {
            foreach(var e in entries.ToArray())
            {
                multiplier=Mathf.Max(.0001f,multiplier);float blocked=Mathf.Min(damage*multiplier,e.amount);e.amount-=blocked;damage-=blocked/multiplier;
                if(e.amount<.001f)End(e,true);
                if(damage<=0)break;
            }
            return damage;
        }
        private void End(Entry e,bool explode)
        {
            if(!entries.Remove(e))return;
            if(e.effect!=null){e.effect.SetActive(false);Destroy(e.effect);}
            e.progression?.UnlockCooldown(e.slot);
            if(explode && e.owner!=null && e.owner.IsAlive && isActiveAndEnabled)StartCoroutine(Explode(e));
        }
        private IEnumerator Explode(Entry e)
        {
            // Shield callbacks run inside a damage dispatch; finish that dispatch first.
            yield return null;
            if(e.owner==null || !e.owner.IsAlive)yield break;
            Explosions++;int hits=0;LastHitCount=0;var d=e.definition;var combat=e.owner.GetComponent<LacertaCombat>();
            if(d.endEffect!=null)CombatEffects.Spawn(d.endEffect,transform.position,Quaternion.identity,3);
            float damage=d.apFactor*combat.abilityPower*d.DamageMultiplier(e.level);
            foreach(var target in new List<CombatEntity>(CombatEntity.Active))
            {
                if(target==null || !target.IsAlive || target.faction==e.owner.faction)continue;
                Vector3 delta=target.transform.position-transform.position;delta.y=0;
                if(delta.magnitude>d.range+(target.GetComponent<CharacterController>()?.radius??0))continue;
                hits++;LastHitCount=hits;
                target.Damage(damage,e.owner,CombatElement.Cold,cast:e.cast);
                target.Knockback(delta.normalized,d.knockbackDistance,d.knockbackDuration);
                if(d.impact!=null)CombatEffects.Spawn(d.impact,target.transform.position+Vector3.up*.7f,Quaternion.identity,3);
            }
            yield return null;
            if(e.owner!=null && e.owner.IsAlive)e.owner.Heal(d.healFactor*combat.abilityPower*(1+.25f*d.healScaling*Mathf.Max(0,e.level-1))*hits,e.cast);
        }
        private void Update(){foreach(var e in entries.ToArray())if(Time.time>=e.expires)End(e,true);}
        public void Clear(){StopAllCoroutines();foreach(var e in entries.ToArray())End(e,false);}
        private void OnDisable(){Clear();}
    }
}
