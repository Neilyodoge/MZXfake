using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.Combat;
using MZXFake.World;
namespace MZXFake.Gameplay
{
    // Original visuals and attack data with a local simulation, independent of original networking.
    public sealed class OriginalSnowEnemy : MonoBehaviour
    {
        public SnowCombatCatalog catalog;
        public ForestEnemy enemy;
        public int Casts {get;private set;}public int Hits {get;private set;}public int Projectiles {get;private set;}
        public string LastAbility {get;private set;}public bool Acting {get;private set;}
        private CombatEntity entity;private CharacterController motor;private DewRandom random;
        private readonly Dictionary<string,float> cooldowns=new Dictionary<string,float>();
        private readonly List<GameObject> transient=new List<GameObject>();
        private float nextChoice;
        private bool Boss=>enemy.definition.kind==ForestMonsterKind.BossSkoll;
        private void Awake(){entity=GetComponent<CombatEntity>();motor=GetComponent<CharacterController>();enemy=GetComponent<ForestEnemy>();entity.Died+=Died;}
        private void OnEnable(){nextChoice=Time.time+1;}
        private void Died(CombatEntity unused){Cancel();}
        private void OnDisable(){Cancel();}
        private void OnDestroy(){entity.Died-=Died;}
        public void Cancel(){StopAllCoroutines();Acting=false;foreach(var fx in transient)if(fx!=null)Destroy(fx);transient.Clear();}
        public bool Tick()
        {
            if(enemy.definition==null || enemy.target==null)return false;
            if(Boss)entity.unstoppableUntil=float.PositiveInfinity;
            if(!entity.IsAlive || !enemy.target.IsAlive)return Acting;
            if(entity.IsStunned || Time.time<entity.KnockedUntil){Cancel();return false;}
            if(Acting)return true;
            if(Time.time<nextChoice)return false;
            if(random==null)random=new DewRandom(enemy.encounter.run.seed^(uint)(enemy.definition.id.GetHashCode()+enemy.encounter.Spawned));
            float distance=Vector3.Distance(transform.position,enemy.target.transform.position);
            string[] suffixes=Boss?new[]{"Whirlwind","AuraExplosion","SummonSword","Swipe","Atk"}:
                enemy.definition.kind==ForestMonsterKind.SnowWolf?new[]{"Pounce","Atk"}:
                enemy.definition.kind==ForestMonsterKind.Scavenger?new[]{"Throw","Jump","Atk"}:
                enemy.definition.kind==ForestMonsterKind.IceElemental?new[]{"DoubleSwipe","IceBreaker","Atk"}:
                enemy.definition.kind==ForestMonsterKind.VikingWarrior?new[]{"SpawnSword","Atk"}:new[]{"Atk"};
            foreach(string suffix in suffixes)
            {
                var a=catalog.Ability(enemy.definition.id,suffix);if(a==null || cooldowns.TryGetValue(a.id,out var ready)&&Time.time<ready)continue;
                if(suffix=="AuraExplosion" && entity.Health/entity.maxHealth>.4444f)continue;
                if(suffix=="Jump" && distance>=5 || suffix=="Pounce" && (distance<3 || distance>6.5f))continue;
                if(suffix=="Atk" && distance>enemy.definition.range || suffix=="Whirlwind" && distance>10 || suffix=="Swipe" && distance>12)continue;
                if(suffix!="Atk" && random.NextFloat()>.6f)continue;
                Cast(suffix);break;
            }
            nextChoice=Time.time+.2f;return Acting;
        }
        public bool Cast(string suffix)
        {
            var a=catalog.Ability(enemy.definition.id,suffix);if(a==null || Acting || !entity.IsAlive || enemy.target==null || !enemy.target.IsAlive)return false;
            cooldowns[a.id]=Time.time+a.cooldown/Mathf.Max(.1f,enemy.difficultyAbilityRate);Acting=true;Casts++;LastAbility=a.id;
            StartCoroutine(Sequence(a,suffix));return true;
        }
        private void Play(SnowClip clip,float rate=1)
        {if(clip?.clip!=null)entity.visuals.PlaySkillTrim(clip.clip,clip.trim,Mathf.Max(.01f,rate*clip.speed));}
        private GameObject Fx(GameObject prefab,Vector3 position,Quaternion rotation,float lifetime=3,bool attach=false)
        {
            if(prefab==null)return null;var fx=Instantiate(prefab,position,rotation);if(attach)fx.transform.SetParent(transform,true);
            foreach(var ps in fx.GetComponentsInChildren<ParticleSystem>(true))ps.Play(false);
            transient.Add(fx);Destroy(fx,Mathf.Max(.1f,lifetime));return fx;
        }
        private void StopFx(GameObject fx){if(fx!=null){transient.Remove(fx);Destroy(fx);}}
        private bool Damage(SnowAttack a,Vector3 position,Quaternion rotation,int shapeIndex=0,bool allDirections=false)
        {
            if(!entity.IsAlive || !enemy.target.IsAlive)return false;
            Vector3 target=enemy.target.transform.position;
            bool inside=a.shapes.Length>shapeIndex?a.shapes[shapeIndex].Contains(target,position,rotation,enemy.target.GetComponent<CharacterController>()?.radius??.35f):Vector3.Distance(target,position)<=Mathf.Max(a.range,3);
            if(!inside)return false;
            if(Physics.Linecast(position+Vector3.up*.6f,target+Vector3.up*.6f,out var wall,~0,QueryTriggerInteraction.Ignore) && wall.collider.GetComponentInParent<CombatEntity>()==null)return false;
            float amount=enemy.EffectiveDamage*a.damageFactor;
            if(amount<=0)return false;
            bool cold=a.cold || a.id.Contains("LivingShards");
            enemy.target.Damage(amount,entity,cold?CombatElement.Cold:CombatElement.None);Hits++;
            Fx(a.Effect("hitEffect","fxHit","fxHit0"),target+Vector3.up*.7f,rotation);
            return true;
        }
        private IEnumerator Dash(Vector3 direction,float distance,float duration,SnowAttack damage=null)
        {
            bool hit=false;float elapsed=0;
            while(elapsed<duration && entity.IsAlive)
            {float dt=Mathf.Min(Time.deltaTime,duration-elapsed);elapsed+=dt;motor.Move(direction*(distance/Mathf.Max(.01f,duration)*dt));if(!hit && damage!=null)hit=Damage(damage,transform.position,Quaternion.LookRotation(direction));yield return null;}
        }
        private Vector3 Floor(Vector3 point)=>NavMesh.SamplePosition(point,out var hit,5,NavMesh.AllAreas)?hit.position:point;
        private IEnumerator Sequence(SnowAttack a,string suffix)
        {
            var direction=enemy.target.transform.position-transform.position;direction.y=0;if(direction.sqrMagnitude<.01f)direction=transform.forward;
            var rotation=Quaternion.LookRotation(direction);transform.rotation=rotation;direction=direction.normalized;
            var target=Floor(enemy.target.transform.position);float rate=Mathf.Max(.1f,enemy.AttackRate);
            Play(a.animation,rate);
            var warning=Fx(a.Effect("telegraph","fxTelegraph","fxAtkPrepareTelegraph"),suffix=="SpawnSword" || enemy.definition.kind==ForestMonsterKind.LivingShards?target:transform.position,rotation,a.windup+a.delay+2);
            Fx(a.Effect("startEffect","startEffectNoStop"),transform.position,rotation,Mathf.Max(2,a.windup+1),true);
            if(Boss && suffix=="Atk")
            {
                Play(a.Clip("animDash"),rate);Fx(a.Effect("fxDash"),transform.position,rotation,2,true);
                float distance=Mathf.Max(a.Value("dashMinDistance",2),Vector3.Distance(target,transform.position)+a.Value("dashLengthOffset"));
                yield return Dash(direction,distance,distance/Mathf.Max(1,a.Value("dashSpeed",12)*rate));
                Play(a.Clip("animAtkPrepare"),rate);StopFx(warning);warning=Fx(a.Effect("fxAtkPrepareTelegraph"),transform.position,rotation,2);
                yield return new WaitForSeconds(a.Value("atkPrepareDuration",.6f)/rate);StopFx(warning);Play(a.Clip("animAtkCast"),rate);
                var hit=catalog.Find("Ai_"+enemy.definition.id+"_Atk_Damage");if(hit!=null){yield return new WaitForSeconds(hit.delay/rate);Fx(hit.Effect("mainEffect"),transform.position,rotation);Damage(hit,transform.position,rotation);}
                yield return new WaitForSeconds(a.Value("postAttackDelay",1));
            }
            else if(suffix=="Whirlwind")
            {
                yield return new WaitForSeconds(a.windup);StopFx(warning);Play(a.Clip("animSpin"));
                var loop=Fx(a.Effect("startEffect"),transform.position,rotation,a.Value("duration",4)+1,true);
                float until=Time.time+a.Value("duration",4),next=Time.time;
                while(Time.time<until && entity.IsAlive)
                {var delta=enemy.target.transform.position-transform.position;delta.y=0;motor.Move(delta.normalized*(enemy.EffectiveMovementSpeed*Time.deltaTime));transform.Rotate(0,a.Value("spinSpeed",1400)*Time.deltaTime,0);if(Time.time>=next){Damage(a,transform.position,Quaternion.identity);next+=a.Value("tickInterval",.25f);}yield return null;}
                StopFx(loop);Fx(a.Effect("endEffect"),transform.position,rotation);Play(a.Clip("animSpinEnd"));yield return new WaitForSeconds(a.Value("postDelay",1));
            }
            else if(suffix=="Pounce")
            {yield return new WaitForSeconds(a.windup/rate);StopFx(warning);yield return Dash(direction,a.Value("distance",5.5f),a.Value("duration",.4f),a);}
            else if(suffix=="Jump")
            {StopFx(warning);yield return Dash(-direction,5,a.Value("duration",.275f));Fx(a.Effect("fxLand"),transform.position,rotation);yield return new WaitForSeconds(a.Value("afterLandDelay",.2f));}
            else if(suffix=="Throw")
            {
                yield return new WaitForSeconds(a.windup/rate);StopFx(warning);var fly=a.Effect("effectOnFly");
                if(fly!=null){var p=Instantiate(fly,transform.position+Vector3.up*.7f,rotation);p.AddComponent<CombatProjectile>().Initialize(entity,direction,a.Value("_initialSpeed",11),20,enemy.EffectiveDamage*a.damageFactor,a.Effect("effectOnEntity"));Projectiles++;}
            }
            else if(suffix=="SpawnSword")
            {
                yield return new WaitForSeconds(a.windup+a.Value("delay",.5f));StopFx(warning);
                var sword=catalog.Find("Ai_"+enemy.definition.id+"_Sword");if(sword!=null){Fx(sword.Effect("mainEffect","startEffect"),target,rotation);yield return new WaitForSeconds(sword.delay);Damage(sword,target,rotation);}
            }
            else if(suffix=="DoubleSwipe")
            {
                yield return new WaitForSeconds(a.windup);StopFx(warning);
                for(int i=0;i<(int)a.Value("swipeCount",2);i++){Fx(a.Effect("swipeEffects"+i),transform.position,rotation);Damage(a,transform.position,rotation,i);yield return Dash(direction,.5f,.125f);yield return new WaitForSeconds(.4f);}
            }
            else
            {
                yield return new WaitForSeconds((a.windup+a.delay)/rate);StopFx(warning);
                Vector3 origin=enemy.definition.kind==ForestMonsterKind.LivingShards?target:transform.position;
                if(suffix=="SummonSword")origin=target;
                Fx(a.Effect("mainEffect","fxAtk","mainEffectAfterDelay"),origin,rotation);Damage(a,origin,rotation);
                if(suffix=="IceBreaker" || suffix=="AuraExplosion")
                {
                    string instance=suffix=="IceBreaker"?"Ai_"+enemy.definition.id+"_IceBreaker_SubExplosion":"Ai_"+enemy.definition.id+"_AuraExplosion_AfterAtk";
                    var sub=catalog.Find(instance);int count=(int)a.Value(suffix=="IceBreaker"?"subExplosionCount":"afterAtkCount",0);
                    yield return new WaitForSeconds(a.Value(suffix=="IceBreaker"?"initDelay":"firstDelay",.5f));
                    for(int i=0;i<count && sub!=null;i++)
                    {var point=Floor(origin+direction*(a.Value("startSubExplosionDistance",0)+a.Value(suffix=="IceBreaker"?"perExplosionDistance":"distEachAtk",3)*(i+1)));Fx(sub.Effect("mainEffect","startEffect"),point,rotation);Damage(sub,point,rotation);yield return new WaitForSeconds(a.Value(suffix=="IceBreaker"?"perExplosionInterval":"interval",.15f));}
                }
            }
            StopFx(warning);yield return new WaitForSeconds(.2f);Acting=false;
        }
    }
}
