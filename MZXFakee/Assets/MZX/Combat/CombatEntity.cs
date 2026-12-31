using System;
using UnityEngine;

namespace MZXFake.Combat
{
    public sealed class CombatEntity : MonoBehaviour
    {
        public static readonly System.Collections.Generic.HashSet<CombatEntity> Active = new System.Collections.Generic.HashSet<CombatEntity>();
        public int faction;
        public float maxHealth = 220f;
        public CombatAnimation visuals;
        public float Health { get; private set; }
        public uint LifeRevision { get; private set; } = 1;
        public bool IsAlive => Health > 0f;
        public float invulnerableUntil;
        public ElementalCatalog elementalCatalog;
        public ElementalVictimKind elementalKind;
        public float fireEffectAmp,darkEffectAmp,coldEffectAmp,lightEffectAmp,tenacity;
        public bool crowdControlImmune;
        public float MovementMultiplier=>(Elements?.MovementMultiplier??1)*Mathf.Max(0,1+((GemEffects?.Speed??0)-(GetComponent<OriginalHysteria>()?.Active==true?50:0))*.01f)*(GetComponent<GemAllyBuff>()?.Multiplier??1);
        public float AttackMultiplier=>(Elements?.AttackMultiplier??1)*(1+(GemEffects?.Haste??0)*.01f)*(GetComponent<GemAllyBuff>()?.Multiplier??1);
        public float ElementAmp(CombatElement e)=>e==CombatElement.Fire?fireEffectAmp+(GemEffects?.FireAmplification??0):e==CombatElement.Dark?darkEffectAmp:e==CombatElement.Cold?coldEffectAmp:e==CombatElement.Light?lightEffectAmp:0;
        public float Shield=>(GetComponent<OriginalIceShield>()?.Amount??0)+(GetComponent<GemBarrier>()?.Amount??0);
        public float armor;
        public MZXFake.Gameplay.GemRuntime GemEffects=>GetComponent<LacertaCombat>()?.progression?.gemRuntime;
        public ElementalState Elements=>GetComponent<ElementalState>();
        public float LastDamageAmount {get;private set;}
        public CombatElement LastDamageElement {get;private set;}
        public bool LastDamageCritical {get;private set;}
        public float LastElementalDamageAmount {get;private set;}
        public CombatElement LastElementalDamageElement {get;private set;}
        public bool LastElementalDamageCritical {get;private set;}
        public float KnockedUntil { get; private set; }
        public float StunnedUntil {get;private set;}
        public float unstoppableUntil;
        public bool IsStunned=>IsAlive && Time.time<StunnedUntil;
        public bool isSummon,isResource;
        internal void RestoreResourceHealth(float value){if(isResource)Health=Mathf.Clamp(value,0,maxHealth);}
        public bool ApplyStun(float duration)
        {
            if(!IsAlive || Time.time<invulnerableUntil || crowdControlImmune || Time.time<unstoppableUntil)return false;
            StunnedUntil=Mathf.Max(StunnedUntil,Time.time+duration*(1-Mathf.Clamp01(tenacity/100)));return IsStunned;
        }
        public void ClearControl(){StunnedUntil=unstoppableUntil=0;visuals?.SetSuspended(false);}
        private void Update(){visuals?.SetSuspended(IsStunned);}
        public event Action<CombatEntity> Died;
        public event Action<float> HealthChanged;

        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private void OnEnable() => Active.Add(this);
        private void OnDisable(){Active.Remove(this);ClearControl();}

        private void Awake()
        {
            if(GetComponent<MZXFake.Rendering.OriginalEntityRendering>()==null)gameObject.AddComponent<MZXFake.Rendering.OriginalEntityRendering>();
            Health = maxHealth;
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }

        public void Heal(float amount,MZXFake.Gameplay.GemCast cast=null)
        {if(!IsAlive || amount<=0)return;amount=cast?.AmplifyHeal(amount)??amount;
            amount*=GetComponent<LacertaCombat>()?.progression?.flow?.difficulty?.Active?.healRawMultiplier??1;float discarded=Mathf.Max(0,Health+amount-maxHealth);Health=Mathf.Min(maxHealth,Health+amount);HealthChanged?.Invoke(Health);cast?.AfterHeal(this,discarded);}
        public void NotifyShield(float amount,MZXFake.Gameplay.GemCast cast=null){cast?.AfterShield(this);GemEffects?.ShieldReceived(amount);HealthChanged?.Invoke(Health);}

