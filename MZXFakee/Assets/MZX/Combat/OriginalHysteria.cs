using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.Gameplay;
namespace MZXFake.Combat
{
    public enum HysteriaState { Idle,Channel,Active }
    [RequireComponent(typeof(LacertaCombat))]
    public sealed class OriginalHysteria : MonoBehaviour
    {
        public HysteriaState State {get;private set;}
        public bool Active=>State==HysteriaState.Active;
        public bool Channeling=>State==HysteriaState.Channel;
        public bool BlocksAbilities=>State!=HysteriaState.Idle;
        public bool ClawDisplacing {get;private set;}
        public int Socket=>slot;
        public float TimerDuration=>Channeling?catalog.channel:catalog.duration;
        public float DamageAmount=>catalog.adFactor*combat.EffectiveAD*(1+.25f*catalog.damageScaling*Mathf.Max(0,level-1));
        public float HealingAmount=>catalog.healAD*combat.EffectiveAD*(1+.25f*catalog.healScaling*Mathf.Max(0,level-1));
        public float Remaining {get;private set;}
        public int Claws {get;private set;}
        public int Hits {get;private set;}
        public int HealEvents {get;private set;}
        public float HealRequested {get;private set;}
        public float LastHeal {get;private set;}
        public bool LastHealAmplified {get;private set;}
        public readonly List<bool> RightClaws=new List<bool>();
        public readonly List<float> ClawTimes=new List<float>();
        public float LastHitDelay {get;private set;}
        public float EndedAt {get;private set;}
        public int ActiveEffects=>effects.Count(e=>e!=null);
        private readonly List<GameObject> effects=new List<GameObject>();
        private readonly List<GameObject> victims=new List<GameObject>();
        private CombatEntity owner;
        private LacertaCombat combat;
        private CharacterController motor;
        private MemoryProgression progression;
        private HysteriaCatalog catalog;
        private GemCast cast;
        private int level,slot=-1;
        private bool right,locked;
        private float previousUnstoppable;
        private readonly List<Renderer> hiddenWeapons=new List<Renderer>();
        private void Awake(){owner=GetComponent<CombatEntity>();combat=GetComponent<LacertaCombat>();motor=GetComponent<CharacterController>();owner.Died+=Died;}
        private void Died(CombatEntity e)=>Cancel(false);
        private void OnDestroy(){if(owner!=null)owner.Died-=Died;Cancel(false);}
        private void OnDisable()=>Cancel(false);
        public bool Begin(HysteriaCatalog data,int rank,int socket,GemCast context)
        {
            if(BlocksAbilities || data==null || !owner.IsAlive)return false;
            catalog=data;level=rank;slot=socket;cast=context;progression=combat.progression;
            State=HysteriaState.Channel;Remaining=catalog.channel;right=false;Claws=Hits=HealEvents=0;HealRequested=LastHeal=0;RightClaws.Clear();
            ClawTimes.Clear();LastHitDelay=0;
            progression.LockCooldown(slot);locked=true;
            foreach(var r in owner.visuals.GetComponentsInChildren<Renderer>(true))if(r.enabled && r.GetComponentsInParent<Transform>(true).Any(t=>t.name=="Enfield")){hiddenWeapons.Add(r);r.enabled=false;}
            catalog.Animate("startAnim",owner.visuals,catalog.channel);
            Fx("St_U_Hysteria.effectOnCast",owner.transform.position,owner.transform.rotation,owner.transform);
            StartCoroutine(Routine());return true;
        }
        private bool CanTick=>owner.IsAlive && (progression==null || progression.flow.HasStarted && !progression.flow.BlocksInput && !progression.flow.run.IsTransitioning);
        private void Update()
        {
            effects.RemoveAll(e=>e==null);victims.RemoveAll(e=>e==null);
            if(BlocksAbilities && (!owner.IsAlive || progression.flow.run.IsTransitioning || progression.Equipped(slot)==null || progression.catalog.memories[progression.Equipped(slot).definition].kind!=MemoryKind.Hysteria))Cancel(false);
        }
        private void LateUpdate(){if(BlocksAbilities)foreach(var weapon in hiddenWeapons)if(weapon!=null)weapon.enabled=false;}
        private IEnumerator Routine()
        {
            while(Remaining>0 && owner.IsAlive){if(CanTick)Remaining=Mathf.Max(0,Remaining-Time.deltaTime);yield return null;}
            if(!owner.IsAlive){Cancel(false);yield break;}
            foreach(var fx in effects)if(fx!=null){fx.SetActive(false);Destroy(fx);}effects.Clear();
            State=HysteriaState.Active;Remaining=catalog.duration;previousUnstoppable=owner.unstoppableUntil;owner.unstoppableUntil=Mathf.Max(previousUnstoppable,Time.time+catalog.duration);
            catalog.Animate("endAnim",owner.visuals);
            Fx("Se_U_Hysteria.startEffect",transform.position,transform.rotation,transform);
            var victim=Fx("Se_U_Hysteria.startEffectVictim",transform.position,transform.rotation,transform);if(victim!=null)victims.Add(victim);
            cast?.Complete();float elapsed=0;
            while(Remaining>0 && owner.IsAlive)
            {
                if(CanTick)
                {
                    Remaining=Mathf.Max(0,Remaining-Time.deltaTime);
                    elapsed+=Time.deltaTime;
                    // Displacement postpones attacks; attack speed below one never slows the original claw cadence.
                    if(!combat.IsDisplacing && !ClawDisplacing)
                    {if(elapsed>catalog.interval/Mathf.Max(owner.AttackMultiplier,1)){elapsed=0;right=!right;StartClaw(right);}}
                }
                yield return null;
            }
            Cancel(owner.IsAlive);
        }
        private void StartClaw(bool isRight)
        {
            var direction=combat.AimPoint-transform.position;direction.y=0;if(direction.sqrMagnitude<.001f)direction=transform.forward;direction.Normalize();
            transform.rotation=Quaternion.LookRotation(direction);var origin=transform.position;Claws++;RightClaws.Add(isRight);ClawTimes.Add(Time.time);
            catalog.Animate(isRight?"animRight":"animLeft",owner.visuals);
            Fx(isRight?"Ai_U_Hysteria_Claw.fxRight":"Ai_U_Hysteria_Claw.fxLeft",origin,transform.rotation,attachment:transform);
            StartCoroutine(ClawDash(direction));StartCoroutine(ClawHit(origin,Quaternion.LookRotation(direction)));
        }
        private IEnumerator ClawDash(Vector3 direction)
        {
            ClawDisplacing=true;float distance=catalog.dashDistance;
            if(NavMesh.SamplePosition(transform.position,out var start,.5f,NavMesh.AllAreas) && NavMesh.Raycast(start.position,start.position+direction*distance,out var wall,NavMesh.AllAreas))distance=Mathf.Min(distance,Vector3.Distance(start.position,wall.position));
            float elapsed=0;
            while(elapsed<catalog.dashDuration && Active && owner.IsAlive)
            {if(CanTick){float dt=Mathf.Min(Time.deltaTime,catalog.dashDuration-elapsed);elapsed+=dt;if(motor.enabled)motor.Move(direction*(distance/catalog.dashDuration*dt));}yield return null;}
            ClawDisplacing=false;
        }
        private IEnumerator ClawHit(Vector3 origin,Quaternion rotation)
        {
            float age=0;while(age<catalog.damageDelay && Active && owner.IsAlive){if(CanTick)age+=Time.deltaTime;yield return null;}
            if(!Active || !owner.IsAlive)yield break;bool first=true;LastHitDelay=Time.time-ClawTimes.Last();
            foreach(var target in CombatEntity.Active.Where(t=>t!=null && t.IsAlive && !t.isResource && t.faction!=owner.faction && catalog.range.Contains(t.transform.position,origin,rotation,t.GetComponent<CharacterController>()?.radius??.4f)).OrderBy(t=>(t.transform.position-origin).sqrMagnitude).ToArray())
            {
                if(Time.time<target.invulnerableUntil)continue;
                float amount=DamageAmount;
                target.Damage(amount,owner,CombatElement.Dark,catalog.procCoefficient,cast:cast,attackStrength:first?1:0);first=false;
                Hits++;float knockback=catalog.knockbackDistance*(FlatDistance(target.transform.position,transform.position)<catalog.closeKnockbackDistance?catalog.closeKnockbackMultiplier:1);
                target.Knockback(rotation*Vector3.forward,knockback,catalog.knockbackDuration);
                Fx("Ai_U_Hysteria_Claw.hitEffect",target.transform.position+Vector3.up*.6f,rotation,attachment:target.transform);
                LastHealAmplified=owner.Health/owner.maxHealth<catalog.healThreshold;
                LastHeal=HealingAmount*(LastHealAmplified?1+catalog.healAmp:1);
                HealEvents++;HealRequested+=LastHeal;owner.Heal(LastHeal,cast);
            }
        }
        private static float FlatDistance(Vector3 a,Vector3 b){a.y=b.y=0;return Vector3.Distance(a,b);}
        private GameObject Fx(string key,Vector3 pos,Quaternion rotation,Transform parent=null,Transform attachment=null)
        {
            var prefab=catalog?.Effect(key);if(prefab==null)return null;
            var fx=Instantiate(prefab,pos,rotation);if(parent!=null)fx.transform.SetParent(parent,true);OriginalLootVisual.Play(fx);effects.Add(fx);
            foreach(var a in fx.GetComponentsInChildren<MZXFake.Rendering.OriginalHysteriaAttachment>(true))a.Bind(attachment??parent??transform);
            if(parent==null)Destroy(fx,3);return fx;
        }
        public void Cancel(bool playEnd=false)
        {
            bool hadStatus=State==HysteriaState.Active;if(BlocksAbilities)EndedAt=Time.time;StopAllCoroutines();State=HysteriaState.Idle;Remaining=0;ClawDisplacing=false;
            foreach(var fx in effects)if(fx!=null){fx.SetActive(false);Destroy(fx);}effects.Clear();victims.Clear();
            foreach(var weapon in hiddenWeapons)if(weapon!=null)weapon.enabled=true;hiddenWeapons.Clear();
            if(hadStatus && owner!=null && owner.IsAlive)owner.unstoppableUntil=previousUnstoppable;
            if(locked){progression?.UnlockCooldown(slot);locked=false;}slot=-1;
            if(playEnd && hadStatus){Fx("Se_U_Hysteria.endEffect",transform.position,transform.rotation);owner.visuals?.ResetAnimation();}
        }
    }
}
