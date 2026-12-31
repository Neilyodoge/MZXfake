using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MZXFake.Gameplay;

namespace MZXFake.Combat
{
    public struct CombatCommand
    {
        public Vector3 movement;
        public Vector3 aimPoint;
        public bool attack;
        public bool handCannon;
        public bool burst;
        public bool dodge;
        public bool memoryW,memoryE;
    }

    [RequireComponent(typeof(CharacterController), typeof(CombatEntity))]
    public sealed partial class LacertaCombat : MonoBehaviour
    {
        public CombatArtSet art;
        public Transform muzzle;
        public float movementSpeed = 5f;
        public int cannonLevel=1,burstLevel=1;
        public float attackDamage = 43f;
        public float abilityPower = 41f;
        public float criticalChance,criticalAmplification;
        public float EffectiveAD=>attackDamage*(1+(progression?.gemRuntime?.ADBonus??0)*.01f);
        public float EffectiveCriticalChance=>Mathf.Max(0,criticalChance+(progression?.gemRuntime?.CriticalBonus??0));
        public float BasicCriticalDamage(float damage,out bool critical)
        {float chance=EffectiveCriticalChance;critical=chance>0 && Random.value<Mathf.Min(1,chance);if(!critical)return damage;float whole=Mathf.Floor(chance);float levels=chance>1?whole+(Random.value<chance-whole?1:0):1;return damage*(1+levels)*(1+criticalAmplification);}
        public void ReduceSkillCooldownRatio(int slot,float ratio){ratio=Mathf.Clamp01(ratio);if(slot==0)nextCannon=Time.time+HandCannonCooldownRemaining*(1-ratio);else if(slot==3)burstCharges.ReduceRemainingRatio(ratio);}
        public float attackInterval = 0.71f;
        public float attackWindup = 0.05f;
        public float projectileSpeed = 85f;
        public float attackRange = 7.15f;
        public float handCannonCooldown = 5.5f;
        public float burstCooldown = 14f;
        public float dodgeCooldown = 3.3f;
        public float dodgeDistance = 5f;
        public float dodgeDuration = 5f / 17.5f;
        public GameObject dodgeEffect;
        public MemoryProgression progression;
        public int IdentityLevel=1;
        public int BasicAttackCount {get;private set;}
        public int MemoryCasts {get;private set;}
        public int IdentityProcs {get;private set;}
        public float EffectiveAttackInterval=>(progression==null?attackInterval:attackInterval/(1+(10+5*IdentityLevel)*.01f))/Mathf.Max(.0001f,entity?.AttackMultiplier??1);
        public float CannonDuration=>progression==null?handCannonCooldown:progression.Duration(0);
        public float BurstDuration=>progression==null?burstCooldown:progression.Duration(3);

        private CombatEntity entity;
        private CharacterController motor;
        private AudioSource audioSource;
        private CombatCommand command;
        private float nextAttack, nextCannon;
        private SkillCharges burstCharges, dodgeCharges;
        public int BurstCharges => burstCharges == null ? 0 : burstCharges.Available;
        public int DodgeCharges => dodgeCharges == null ? 0 : dodgeCharges.Available;
        public float HandCannonCooldownRemaining => Mathf.Max(0f, nextCannon - Time.time);
        public OriginalHysteria Hysteria=>GetComponent<OriginalHysteria>();
        public Vector3 AimPoint=>command.aimPoint;
        public bool IsDisplacing=>displacing || Time.time<entity.KnockedUntil;
        public bool ActionLocked=>attacking || displacing || bursting || Hysteria?.Channeling==true;
        public float BurstRechargeRemaining => burstCharges == null ? 0f : burstCharges.RechargeRemaining;
        public float DodgeRechargeRemaining => dodgeCharges == null ? 0f : dodgeCharges.RechargeRemaining;
        private float gravityVelocity;
        private bool bursting, displacing, attacking;
        private GameObject identityCharge;
        private static readonly Vector2[] FarCannon = { new Vector2(3.7301881f,5.142984f),new Vector2(1.9616518f,6.0374165f),new Vector2(0f,6.3525004f),new Vector2(-1.9616518f,6.0374165f),new Vector2(-3.7301881f,5.142984f),new Vector2(-0.37606803f,0f),new Vector2(0.37606803f,0f) };
        private static readonly Vector2[] CloseCannon = { new Vector2(1.69f,2.33f),new Vector2(.89f,2.74f),new Vector2(0f,2.88f),new Vector2(-.89f,2.74f),new Vector2(-1.69f,2.33f),new Vector2(-.36f,-.43f),new Vector2(.36f,-.41f) };

