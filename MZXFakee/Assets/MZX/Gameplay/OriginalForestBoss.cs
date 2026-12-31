using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    [RequireComponent(typeof(ForestEnemy))]
    public sealed class OriginalForestBoss : MonoBehaviour
    {
        public ForestBossCatalog catalog;
        public bool hardVariant;
        public bool Acting {get;private set;}
        public ForestBossMove CurrentMove {get;private set;}
        public int MainConfig {get;private set;}
        public int AltConfig {get;private set;}
        public int Casts {get;private set;}
        public int MissilesFired {get;private set;}
        public int TreesSpawned {get;private set;}
        public int LinesSpawned {get;private set;}
        public int SpecialSegments {get;private set;}
        public int SummonsSpawned {get;private set;}
        public int DamageAttempts {get;private set;}
        public int DamageHits {get;private set;}
        public int ActiveHazards=>hazards.Count(h=>h!=null);
        public int ActiveEffects=>effects.Count(e=>e!=null);
        public float CastAge {get;private set;}
        public readonly List<string> History=new List<string>();
        private ForestEnemy enemy;
        private CombatEntity entity;
        private CharacterController motor;
        private readonly float[] next=new float[7];
        private readonly List<GameObject> effects=new List<GameObject>();
        private readonly List<GameObject> hazards=new List<GameObject>();
        private readonly List<ForestEnemy> summons=new List<ForestEnemy>();
        private float summonLockUntil;
        private Vector3 targetPrevious,targetVelocity;
        private System.Random random;
        public CombatEntity Target=>enemy.target;
        public CombatEntity Entity=>entity;
        public float AttackDamage=>catalog.attackDamage*(enemy?.difficultyPower??1);
        public float DelayedChance=>catalog.delayedChance*(enemy.encounter?.run.flow?.difficulty?.Active?.specialSkillChanceMultiplier??1);
        public float AbilityPower=>catalog.abilityPower*(enemy?.difficultyPower??1);
        public bool Live=>isActiveAndEnabled && entity!=null && entity.IsAlive && Target!=null && Target.IsAlive;
        private void Awake()
        {
            enemy=GetComponent<ForestEnemy>();entity=GetComponent<CombatEntity>();motor=GetComponent<CharacterController>();entity.crowdControlImmune=true;
            random=new System.Random(unchecked((int)(enemy.encounter?.run.seed??170)+GetInstanceID()));entity.Died+=Dead;
        }
        private void Start()
        {if(enemy.encounter?.run.flow?.difficulty==null)hardVariant|=catalog.hardVariant;for(int i=0;i<next.Length;i++)next[i]=Time.time;next[(int)ForestBossMove.MainSkill]=Time.time+catalog.startCooldown;targetPrevious=Target!=null?Target.transform.position:Vector3.zero;}
        private void Update(){if(!Live && (Acting || ActiveHazards>0 || ActiveEffects>0))Cancel();effects.RemoveAll(e=>e==null);hazards.RemoveAll(h=>h==null);}
        private void Dead(CombatEntity e)=>Cancel();
        private void OnDisable()=>Cancel();
        private void OnDestroy(){if(entity!=null)entity.Died-=Dead;}
        public void Cancel()
        {
            StopAllCoroutines();Acting=false;CastAge=0;
            foreach(var h in hazards)if(h!=null){h.SetActive(false);Destroy(h);}hazards.Clear();
            foreach(var fx in effects)if(fx!=null){fx.SetActive(false);Destroy(fx);}effects.Clear();
            summons.Clear();summonLockUntil=0;
            if(entity?.visuals!=null)entity.visuals.locomotion=0;
        }
        public void Tick()
        {
            if(!Live){if(Acting||ActiveHazards>0||ActiveEffects>0)Cancel();return;}
            if(Time.deltaTime<=0)return;
            targetVelocity=(Target.transform.position-targetPrevious)/Time.deltaTime;targetVelocity.y=0;targetVelocity=Vector3.ClampMagnitude(targetVelocity,15);targetPrevious=Target.transform.position;
            if(Acting){CastAge+=Time.deltaTime;return;}
            var pool=hardVariant?new[]{ForestBossMove.Blink,ForestBossMove.Spawn,ForestBossMove.AltSkill,ForestBossMove.SpecialAtk}:new[]{ForestBossMove.Blink,ForestBossMove.DelayedAtk,ForestBossMove.MainSkill};
            foreach(var move in pool)
            {
                float chance=move==ForestBossMove.DelayedAtk?DelayedChance:move==ForestBossMove.SpecialAtk?.2f:1;
                if(random.NextDouble()<chance*Time.deltaTime && TryCast(move))return;
            }
            var delta=Target.transform.position-transform.position;delta.y=0;
            if(delta.magnitude<=catalog.Trigger(ForestBossMove.Attack).configs[0].range)TryCast(ForestBossMove.Attack);
        }
        public bool TryCast(ForestBossMove move,bool verification=false)
        {
            if(!Live || Acting || Time.deltaTime<=0 || (!verification && Time.time<next[(int)move]))return false;
            if(!verification)
            {
                if(move==ForestBossMove.SpecialAtk && (!hardVariant || entity.Health/entity.maxHealth>=.6f))return false;
                if(move==ForestBossMove.Spawn && summons.Count(s=>s!=null&&s.GetComponent<CombatEntity>().IsAlive)>catalog.Ability("Spawn").Value("initDestroyCount") && Time.time<summonLockUntil)return false;
                int config=move==ForestBossMove.MainSkill?MainConfig:move==ForestBossMove.AltSkill?AltConfig:0;
                if(Vector3.Distance(Target.transform.position,transform.position)>catalog.Trigger(move).configs[config].range)return false;
            }
            Acting=true;CurrentMove=move;CastAge=0;Casts++;History.Add(move+":"+(move==ForestBossMove.MainSkill?MainConfig:move==ForestBossMove.AltSkill?AltConfig:0));
            StartCoroutine(Cast(move));return true;
        }
        private IEnumerator Cast(ForestBossMove move)
        {
            int index=move==ForestBossMove.MainSkill?MainConfig:move==ForestBossMove.AltSkill?AltConfig:0;
            var trigger=catalog.Trigger(move);var config=trigger.configs[index];next[(int)move]=Time.time+config.cooldown/(move==ForestBossMove.Attack?enemy.AttackRate:enemy.difficultyAbilityRate);
            if(move==ForestBossMove.Spawn)transform.rotation=Quaternion.Euler(0,(Camera.main?.transform.eulerAngles.y??0)+180,0);
            else if(move!=ForestBossMove.SpecialAtk)Face(Predict(0),72000);
            int animationIndex=random.Next(0,Math.Max(1,config.start.Length));Play(config.start,animationIndex,0,entity.visuals);
            var castFx=Fx(trigger,"cast"+index,transform.position,transform.rotation,0,transform,config.channel);
            yield return Delay(config.channel/(move==ForestBossMove.Attack?enemy.AttackRate:1));
            StopFx(castFx);if(!Live)yield break;Play(config.end,animationIndex,0,entity.visuals);
            float started=Time.time;
            if(move==ForestBossMove.MainSkill)MainConfig=1-MainConfig;
            if(move==ForestBossMove.AltSkill)AltConfig=1-AltConfig;
            switch(move)
            {
                case ForestBossMove.Attack:yield return DashAttack(false);break;
                case ForestBossMove.DelayedAtk:yield return Delayed();break;
                case ForestBossMove.Blink:yield return Blink();break;
                case ForestBossMove.MainSkill:
                    if(index==0)yield return Missiles();else yield return Stomp();break;
                case ForestBossMove.AltSkill:
                    if(index==0)yield return Lines();else yield return BentStomp();break;
                case ForestBossMove.Spawn:yield return Summon();break;
                case ForestBossMove.SpecialAtk:yield return Special();break;
            }
            // Trigger post-delay and the instance's daze overlap in the original.
            yield return Delay(Mathf.Max(0,config.postDelay-(Time.time-started)));
            if(Live)Acting=false;
        }
        private IEnumerator Delay(float seconds)
        {float elapsed=0;while(elapsed<seconds && Live){yield return null;elapsed+=Time.deltaTime;}}
        private Vector3 Predict(float seconds)=>Target.transform.position+targetVelocity*seconds;
        private void Face(Vector3 point,float speed)
        {var d=point-transform.position;d.y=0;if(d.sqrMagnitude>.0001f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(d),speed*Time.deltaTime);}
        private static void Play(BossAnimation[] entries,int index=0,float duration=0,CombatAnimation visuals=null)
        {if(entries?.Length>0 && visuals!=null)entries[Mathf.Clamp(index,0,entries.Length-1)].Play(visuals,duration);}
        private void Anim(BossAbility a,string key,float duration=0,int index=0)=>Play(a.Anim(key),index,duration,entity.visuals);
        private GameObject Fx(BossAbility a,string key,Vector3 position,Quaternion rotation,float lifetime=3,Transform attach=null,float warningDuration=0)
        {
            var prefab=a.Effect(key);if(prefab==null)return null;
            var fx=Instantiate(prefab,position,rotation);if(attach!=null)fx.transform.SetParent(attach,true);
            effects.Add(fx);foreach(var telegraph in fx.GetComponentsInChildren<OriginalBossCastTelegraph>(true))telegraph.Setup(transform,rotation,warningDuration);foreach(var p in fx.GetComponentsInChildren<ParticleSystem>(true)){p.gameObject.SetActive(true);p.Play(false);}
            if(lifetime>0)Destroy(fx,lifetime);return fx;
        }
        private void StopFx(GameObject fx){if(fx==null)return;fx.SetActive(false);Destroy(fx);effects.Remove(fx);}
        private Vector3 Ground(Vector3 point)
        {
            if(NavMesh.SamplePosition(point,out var ground,2,NavMesh.AllAreas)){point.y=ground.position.y+.03f;return point;}
            var hits=Physics.RaycastAll(point+Vector3.up*20,Vector3.down,50,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<CombatEntity>()==null && Vector3.Dot(h.normal,Vector3.up)>.5f).OrderBy(h=>h.distance);
            if(hits.Any())point.y=hits.First().point.y+.03f;
            return point;
        }
        private Vector3 Node()
        {
            var area=enemy.area;
            if(area?.nodes?.Length>0)return Ground(area.nodes[random.Next(area.nodes.Length)]);
            return Ground(transform.position+Quaternion.Euler(0,(float)random.NextDouble()*360,0)*Vector3.forward*8);
        }
        internal bool Resolve(BossAbility a,BossRange range,Vector3 point,Quaternion rotation)
        {
            DamageAttempts++;bool hit=false;if(!Live||Time.deltaTime<=0)return false;
            foreach(var victim in CombatEntity.Active.ToArray())
            {
                if(victim==null || !victim.IsAlive || victim.faction==entity.faction || victim.isResource || !range.Contains(victim.transform.position,point,rotation,victim.GetComponent<CharacterController>()?.radius??0))continue;
                float health=victim.Health+victim.Shield;victim.Damage(AttackDamage*a.Value("damageAD")+AbilityPower*a.Value("damageAP"),entity);
                if(victim.Health+victim.Shield>=health)continue;
                hit=true;DamageHits++;var direction=victim.transform.position-point;direction.y=0;
                if(a.Value("doKnockback")>0 || a.id.EndsWith("MainSkill_Stomp") || a.id.EndsWith("MainSkill_Stomp_Tree"))
                    victim.Knockback(direction,a.Value("knockback.distance",a.Value("knockbackSettings.distance",1)),a.Value("knockback.duration",a.Value("knockbackSettings.duration",.3f)));
                float lift=a.Value("knockupAmount");if(lift>0 && victim.visuals?.animator!=null)(victim.GetComponent<BossKnockupVisual>()??victim.gameObject.AddComponent<BossKnockupVisual>()).Lift(lift);
                Fx(a,a.Effect("hitEffect")!=null?"hitEffect":"fxHit",victim.transform.position+Vector3.up*.5f,rotation,2);
            }
            return hit;
        }
        private IEnumerator DashAttack(bool delayed)
        {
            var a=catalog.Ability("Atk");var range=delayed?catalog.Ability("DelayedAtk").Range("delayedAtkRange"):a.Range();
            var forward=transform.forward;float duration=a.Value("dash.duration"),distance=delayed?catalog.Ability("DelayedAtk").Value("delayedAtkDashDis"):a.Value("dash.distance");
            Fx(a,"mainEffect",transform.position,transform.rotation,2);float elapsed=0,previous=0;bool hit=false;
            while(elapsed<duration && Live)
            {
                elapsed=Mathf.Min(duration,elapsed+Time.deltaTime);float t=elapsed/duration,eased=1-(1-t)*(1-t);var old=transform.position;
                var flags=motor.Move(forward*distance*(eased-previous));previous=eased;
                // Sweep samples prevent a fast dash from skipping narrow targets.
                float travelled=Vector3.Distance(old,transform.position);int steps=Mathf.Max(1,Mathf.CeilToInt(travelled/.25f));
                if(!hit)for(int n=0;n<=steps;n++)if(Resolve(a,range,Vector3.Lerp(old,transform.position,(float)n/steps),transform.rotation)){hit=true;break;}
                if((flags&CollisionFlags.Sides)!=0)break;yield return null;
            }
        }
        private IEnumerator Delayed()
        {
            var a=catalog.Ability("DelayedAtk");int index=random.Next(0,Math.Max(1,a.Anim("startAnim")?.Length??0));float duration=a.Value("channel.duration");
            Anim(a,"startAnim",duration,index);var charge=Fx(a,"chargeEffect",transform.position,transform.rotation,0,transform);var targetFx=Fx(a,"fxTelegraphOnTarget",Ground(Target.transform.position),Quaternion.identity,0,Target.transform);
            float elapsed=0;while(elapsed<duration && Live){Face(Predict(0),360);yield return null;elapsed+=Time.deltaTime;}
            StopFx(charge);StopFx(targetFx);if(!Live)yield break;Face(Predict(0),72000);Anim(a,"endAnim",0,index);yield return DashAttack(true);yield return Delay(a.Value("postDelay"));
        }
        private IEnumerator Blink()
        {
            var a=catalog.Ability("Blink");var end=Predict(1);end.y=transform.position.y;var delta=end-transform.position;
            if(delta.magnitude>16)delta=delta.normalized*16;
            if(NavMesh.SamplePosition(transform.position,out var start,2,NavMesh.AllAreas) && NavMesh.SamplePosition(transform.position+delta,out var goal,2,NavMesh.AllAreas))
            {end=NavMesh.Raycast(start.position,goal.position,out var wall,NavMesh.AllAreas)?wall.position:goal.position;delta=end-transform.position;delta.y=0;}
            Face(transform.position+delta,72000);Fx(a,"startEffect",transform.position,transform.rotation,2);
            float elapsed=0,previous=0,duration=a.Value("duration");
            while(elapsed<duration && Live){elapsed=Mathf.Min(duration,elapsed+Time.deltaTime);float t=elapsed/duration,ease=1-(1-t)*(1-t);var flags=motor.Move(delta*(ease-previous));previous=ease;if((flags&CollisionFlags.Sides)!=0)break;yield return null;}
        }
        private void Hazard(BossAbility a,Vector3 position,Quaternion rotation,bool tree=false,bool line=false)
        {
            var h=new GameObject(a.id);h.transform.SetPositionAndRotation(Ground(position),rotation);hazards.Add(h);
            h.AddComponent<ForestBossHazard>().Initialize(this,a);
            if(tree)TreesSpawned++;if(line)LinesSpawned++;
        }
        internal void RemoveHazard(GameObject h)=>hazards.Remove(h);
        internal GameObject HazardFx(BossAbility a,string key,Vector3 p,Quaternion r,float life=3)=>Fx(a,key,p,r,life,null,key=="fxReady"||key=="fxTelegraph"?a.Value("damageDelay"):0);
        private IEnumerator Missiles()
        {
            var a=catalog.Ability("MainSkill_SpawnMissiles");var projectile=catalog.Ability("MainSkill_SpawnMissiles_Missile");Fx(a,"startEffect",transform.position,transform.rotation,2);yield return Delay(a.Value("initialDelay"));
            for(int w=0;w<a.Value("waves") && Live;w++)
            {
                Anim(a,"eachWaveAnim");Fx(a,"spawnEffect",transform.position,transform.rotation,2);
                int count=(int)(a.Value("perWaveMissileCountStart")+a.Value("perWaveMissileCountAdded")*w);float start=(float)random.NextDouble()*360;
                for(int i=0;i<count;i++)
                {
                    var rotation=Quaternion.Euler(0,start+360f*i/count,0);var h=new GameObject(projectile.id);h.transform.SetPositionAndRotation(transform.position+rotation*Vector3.forward*projectile.Value("startInFrontDistance")+Vector3.up*.5f,rotation);hazards.Add(h);
                    h.AddComponent<ForestBossMissile>().Initialize(this,projectile);MissilesFired++;
                }
                yield return Delay(a.Value("waveInterval"));
            }
            yield return Delay(a.Value("postDelay"));
        }
        private IEnumerator Stomp()
        {
            var a=catalog.Ability("MainSkill_Stomp");var tree=catalog.Ability("MainSkill_Stomp_Tree");Fx(a,"startEffect",transform.position,transform.rotation,3);Resolve(a,a.Range(),transform.position,transform.rotation);
            for(int w=0;w<a.Value("waves") && Live;w++)
            {
                int count=(int)a.Value("perWaveTreeCount");
                for(int i=0;i<count && Live;i++)
                {var point=i==0?Predict(0):i==count-1?Predict(tree.Value("damageDelay")):Node()+Quaternion.Euler(0,(float)random.NextDouble()*360,0)*Vector3.forward*(float)random.NextDouble()*1.5f;Hazard(tree,point,Quaternion.identity,true);yield return Delay(a.Value("treeInterval"));}
                yield return Delay(a.Value("waveInterval"));
            }
        }
        private IEnumerator Lines()
        {
            var a=catalog.Ability("AltSkill_LineAtk_Spawner");var line=catalog.Ability("AltSkill_LineAtk");Fx(a,"startEffect",transform.position,transform.rotation,2);yield return Delay(a.Value("startDelay"));
            for(int w=0;w<a.Value("waves") && Live;w++)
            {
                Anim(a,"eachWaveAnim");Fx(a,"fxSpawn",transform.position,transform.rotation,2);int count=(int)a.Value("perWaveCount");
                for(int i=0;i<count;i++)
                {var point=i==0?Predict(0):i==count-1?Predict(line.Value("damageDelay")):Node();var rotation=transform.rotation*(i<count/2?Quaternion.Euler(0,random.NextDouble()<.5?-90:90,0):Quaternion.identity);Hazard(line,point,rotation,false,true);}
                yield return Delay(a.Value("waveInterval"));
            }
            yield return Delay(a.Value("postDelay"));
        }
        private IEnumerator BentStomp()
        {
            var a=catalog.Ability("AltSkill_Stomp");var tree=catalog.Ability("AltSkill_Stomp_Tree");
            for(int w=0;w<a.Value("stompCount") && Live;w++)
            {
                Anim(a,"readyAnim");var ready=Fx(a,"fxStompReady",transform.position,transform.rotation,0,transform);var mark=Fx(a,"fxTarget",Ground(Target.transform.position),Quaternion.identity,0,Target.transform);
                float elapsed=0;while(elapsed<a.Value("rotDuration") && Live)
                {float distance=Vector3.Distance(transform.position,Target.transform.position);Face(Predict(.5f),a.Value("rotSpeed")*Mathf.Lerp(a.Value("maxRotSpeedMult"),a.Value("minRotSpeedMult"),distance/a.Value("rotDistanceThreshold")));yield return null;elapsed+=Time.deltaTime;}
                StopFx(ready);StopFx(mark);if(!Live)yield break;Anim(a,"stompAnim");Fx(a,"fxStomp",transform.position,transform.rotation,2);
                Resolve(a,new BossRange{shape=0,radius=a.Value("radius")},transform.position,transform.rotation);
                var p0=transform.position;var d=Predict(0)-p0;d.y=0;d.Normalize();var p2=p0+d*a.Value("distance");var side=Vector3.Cross(Vector3.up,d);
                float max=a.Value("distance")*.5f*Mathf.Tan(Mathf.Clamp(a.Value("maxBendAngle"),0,89)*Mathf.Deg2Rad);var p1=(p0+p2)*.5f+side*Mathf.Clamp(a.Value("bendPower"),-max,max);var placed=new List<Vector3>();
                for(int i=0;i<a.Value("treeCount") && Live;i++)
                {
                    float t=Mathf.Clamp01(i/Mathf.Max(1,a.Value("treeCount")-1)+(float)random.NextDouble()*.1f-.05f),u=1-t;var center=u*u*p0+2*u*t*p1+t*t*p2;var tangent=(2*u*(p1-p0)+2*t*(p2-p1)).normalized;var normal=Vector3.Cross(Vector3.up,tangent);
                    float width=Mathf.Lerp(a.Value("startWidth"),a.Value("endWidth"),Mathf.Pow(t,a.Value("spreadCurve")));Vector3? point=null;
                    for(int tries=0;tries<30;tries++){var candidate=Ground(center+normal*((float)random.NextDouble()-.5f)*width);if(placed.All(p=>Vector3.Distance(p,candidate)>=a.Value("treeRadius")*2)){point=candidate;break;}}
                    if(point.HasValue){placed.Add(point.Value);Hazard(tree,point.Value,Quaternion.identity,true);yield return Delay(a.Value("treeInterval"));}
                }
                yield return Delay(a.Value("stompAfterDelay"));
            }
        }
        private IEnumerator Summon()
        {
            var a=catalog.Ability("Spawn");var fx=Fx(a,"startEffectNoStop",transform.position,transform.rotation,0,transform);int count=a.summons.Length+Mathf.RoundToInt(1+a.Value("summonBonusCount"));summons.Clear();
            for(int i=0;i<count && Live;i++)
            {var s=enemy.encounter.SpawnSummon(a.summons[i%a.summons.Length],enemy.area,(int)a.Value("summonBonusLevel"));summons.Add(s);SummonsSpawned++;yield return Delay(a.Value("summonInterval"));}
            summonLockUntil=Time.time+a.Value("maxDestroyStallTime");yield return Delay(a.Value("postDelayAfterSummon"));StopFx(fx);
        }
        private IEnumerator Special()
        {
            var a=catalog.Ability("SpecialAtk");Anim(a,"startAnim");var charge=Fx(a,"fxCharged",transform.position,transform.rotation,0,transform);Fx(a,"startEffect",transform.position,transform.rotation,2);
            float elapsed=0;while(elapsed<a.Value("duration") && Live){Face(Predict(a.Value("postDelay")),Mathf.Lerp(a.Value("rotStartSpeed"),a.Value("rotMaxSpeed"),elapsed/a.Value("duration")));yield return null;elapsed+=Time.deltaTime;}
            var rotation=transform.rotation;var point=transform.position;Fx(a,"fxTelegraph",point,rotation,2);yield return Delay(a.Value("postDelay"));StopFx(charge);if(!Live)yield break;Anim(a,"endAnim");Fx(a,"fxEnd",point,rotation,3);
            for(int i=0;i<a.Value("spawnCount") && Live;i++){Hazard(catalog.Ability("SpecialAtk_Instance"),point+rotation*Vector3.forward*a.Value("spawnDistance")*i,rotation);SpecialSegments++;yield return Delay(a.Value("spawnInterval"));}
        }
    }
    public sealed class ForestBossHazard : MonoBehaviour
    {
        private OriginalForestBoss owner;private BossAbility ability;private float age;private bool resolved;private GameObject warning;
        public float Age=>age;
        public void Initialize(OriginalForestBoss boss,BossAbility data)
        {owner=boss;ability=data;warning=owner.HazardFx(data,data.Effect("fxReady")!=null?"fxReady":data.Effect("fxTelegraph")!=null?"fxTelegraph":"startEffect",transform.position,transform.rotation,data.Value("damageDelay")+2);}
        private void Update()
        {
            if(owner==null||!owner.Live){Destroy(gameObject);return;}if(Time.deltaTime<=0)return;age+=Time.deltaTime;
            if(!resolved && age>=ability.Value("damageDelay"))
            {resolved=true;if(warning!=null && ability.Effect("mainEffectAfterDelay")!=null){warning.SetActive(false);Destroy(warning);}owner.HazardFx(ability,"mainEffectAfterDelay",transform.position,transform.rotation,3);owner.Resolve(ability,ability.Range(),transform.position,transform.rotation);Destroy(gameObject);}
        }
        private void OnDestroy(){if(owner!=null)owner.RemoveHazard(gameObject);}
    }
    public sealed class ForestBossMissile : MonoBehaviour
    {
        private OriginalForestBoss owner;private BossAbility ability;private float speed,travelled;private GameObject visual;
        public float Speed=>speed;
        public float Travelled=>travelled;
        public void Initialize(OriginalForestBoss boss,BossAbility data)
        {owner=boss;ability=data;speed=data.Value("_initialSpeed");visual=owner.HazardFx(data,"effectOnFly",transform.position,transform.rotation,0);if(visual!=null)visual.transform.SetParent(transform,true);}
        private void Update()
        {
            if(owner==null||!owner.Live){Destroy(gameObject);return;}if(Time.deltaTime<=0)return;
            float dt=Time.deltaTime;float newSpeed=Mathf.MoveTowards(speed,ability.Value("_targetSpeed"),ability.Value("_acceleration")*dt);float dis=(speed+newSpeed)*.5f*dt;speed=newSpeed;dis=Mathf.Min(dis,ability.Value("endDistance")-travelled);
            var from=transform.position;var to=from+transform.forward*dis;
            foreach(var victim in CombatEntity.Active.ToArray())
            {
                if(victim==null||!victim.IsAlive||victim.faction==owner.Entity.faction||victim.isResource)continue;
                var p=victim.transform.position+Vector3.up*.5f;var delta=to-from;float t=Mathf.Clamp01(Vector3.Dot(p-from,delta)/Mathf.Max(.0001f,delta.sqrMagnitude));float radius=ability.Value("collisionRadius")+(victim.GetComponent<CharacterController>()?.radius??0);
                if((p-Vector3.Lerp(from,to,t)).sqrMagnitude>radius*radius)continue;
                victim.Damage(owner.AbilityPower*ability.Value("damageAP"),owner.Entity);owner.HazardFx(ability,"effectOnEntity",victim.transform.position+Vector3.up*.5f,transform.rotation,2);Destroy(gameObject);return;
            }
            travelled+=dis;transform.position=to;if(travelled>=ability.Value("endDistance"))Destroy(gameObject);
        }
        private void OnDestroy(){if(visual!=null)Destroy(visual);if(owner!=null)owner.RemoveHazard(gameObject);}
    }
    public sealed class BossKnockupVisual : MonoBehaviour
    {
        private Transform model;private Vector3 original;private float elapsed,amount;
        public void Lift(float strength){if(model==null){model=GetComponent<CombatEntity>().visuals.animator.transform;original=model.localPosition;}elapsed=0;amount=strength*.25f;}
        private void Update(){if(model==null||Time.deltaTime<=0)return;elapsed+=Time.deltaTime;model.localPosition=original+Vector3.up*(Mathf.Sin(Mathf.Clamp01(elapsed/.6f)*Mathf.PI)*amount);if(elapsed>=.6f){model.localPosition=original;model=null;}}
        private void OnDisable(){if(model!=null)model.localPosition=original;model=null;}
    }
}
