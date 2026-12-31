using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.Gameplay;

namespace MZXFake.Combat
{
    public sealed partial class LacertaCombat
    {
        private static bool ExpandedBoxHits(Vector3 origin,Vector3 direction,MemoryDefinition d,CombatEntity target)
        {
            Vector3 local=Quaternion.Inverse(Quaternion.LookRotation(direction))*(target.transform.position-origin);
            var p=new Vector2(local.x,local.z)-d.boxOffset;
            var nearest=new Vector2(Mathf.Clamp(p.x,-d.boxSize.x/2,d.boxSize.x/2),Mathf.Clamp(p.y,-d.boxSize.y/2,d.boxSize.y/2));
            float radius=target.GetComponent<CharacterController>()?.radius??.4f;
            return (p-nearest).sqrMagnitude<=radius*radius;
        }
        private IEnumerator ExpandedMemoryAction(MemoryDefinition d,int level,int slot,Vector3 direction,GemCast cast)
        {
            attacking=true;
            if(entity.visuals!=null && d.animation!=null)entity.visuals.PlaySkillTrim(d.animation,d.animationTrim,d.animationSpeed);
            if(d.castEffect!=null)CombatEffects.Spawn(d.castEffect,transform.position,Quaternion.LookRotation(direction),3);
            bool empowered=d.kind==MemoryKind.DarkSpear && Random.value<EffectiveCriticalChance;
            if(empowered && d.empoweredFlight!=null)CombatEffects.Spawn(d.empoweredFlight,transform.position,Quaternion.LookRotation(direction),3);
            if(d.kind==MemoryKind.SwiftSlash)
            {
                yield return ExpandedSlash(d,level,slot,direction,cast);attacking=false;yield break;
            }
            if(d.windup>0)yield return new WaitForSeconds(d.windup);
            if(!entity.IsAlive || entity.IsStunned){attacking=false;yield break;}
            cast?.Complete();if(d.kind==MemoryKind.DarkSpear)
            {
                float amount=(d.adFactor*EffectiveAD+d.apFactor*abilityPower)*d.DamageMultiplier(level)*(empowered?1+d.empoweredAmp:1);
                foreach(var target in new List<CombatEntity>(CombatEntity.Active))
                {
                    if(target==null || target==entity || !target.IsAlive || target.faction==entity.faction || !ExpandedBoxHits(transform.position,direction,d,target))continue;
                    bool shielded=target.Shield>.0001f;
                    target.Damage(amount,entity,d.element,d.procCoefficient,empowered || shielded,shielded?1+d.shieldDamageAmp:1,cast:cast,attackStrength:d.attackEffectStrength);
                    target.ApplyStun(d.stunDuration);
                    if(d.displaceToCenter && target.IsAlive)
                    {
                        float along=Vector3.Dot(target.transform.position-transform.position,direction);
                        var destination=transform.position+direction*along+Random.insideUnitSphere*d.centerRandomMagnitude;destination.y=target.transform.position.y;
                        if(NavMesh.SamplePosition(destination,out var valid,1,NavMesh.AllAreas))destination=valid.position;
                        var delta=destination-target.transform.position;delta.y=0;target.Knockback(delta.normalized,delta.magnitude,d.centerShiftDuration);
                    }
                    if(d.impact!=null)CombatEffects.Spawn(d.impact,target.transform.position+Vector3.up*.7f,Quaternion.LookRotation(direction),3);
                    if(empowered)
                    {
                        if(d.empoweredImpact!=null)CombatEffects.Spawn(d.empoweredImpact,target.transform.position+Vector3.up*.7f,Quaternion.identity,3);
                        entity.Heal(d.empowerHealAD*EffectiveAD*(1+.25f*d.empowerHealScaling*Mathf.Max(0,level-1)),cast);
                    }
                }
                if(d.postDelay>0)yield return new WaitForSeconds(d.postDelay);
            }
            else
            {
                var flight=Instantiate(d.flight,transform.position+Vector3.up*.8f+direction*d.startInFrontDistance,Quaternion.LookRotation(direction));flight.SetActive(true);
                var projectile=flight.AddComponent<CombatProjectile>();projectile.Initialize(entity,direction,d.speed,d.range,d.literalDamage,d.impact,int.MaxValue);
                projectile.collisionRadius=d.collisionRadius;projectile.collideTerrain=d.collideTerrain;projectile.targetSpeed=d.targetSpeed;projectile.acceleration=d.acceleration;
                projectile.horizontalCurve=d.horizontalCurve;projectile.verticalCurve=d.verticalCurve;projectile.canHitFriendlies=true;
                projectile.hitHandler=(target,value)=>
                {
                    if(target.faction!=entity.faction){target.Damage(value,entity,cast:cast,pure:true);target.ApplyStun(d.stunDuration);}
                    else{target.Heal(d.friendlyHealAP*abilityPower*d.DamageMultiplier(level)*(target.isSummon?1+d.summonHealAmp:1),cast);target.Elements?.ClearElement(CombatElement.Fire);}
                };
            }
            attacking=false;
        }
        private IEnumerator ExpandedSlash(MemoryDefinition d,int level,int slot,Vector3 direction,GemCast cast)
        {
            cast?.Complete();displacing=true;entity.unstoppableUntil=Mathf.Max(entity.unstoppableUntil,Time.time+d.dashDuration);
            float distance=d.dashDistance;
            if(NavMesh.SamplePosition(transform.position,out var start,.5f,NavMesh.AllAreas) && NavMesh.Raycast(start.position,start.position+direction*distance,out var wall,NavMesh.AllAreas))distance=Mathf.Min(distance,Vector3.Distance(start.position,wall.position));
            var hit=new HashSet<CombatEntity>();bool refunded=false;float elapsed=0,previous=0;
            while(elapsed<d.dashDuration && entity.IsAlive)
            {
                var old=transform.position;elapsed=Mathf.Min(d.dashDuration,elapsed+Time.deltaTime);float t=elapsed/d.dashDuration;float eased=1-(1-t)*(1-t);
                motor.Move(direction*distance*(eased-previous));previous=eased;
                float travelled=Vector3.Distance(old,transform.position);int samples=Mathf.Max(1,Mathf.CeilToInt(travelled/Mathf.Max(.1f,d.boxSize.x*.5f)));
                for(int sample=0;sample<=samples;sample++)
                {
                    var point=Vector3.Lerp(old,transform.position,(float)sample/samples);
                    foreach(var target in new List<CombatEntity>(CombatEntity.Active))
                    {
                        if(target==null || !target.IsAlive || target.faction==entity.faction || hit.Contains(target) || !ExpandedBoxHits(point,direction,d,target))continue;
                        hit.Add(target);if(!refunded){refunded=true;progression.ReduceCooldownRatio(slot,d.cooldownRefundRatio);}
                        target.Damage(d.adFactor*EffectiveAD*d.DamageMultiplier(level),entity,cast:cast);
                        if(d.impact!=null)CombatEffects.Spawn(d.impact,target.transform.position+Vector3.up*.7f,Quaternion.LookRotation(direction),3);
                    }
                }
                yield return null;
            }
            displacing=false;
        }
    }
}