        private void Awake()
        {
            entity = GetComponent<CombatEntity>();
            motor = GetComponent<CharacterController>();
            audioSource = GetComponent<AudioSource>();
            burstCharges = new SkillCharges(3, burstCooldown);
            dodgeCharges = new SkillCharges(2, dodgeCooldown);
        }

        public void Submit(CombatCommand input) => command = input;

        // Room transition cancels in-flight actions while keeping health, cooldowns and charges.
        public void CancelActions()
        {
            Hysteria?.Cancel(false);StopAllCoroutines();bursting=displacing=attacking=false;gravityVelocity=0;command=default;
            if(identityCharge!=null)Destroy(identityCharge);identityCharge=null;
            if(entity.visuals!=null)entity.visuals.ResetAnimation();
        }

        private void Update()
        {
            ValidateMotorPosition();if(progression!=null)burstCharges.SetRecharge(BurstDuration);
            burstCharges.Tick(Time.deltaTime);
            dodgeCharges.Tick(Time.deltaTime);
            if(nextAttack>Time.time)nextAttack+=Time.deltaTime*(1-entity.AttackMultiplier);
            if (!entity.IsAlive) { if (entity.visuals != null) entity.visuals.locomotion = 0f; return; }
            if(entity.IsStunned){StopAllCoroutines();attacking=displacing=bursting=false;command=default;entity.visuals.locomotion=0;return;}
            var hysteria=Hysteria;bool hysteriaActive=hysteria?.Active==true,abilitiesBlocked=hysteria?.BlocksAbilities==true;
            Vector3 movement = Vector3.ClampMagnitude(command.movement, 1f);
            if(hysteriaActive){movement=command.aimPoint-transform.position;movement.y=0;movement=Vector3.ClampMagnitude(movement,1);if(movement.sqrMagnitude<.04f)movement=Vector3.zero;}
            if(hysteria?.Channeling==true)movement=Vector3.zero;
            if (!displacing && !attacking && hysteria?.ClawDisplacing!=true) MoveOnFloor(movement * (movementSpeed * entity.MovementMultiplier * Time.deltaTime));
            gravityVelocity = motor.isGrounded ? -2f : Mathf.Max(-30f,gravityVelocity - 20f * Time.deltaTime);
            motor.Move(Vector3.up * (gravityVelocity * Time.deltaTime));ValidateMotorPosition();
            Vector3 aim = command.aimPoint - transform.position;
            aim.y = 0f;
            if (!displacing && aim.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(aim);
            if (entity.visuals != null) { entity.visuals.locomotion = movement.magnitude; entity.visuals.localMovement = transform.InverseTransformDirection(movement); }

            if (!displacing && !bursting && !attacking && hysteria?.Channeling!=true && hysteria?.ClawDisplacing!=true)
            {
                if (command.dodge && dodgeCharges.TrySpend())
                {
                    entity.invulnerableUntil = Time.time + dodgeDuration * 0.8f;
                    if (dodgeEffect != null) CombatEffects.Spawn(dodgeEffect, transform.position, transform.rotation, dodgeDuration + 1f);
                    StartCoroutine(Displace(movement.sqrMagnitude > 0f ? movement : transform.forward, dodgeDistance, dodgeDuration));
                    if (entity.visuals != null) entity.visuals.PlayDodge();
                }
                else if(abilitiesBlocked){}
                else if (command.handCannon && Time.time >= nextCannon)
                {
                    nextCannon = Time.time + CannonDuration;
                    StartCoroutine(CannonWindup());
                }
                else if (command.burst && burstCharges.TrySpend())
                {
                    StartCoroutine(Burst());
                }
                else if(command.memoryW && progression!=null)progression.TryCast(1,transform.forward);
                else if(command.memoryE && progression!=null)progression.TryCast(2,transform.forward);
                else if (command.attack && Time.time >= nextAttack)
                {
                    nextAttack = Time.time + (progression==null?attackInterval:attackInterval/(1+(10+5*IdentityLevel)*.01f));
                    StartCoroutine(AttackWindup());
                }
            }
            command.handCannon = command.burst = command.dodge = false;
            command.memoryW=command.memoryE=false;
        }

        private IEnumerator AttackWindup()
        {
            attacking = true;
            Vector3 direction = transform.forward;
            if (entity.visuals != null) entity.visuals.PlayAttack();
            float elapsed=0;while(elapsed<attackWindup && entity.IsAlive){elapsed+=Time.deltaTime*entity.AttackMultiplier;yield return null;}
            if (entity.IsAlive)
            {
                BasicAttackCount++;
                if(identityCharge!=null)Destroy(identityCharge);identityCharge=null;
                Shoot(direction, EffectiveAD,false,BasicAttackCount%4==0);
                if(progression!=null && BasicAttackCount%4==3 && progression.catalog.identityCharge!=null)
                {identityCharge=Instantiate(progression.catalog.identityCharge,muzzle);identityCharge.transform.localPosition=Vector3.zero;identityCharge.SetActive(true);}
            }
            attacking = false;
        }

        private IEnumerator CannonWindup()
        {
            attacking = true;
            if (entity.visuals != null) entity.visuals.PlayCannonPrepare();
            yield return new WaitForSeconds(.075f);
            if (entity.IsAlive) HandCannon(progression?.BeginCast(0));
            attacking = false;
        }

        private void Shoot(Vector3 direction, float damage, bool penetrating = false,bool fourth=false,GemCast cast=null)
        {
            var prefab = art == null ? null : (penetrating ? art.burstProjectile : art.projectile);
            if (prefab == null || muzzle == null)
            {
                Debug.LogError("Bind the recovered original projectile and muzzle before shooting.", this);
                return;
            }
            Vector3 center = transform.position + motor.center;
            Vector3 barrel = muzzle.position - center;
            Vector3 angles = Quaternion.LookRotation(barrel).eulerAngles;
            angles.y = Quaternion.LookRotation(direction).eulerAngles.y + 10f;
            Vector3 start = center + Quaternion.Euler(angles) * Vector3.forward * barrel.magnitude;
            var shot = Instantiate(prefab, start, Quaternion.LookRotation(direction));
            var projectile=shot.AddComponent<CombatProjectile>();
            bool crit=false;if(!penetrating)damage=BasicCriticalDamage(damage,out crit);
            projectile.Initialize(entity, direction, projectileSpeed, attackRange, damage, art.hitEffect, penetrating ? 3 : 1);projectile.critical=crit;projectile.gemCast=cast;projectile.attackStrength=penetrating?0:1;
            if(progression!=null)
            {
                
                if(fourth)projectile.onHit=IdentityExplosion;
            }
            if (art.muzzleFlash != null) CombatEffects.Spawn(art.muzzleFlash, muzzle.position, Quaternion.LookRotation(direction), 2f);
            if (audioSource != null && art.gunshot != null) audioSource.PlayOneShot(art.gunshot);
            if (entity.visuals != null) entity.visuals.PlayAttack();
        }

        private IEnumerator Burst()
        {
            bursting = true;
            Vector3 direction = transform.forward;var cast=progression?.BeginCast(3);cast?.Complete();
            var angles = new List<float> { 5f, 0f, -5f };
            // Ai_R_QuickTrigger: three shots, 0.15 seconds apart, unique angle draws.
            for (int i = 0; i < 3 && entity.IsAlive; i++)
            {
                int index = Random.Range(0, angles.Count);
                Shoot(Quaternion.AngleAxis(angles[index], Vector3.up) * direction, EffectiveAD * 1.2f * (1f+.25f*(burstLevel-1)), true,cast:cast);
                angles.RemoveAt(index);
                yield return new WaitForSeconds(0.15f);
            }
            yield return new WaitForSeconds(0.1f);
            bursting = false;
        }

        private void HandCannon(GemCast cast)
        {
            cast?.Complete();
            Vector3 direction = transform.forward;
            var targets = Physics.OverlapSphere(transform.position, 7.3f, ~0, QueryTriggerInteraction.Ignore);
            var damaged = new HashSet<CombatEntity>();
            foreach (var collider in targets)
            {
                var target = collider.GetComponentInParent<CombatEntity>();
                if (target == null || target == entity || !target.IsAlive || target.faction == entity.faction || !damaged.Add(target)) continue;
                Vector3 offset = target.transform.position - transform.position;
                offset.y = 0f;
                Vector3 local = transform.InverseTransformDirection(offset);
                Vector2 point = new Vector2(local.x, local.z);
                bool close = InsidePolygon(point, CloseCannon);
                if (!close && !InsidePolygon(point, FarCannon)) continue;
                float amount=abilityPower * (close ? 1.8f : 0.8f) * (1f+.25f*(cannonLevel-1));
                target.Damage(amount, entity,CombatElement.Fire,1,close,cast:cast,attackStrength:1);
                if (close) target.Knockback(direction, 4f, 0.5f);
                if (art != null && art.hitEffect != null) CombatEffects.Spawn(art.hitEffect, target.transform.position + Vector3.up, Quaternion.identity, 3f);
            }
            if (art != null && art.handCannonEffect != null && muzzle != null)
                CombatEffects.Spawn(art.handCannonEffect, muzzle.position, transform.rotation, 3f);
            if (entity.visuals != null) entity.visuals.PlayAttack();
            if (entity.visuals != null) entity.visuals.PlayCannonFire();
            StartCoroutine(Displace(-direction, 2.75f, 0.2f));
        }

        private static bool InsidePolygon(Vector2 point, Vector2[] polygon)
        {
            bool inside = false;
            for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
                if ((polygon[i].y > point.y) != (polygon[j].y > point.y) &&
                    point.x < (polygon[j].x - polygon[i].x) * (point.y - polygon[i].y) / (polygon[j].y - polygon[i].y) + polygon[i].x) inside = !inside;
            return inside;
        }

        private IEnumerator Displace(Vector3 direction, float distance, float duration)
        {
            displacing = true;
            float elapsed = 0f, previous = 0f;
            while (elapsed < duration && entity.IsAlive)
            {
                elapsed = Mathf.Min(duration, elapsed + Time.deltaTime);
                float t = elapsed / Mathf.Max(0.01f, duration);
                float eased = 1f - (1f - t) * (1f - t);
                motor.Move(direction.normalized * (distance * (eased - previous)));
                previous = eased;
                yield return null;
            }
            displacing = false;
        }

        public void ResetCombat()
        {
            Hysteria?.Cancel(false);StopAllCoroutines();
            bursting = displacing = attacking = false;
            nextAttack = nextCannon = gravityVelocity = 0f;
            burstCharges.Reset();
            dodgeCharges.Reset();
            command = default;
            BasicAttackCount=MemoryCasts=IdentityProcs=0;
            if(identityCharge!=null)Destroy(identityCharge);identityCharge=null;
        }
        public void CastMemory(MemoryDefinition definition,int level,int slot,Vector3 direction)
        {MemoryCasts++;var cast=progression?.BeginCast(slot);
            if(definition.kind==MemoryKind.Hysteria){var hysteria=Hysteria??gameObject.AddComponent<OriginalHysteria>();hysteria.Begin(definition.hysteria,level,slot,cast);return;}
            if(definition.kind==MemoryKind.DarkSpear || definition.kind==MemoryKind.SwiftSlash || definition.kind==MemoryKind.SparklingWaterGun){StartCoroutine(ExpandedMemoryAction(definition,level,slot,direction.normalized,cast));return;}
            if(definition.kind==MemoryKind.IceBlock){var shield=GetComponent<OriginalIceShield>()??gameObject.AddComponent<OriginalIceShield>();shield.Apply(entity,definition,level,progression,slot,cast);cast?.Complete();if(entity.visuals!=null)entity.visuals.PlaySkillTrim(definition.animation,definition.animationTrim,definition.animationSpeed);return;}
            if(definition.kind==MemoryKind.Starfall){var stars=new GameObject("Original Starfall Sequence").AddComponent<OriginalStarfall>();cast?.Complete();stars.Initialize(entity,definition,level,progression,slot,cast);return;}
            StartCoroutine(MemoryAction(definition,level,slot,direction.normalized,cast));}
        private IEnumerator MemoryAction(MemoryDefinition d,int level,int slot,Vector3 direction,GemCast cast)
        {
            attacking=true;
            if(entity.visuals!=null && d.animation!=null)entity.visuals.PlaySkillTrim(d.animation,d.animationTrim,d.animationSpeed);
            if(d.castEffect!=null)CombatEffects.Spawn(d.castEffect,transform.position,Quaternion.LookRotation(direction),3);
            if(d.windup>0)yield return new WaitForSeconds(d.windup);
            if(!entity.IsAlive){attacking=false;yield break;}
            cast?.Complete();float amount=(d.kind==MemoryKind.MagicSword?Mathf.Max(d.adFactor*EffectiveAD,d.apFactor*abilityPower):d.adFactor*EffectiveAD+d.apFactor*abilityPower)*(1+.25f*(level-1));
            if(d.kind==MemoryKind.DarkBolt)
            {
                bool empowered=Random.value<EffectiveCriticalChance;
                if(empowered){amount*=1.8f;progression.ReduceCooldownRatio(slot,.5f);}
                var go=Instantiate(empowered && d.empoweredFlight!=null?d.empoweredFlight:d.flight,transform.position+Vector3.up*.8f+direction,Quaternion.LookRotation(direction));
                var projectile=go.AddComponent<CombatProjectile>();projectile.Initialize(entity,direction,d.speed,d.range,amount,empowered && d.empoweredImpact!=null?d.empoweredImpact:d.impact,d.hitCount);
                projectile.collisionRadius=d.collisionRadius;projectile.collideTerrain=d.collideTerrain;projectile.acceleration=d.acceleration;projectile.targetSpeed=d.targetSpeed;projectile.horizontalCurve=d.horizontalCurve;
                projectile.gemCast=cast;projectile.element=CombatElement.Dark;projectile.critical=empowered;
            }
            else
            {
                // Ai_C_MagicSword samples the original collider after its 0.05s delay, then dashes 2.25m.
                foreach(var target in new List<CombatEntity>(CombatEntity.Active))
                {
                    if(target==null || target==entity || !target.IsAlive || target.faction==entity.faction)continue;
                    var delta=Quaternion.Inverse(Quaternion.LookRotation(direction))*(target.transform.position-transform.position);
                    if(!InsidePolygon(new Vector2(delta.x,delta.z),d.polygon))continue;
                    target.Damage(amount,entity,cast:cast);
                    if(d.impact!=null)CombatEffects.Spawn(d.impact,target.transform.position+Vector3.up,Quaternion.identity,3);
                }
                StartCoroutine(Displace(direction,2.25f,.15f));
            }
            attacking=false;
        }
        private void IdentityExplosion(CombatEntity victim)
        {
            if(progression==null || victim==null)return;IdentityProcs++;
            var c=progression.catalog;Vector3 start=victim.transform.position+Vector3.up*.8f;
            if(c.identityExplosion!=null)CombatEffects.Spawn(c.identityExplosion,start,Quaternion.identity,3);
            foreach(var target in new List<CombatEntity>(CombatEntity.Active))
            {
                if(target==null || target==entity || !target.IsAlive || target.faction==entity.faction || Vector2.Distance(new Vector2(start.x,start.z),new Vector2(target.transform.position.x,target.transform.position.z))>c.identityRadius)continue;
                var go=Instantiate(c.identityFlight,start,Quaternion.identity);
                go.AddComponent<IdentityProjectile>().Initialize(entity,target,abilityPower*1.45f*(1+.25f*1.35f*(IdentityLevel-1)),c.identityImpact);
            }
        }
    }
}