        public void Damage(float amount, CombatEntity source,CombatElement element=CombatElement.None,float procCoefficient=1,bool critical=false,float shieldMultiplier=1,MZXFake.Gameplay.GemCast cast=null,bool pure=false,float attackStrength=0)
        {
            if (!IsAlive || Time.time < invulnerableUntil || amount <= 0f || source == null || source.faction == faction) return;
            if(isResource){if(GetComponent<MZXFake.Gameplay.ResourceStone>()?.CanHit!=true)return;amount=1;element=CombatElement.None;pure=true;cast=null;procCoefficient=attackStrength=0;invulnerableUntil=Time.time+.0001f;}
            cast?.Modify(this,ref amount,ref element,ref critical);var elements=isResource?null:Elements;
            if(elements!=null)amount=elements.Amplify(element,amount,source);
            if(!pure)amount*=Mathf.Max(0,100f/(100f+armor));
            LastDamageAmount=Mathf.Min(Health+Shield,amount);LastDamageElement=element;LastDamageCritical=critical || (element==CombatElement.Dark || element==CombatElement.Light) && (elements?.Stacks(element)??0)>=3;
            if(element!=CombatElement.None){LastElementalDamageAmount=LastDamageAmount;LastElementalDamageElement=element;LastElementalDamageCritical=LastDamageCritical;}
            float healthDamage=GetComponent<OriginalIceShield>()?.Absorb(amount,shieldMultiplier)??amount;
            healthDamage=GetComponent<GemBarrier>()?.Absorb(healthDamage,shieldMultiplier)??healthDamage;
            Health = Mathf.Max(0f, Health - healthDamage);
            if(element!=CombatElement.None && IsAlive && (source.elementalCatalog!=null || elementalCatalog!=null))
            {if(elements==null)elements=gameObject.AddComponent<ElementalState>();elements.ApplyHit(element,source,procCoefficient);}
            HealthChanged?.Invoke(Health);
            if(LastDamageAmount>0 && !isResource){GemEffects?.Taken(source,LastDamageAmount);cast?.AfterHit(this,LastDamageAmount,element,procCoefficient);source.GemEffects?.OwnerHit(element,procCoefficient,attackStrength);}
            if (Health <= 0f)
            {
                var motor = GetComponent<CharacterController>();
                if (motor != null) motor.enabled = false;
                if (visuals != null) visuals.PlayDeath();
                ClearControl();Elements?.Clear();GetComponent<OriginalIceShield>()?.Clear();GetComponent<GemBarrier>()?.Clear();GetComponent<GemAllyBuff>()?.Clear();GemEffects?.ClearEffects();Died?.Invoke(this);
            }
            else if (visuals != null && GetComponent<MZXFake.Gameplay.OriginalForestBoss>()==null && GetComponent<OriginalHysteria>()?.Active!=true) visuals.PlayHit();
        }

        public void Relocate(Vector3 position, Quaternion rotation)
        {
            StopAllCoroutines();KnockedUntil=0;
            var controller=GetComponent<CharacterController>();
            bool wasEnabled=controller!=null && controller.enabled;
            if(controller!=null)controller.enabled=false;
            transform.SetPositionAndRotation(position,rotation);GetComponent<LacertaCombat>()?.MotorTeleported(position);
            if(controller!=null)controller.enabled=wasEnabled;
        }

        public void ResetEntity()
        {
            GetComponent<OriginalHysteria>()?.Cancel(false);
            ClearControl();Elements?.Clear();GetComponent<OriginalIceShield>()?.Clear();GetComponent<GemBarrier>()?.Clear();GetComponent<GemAllyBuff>()?.Clear();GemEffects?.ClearEffects();LastDamageAmount=0;LastDamageElement=CombatElement.None;LastDamageCritical=false;
            LastElementalDamageAmount=0;LastElementalDamageElement=CombatElement.None;LastElementalDamageCritical=false;
            StopAllCoroutines();
            KnockedUntil = 0f;
            var controller = GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            if (controller != null) controller.enabled = true;
            Health = maxHealth;
            LifeRevision++;
            GetComponent<MZXFake.Rendering.OriginalEntityRendering>()?.ResetVisuals();
            invulnerableUntil = 0f;
            if (visuals != null) visuals.ResetAnimation();
            HealthChanged?.Invoke(Health);
        }

        public void Knockback(Vector3 direction, float distance, float duration)
        {
            if (!IsAlive || Time.time < invulnerableUntil || crowdControlImmune || Time.time<unstoppableUntil) return;
            StopAllCoroutines();
            KnockedUntil = Time.time + duration;
            StartCoroutine(ApplyKnockback(direction.normalized, distance, duration));
        }

        private System.Collections.IEnumerator ApplyKnockback(Vector3 direction, float distance, float duration)
        {
            var motor = GetComponent<CharacterController>();
            float elapsed = 0f, previous = 0f;
            while (elapsed < duration && IsAlive)
            {
                elapsed = Mathf.Min(duration, elapsed + Time.deltaTime);
                float t = elapsed / duration;
                float eased = 1f - (1f - t) * (1f - t);
                Vector3 step = direction * (distance * (eased - previous));
                if (motor != null) motor.Move(step); else transform.position += step;
                previous = eased;
                yield return null;
            }
        }
    }
}

