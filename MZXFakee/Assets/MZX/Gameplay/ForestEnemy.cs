using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.Combat;

namespace MZXFake.Gameplay
{
    [RequireComponent(typeof(CombatEntity),typeof(CharacterController))]
    public sealed class ForestEnemy : MonoBehaviour
    {
        public ForestMonsterDefinition definition;
        public CombatEntity target;
        public ForestEncounter encounter;
        public ForestCombatArea area;
        public bool disableLoot;
        public int summonedBonusLevel;
        public float difficultyPower=1,difficultyMovement=1,difficultyAttack=1,difficultyAbilityRate=1;
        public float EffectiveDamage=>definition.damage*difficultyPower;
        public float AttackRate=>entity.AttackMultiplier*difficultyAttack;
        private OriginalForestBoss boss;
        private CombatEntity entity;
        private CharacterController motor;
        private NavMeshPath path;
        private int corner;
        private float repath,nextAttack,nextSpecial,gravity;
        private bool acting;
        public int AttacksMade {get;private set;}
        public int ProjectilesFired {get;private set;}
        public bool Acting=>acting || (boss!=null && boss.Acting) || GetComponent<OriginalSnowEnemy>()?.Acting==true;
        public float EffectiveMovementSpeed=>definition.speed*entity.MovementMultiplier*difficultyMovement;
        private void Awake(){entity=GetComponent<CombatEntity>();motor=GetComponent<CharacterController>();path=new NavMeshPath();}
        private void Start(){nextAttack=Time.time+definition.windup;nextSpecial=Time.time+2;entity.Died+=OnDeath;}
        private void OnDeath(CombatEntity dead)
        {StopAllCoroutines();acting=false;encounter?.MonsterDied(this);Destroy(gameObject,Mathf.Max(3,GetComponent<MZXFake.Rendering.OriginalEntityRendering>()?.DeathVisualLifetime??3));}
        private void OnDestroy(){if(entity!=null)entity.Died-=OnDeath;}
        private void Update()
        {
            if(definition==null || target==null || !target.IsAlive || !entity.IsAlive || Time.deltaTime==0)return;
            var snow=GetComponent<OriginalSnowEnemy>();if(snow!=null && snow.Tick()){entity.visuals.locomotion=0;gravity=motor.isGrounded?-2:gravity-20*Time.deltaTime;motor.Move(Vector3.up*(gravity*Time.deltaTime));return;}
            if(boss==null)boss=GetComponent<OriginalForestBoss>();
            if(boss!=null){boss.Tick();if(boss.Acting){entity.visuals.locomotion=0;return;}}
            if(entity.IsStunned || Time.time<entity.KnockedUntil){StopAllCoroutines();acting=false;entity.visuals.locomotion=0;return;}
            if(nextAttack>Time.time)nextAttack+=Time.deltaTime*(1-AttackRate);
            if(nextSpecial>Time.time)nextSpecial+=Time.deltaTime*(1-difficultyAbilityRate);
            var delta=target.transform.position-transform.position;delta.y=0;float distance=delta.magnitude;
            if(!acting && delta.sqrMagnitude>.01f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(delta),720*Time.deltaTime);
            bool ranged=definition.kind==ForestMonsterKind.SpiderSpitter;
            float speed=0;
            if(!acting)
            {
                if(ranged && distance<4 && Time.time>=nextSpecial)
                {StartCoroutine(Dash(-delta.normalized,4,.4f,false));nextSpecial=Time.time+6;}
                else if(definition.kind==ForestMonsterKind.Hound && distance>3 && distance<12 && Time.time>=nextSpecial)
                {StartCoroutine(SpecialDash());}
                else if((definition.kind==ForestMonsterKind.Treant) && Time.time>=nextSpecial)
                {StartCoroutine(AreaAbility());}
                else if(boss==null && snow==null && distance<=definition.range && Time.time>=nextAttack)
                {StartCoroutine(Attack());}
                else if(distance>definition.range*.9f)
                {var direction=GetDirection(target.transform.position);speed=EffectiveMovementSpeed;motor.Move(direction*(speed*Time.deltaTime));}
            }
            gravity=motor.isGrounded?-2:gravity-20*Time.deltaTime;motor.Move(Vector3.up*(gravity*Time.deltaTime));
            entity.visuals.locomotion=speed>0?1:0;
        }
        private Vector3 GetDirection(Vector3 destination)
        {
            if(Time.time>=repath)
            {
                repath=Time.time+.4f;corner=1;
                if(NavMesh.SamplePosition(transform.position,out var start,1,NavMesh.AllAreas) && NavMesh.SamplePosition(destination,out var end,2,NavMesh.AllAreas))
                    NavMesh.CalculatePath(start.position,end.position,NavMesh.AllAreas,path);
                else path.ClearCorners();
            }
            Vector3 point=destination;
            if(path.corners.Length>corner)
            {
                point=path.corners[corner];var planar=point-transform.position;planar.y=0;
                if(planar.magnitude<.5f && corner+1<path.corners.Length)point=path.corners[++corner];
            }
            var direction=point-transform.position;direction.y=0;return direction.normalized;
        }
        private IEnumerator Attack()
        {
            acting=true;AttacksMade++;nextAttack=Time.time+definition.cooldown;
            entity.visuals.PlayAttack(Mathf.Max(.0001f,AttackRate));Vector3 forward=transform.forward;
            float windup=0;while(windup<definition.windup && entity.IsAlive){windup+=Time.deltaTime*AttackRate;yield return null;}
            if(!entity.IsAlive || !target.IsAlive){acting=false;yield break;}
            if(definition.kind==ForestMonsterKind.SpiderSpitter)
            {
                if(definition.art.projectile!=null)
                {
                    var p=Instantiate(definition.art.projectile,transform.position+Vector3.up*.7f,Quaternion.LookRotation(forward));
                    p.AddComponent<CombatProjectile>().Initialize(entity,forward,definition.projectileSpeed,definition.projectileRange,EffectiveDamage*.9f,definition.art.hitEffect);
                    ProjectilesFired++;
                }
            }
            else if(definition.kind==ForestMonsterKind.SpiderWarrior)
            {yield return Dash(forward,3,.3f,true);}
            else
            {
                if(definition.art.projectile!=null)CombatEffects.Spawn(definition.art.projectile,transform.position,transform.rotation,2);
                Hit(target.transform.position-transform.position,definition.range+.3f,EffectiveDamage,forward);
            }
            yield return new WaitForSeconds(.2f);acting=false;
        }
        private void Hit(Vector3 delta,float range,float damage,Vector3 forward)
        {
            delta.y=0;
            if(delta.magnitude>range || (delta.sqrMagnitude>.01f && Vector3.Dot(delta.normalized,forward)<.1f))return;
            if(Physics.Linecast(transform.position+Vector3.up*.6f,target.transform.position+Vector3.up*.6f,out var wall,~0,QueryTriggerInteraction.Ignore) && wall.collider.GetComponentInParent<CombatEntity>()==null)return;
            target.Damage(damage,entity);
            if(definition.art.hitEffect!=null)CombatEffects.Spawn(definition.art.hitEffect,target.transform.position+Vector3.up*.6f,transform.rotation,2);
        }
        private IEnumerator SpecialDash()
        {
            var ability=definition.abilities.Length>0?definition.abilities[0]:null;
            acting=true;nextSpecial=Time.time+(ability?.cooldown??15);
            var forward=transform.forward;
            if(ability?.animation!=null)entity.visuals.PlaySkill(ability.animation,1);
            yield return new WaitForSeconds(ability?.windup??1);
            if(ability?.effect!=null)CombatEffects.Spawn(ability.effect,transform.position,Quaternion.LookRotation(forward),2);
            yield return Dash(forward,ability?.distance??11,ability?.duration??1.35f,true,ability?.damageFactor??.75f);
            yield return new WaitForSeconds(.5f);acting=false;
        }
        private IEnumerator Dash(Vector3 direction,float distance,float duration,bool hit,float damageFactor=1)
        {
            acting=true;bool didHit=false;float elapsed=0;
            while(elapsed<duration && entity.IsAlive && target.IsAlive && Time.time>=entity.KnockedUntil)
            {
                float dt=Mathf.Min(Time.deltaTime,duration-elapsed);elapsed+=dt;
                var flags=motor.Move(direction*(distance/duration*dt));
                if(nextAttack>Time.time)nextAttack+=Time.deltaTime*(1-AttackRate);
            if(nextSpecial>Time.time)nextSpecial+=Time.deltaTime*(1-difficultyAbilityRate);
            var delta=target.transform.position-transform.position;delta.y=0;
                if(hit && !didHit && delta.magnitude<definition.radius+.7f)
                {target.Damage(EffectiveDamage*damageFactor,entity);target.Knockback(direction,1.25f,.25f);didHit=true;}
                if((flags&CollisionFlags.Sides)!=0)break;
                yield return null;
            }
            acting=false;
        }
        private IEnumerator AreaAbility()
        {
            acting=true;bool boss=definition.kind==ForestMonsterKind.BossDemon;
            var ability=definition.abilities.Length>0?definition.abilities[AttacksMade%definition.abilities.Length]:null;AttacksMade++;
            nextSpecial=Time.time+(ability?.cooldown??8);nextAttack=Time.time+2;
            Vector3 point=target.transform.position;
            if(ability?.animation!=null)entity.visuals.PlaySkill(ability.animation,1);
            else entity.visuals.PlayAttack();
            // The original particle prefabs supply the visual warning; the hit is resolved after the original channel.
            if(ability?.effect!=null)CombatEffects.Spawn(ability.effect,point,Quaternion.identity,4);
            yield return new WaitForSeconds(Mathf.Max(.8f,ability?.windup??1));
            float radius=boss?4:3;
            if(nextAttack>Time.time)nextAttack+=Time.deltaTime*(1-AttackRate);
            if(nextSpecial>Time.time)nextSpecial+=Time.deltaTime*(1-difficultyAbilityRate);
            var delta=target.transform.position-point;delta.y=0;
            if(delta.magnitude<=radius){target.Damage(EffectiveDamage*(ability?.damageFactor??1.25f),entity);target.Knockback((target.transform.position-transform.position).normalized,2,.7f);}
            if(boss && AttacksMade%3==0)encounter.SpawnAdds(area,2);
            yield return new WaitForSeconds(.5f);acting=false;
        }
    }
}
