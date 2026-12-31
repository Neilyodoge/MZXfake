using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MZXFake.Combat;

namespace MZXFake.Gameplay
{
    // Each cast retains its own bonus and target set, including delayed projectiles.
    public sealed class GemCast
    {
        internal sealed class Activation{public DreamItem item;public bool bonus;public HashSet<CombatEntity> targets=new HashSet<CombatEntity>();}
        internal readonly List<Activation> gems=new List<Activation>();
        internal readonly GemRuntime runtime;
        public readonly int slot;
        internal readonly float began=Time.time;
        private bool completed;
        public GemCast(GemRuntime r,int socket)
        {
            runtime=r;slot=socket;
            foreach(var item in r.progression.Gems(socket).ToArray())
            {
                var a=new Activation{item=item};var kind=r.Def(item).kind;
                if((kind==GemKind.Shatter || kind==GemKind.Talc || kind==GemKind.Rejuvenation) && r.Ready(item))
                {a.bonus=true;r.Use(item);r.Fx(item,"castEffect",r.Owner);}
                gems.Add(a);
            }
        }
        public void Complete(){if(completed)return;completed=true;runtime.OnCast(this);}
        internal bool Valid(Activation a)=>runtime.Valid(a.item) && a.item.slot==slot;
        public void Modify(CombatEntity target,ref float amount,ref CombatElement element,ref bool critical)
        {
            float flat=0,multiplier=1;
            if(gems.Any(a=>Valid(a) && runtime.Def(a.item).kind==GemKind.Sulfur))element=CombatElement.Fire;
            foreach(var a in gems)
            {
                if(!Valid(a))continue;var item=a.item;var d=runtime.Def(item);bool amplified=false;
                switch(d.kind)
                {
                    case GemKind.Sulfur:element=CombatElement.Fire;multiplier*=1+runtime.V(item,"ampAmount");amplified=true;break;
                    case GemKind.Confidence:
                        if(Vector2.Distance(new Vector2(runtime.Owner.transform.position.x,runtime.Owner.transform.position.z),new Vector2(target.transform.position.x,target.transform.position.z))<=d.radius+(target.GetComponent<CharacterController>()?.radius??.4f)){multiplier*=1+runtime.progression.GemValue(item);amplified=true;}break;
                    case GemKind.Lethality:if(target.Health/target.maxHealth>=d.healthThreshold){multiplier*=1+runtime.progression.GemValue(item);amplified=true;}break;
                    case GemKind.Contempt:
                        float strength=Mathf.Clamp01(1-(target.Health/target.maxHealth-runtime.C(item,"maxAmpThreshold"))/(1-runtime.C(item,"maxAmpThreshold")));
                        multiplier*=1+runtime.V(item,"amp")*strength;critical|=strength>runtime.C(item,"critStrengthThreshold");break;
                    case GemKind.Bleak:if(target.IsStunned || (target.Elements?.ColdStacks??0)>0){multiplier*=1+runtime.V(item,"dmgAmp");amplified=true;}break;
                    case GemKind.Shatter:if(a.bonus){multiplier*=1+runtime.V(item,element==CombatElement.Light?"dmgAmpLight":"dmgAmp");amplified=true;}break;
                    case GemKind.Talc:if(a.bonus && a.targets.Add(target)){flat+=runtime.V(item,"addedDamage");amplified=true;}break;
                }
                if(amplified){critical=true;runtime.Fx(item,"hitEffect",target);}
            }
            amount=(amount+flat)*multiplier;
        }
        public float AmplifyHeal(float amount)
        {
            foreach(var a in gems)
            {
                if(!Valid(a))continue;var d=runtime.Def(a.item);
                if(d.kind==GemKind.Guidance)amount*=1+runtime.V(a.item,"healAmp");
                if(d.kind==GemKind.Glass)amount*=1+runtime.V(a.item,"healAmpPerColdSkill")*runtime.ColdSkills(a.item);
            }
            return amount;
        }
        public void AfterHeal(CombatEntity target,float overheal)
        {
            foreach(var a in gems)
            {
                if(!Valid(a))continue;var d=runtime.Def(a.item);
                if(d.kind==GemKind.Love)runtime.Love(a.item,target);
                if(d.kind==GemKind.Guidance && overheal>0)runtime.Barrier(a.item,overheal*runtime.C(a.item,"shieldRatio"),runtime.C(a.item,"shieldDuration"));
            }
        }
        public void AfterShield(CombatEntity target)
        {foreach(var a in gems)if(Valid(a) && runtime.Def(a.item).kind==GemKind.Love)runtime.Love(a.item,target);}
        public void AfterHit(CombatEntity target,float amount,CombatElement element,float proc)
        {
            foreach(var a in gems)
            {
                if(!Valid(a))continue;var item=a.item;var d=runtime.Def(item);
                if(d.kind==GemKind.Rigidity)
                {runtime.Barrier(item,runtime.V(item,"shieldAmount")*(element==CombatElement.Cold?runtime.C(item,"coldDamageMultiplier"):1)*Mathf.Pow(Mathf.Clamp01(proc),runtime.C(item,"procCoefficientPower")),runtime.C(item,"shieldDuration"));runtime.Fx(item,"giveShieldEffect",runtime.Owner);}
                if(d.kind==GemKind.Rejuvenation && a.bonus && Time.time-began<runtime.C(item,"duration",1.5f))
                {runtime.Owner.Heal(amount*runtime.V(item,"conversionRatio"),this);runtime.Fx(item,"healEffect",runtime.Owner);}
                if(d.kind==GemKind.NightSky)runtime.NightSky(item,element,proc);
                if(d.kind==GemKind.Quicksilver && element==CombatElement.Fire)runtime.Buff(item,"speedAmount");
            }
        }
    }

    public sealed class GemRuntime : MonoBehaviour
    {
        public MemoryProgression progression;
        public CombatEntity Owner=>progression.Combat.GetComponent<CombatEntity>();
        private sealed class BuffState{public int id;public float start,end,haste,speed,crit,ad,heal;public bool decay;public int ticks;public float nextTick,interval;public GemCast cast;}
        private readonly Dictionary<int,BuffState> buffs=new Dictionary<int,BuffState>();
        private readonly Dictionary<int,float> cooldowns=new Dictionary<int,float>();
        private readonly Dictionary<int,float> glassCache=new Dictionary<int,float>(),coldCacheTime=new Dictionary<int,float>();
        private readonly Dictionary<int,int> coldCacheCount=new Dictionary<int,int>();
        private readonly HashSet<int> visited=new HashSet<int>();
        private bool glassHealing;
        public bool Valid(DreamItem g)=>g!=null && progression.items.Contains(g) && g.isGem && g.slot>=0;
        public GemDefinition Def(DreamItem g)=>progression.catalog.gems[g.definition];
        public float V(DreamItem g,string name)=>Def(g).parameters?.FirstOrDefault(p=>p.name==name)?.value.Evaluate(g.quality,progression.Combat)??0;
        public float C(DreamItem g,string name,float fallback=0)=>Def(g).constants?.FirstOrDefault(p=>p.name==name)?.value??fallback;
        public GemCast Begin(int slot)=>new GemCast(this,slot);
        public float Remaining(DreamItem g)=>Mathf.Max(0,(cooldowns.TryGetValue(g.id,out var t)?t:0)-Time.time);
        public bool Ready(DreamItem g)=>Remaining(g)<=0;
        public void Use(DreamItem g){cooldowns[g.id]=Time.time+V(g,"cooldownTime");}
        public void ReduceGemCooldowns(int slot,float ratio)
        {foreach(var g in progression.Gems(slot))cooldowns[g.id]=Time.time+Remaining(g)*(1-Mathf.Clamp01(ratio));}
        public void Fx(DreamItem g,string name,CombatEntity target)
        {
            var fx=Def(g).visuals?.FirstOrDefault(v=>v.name==name)?.prefab;
            if(fx==null && name=="hitEffect")fx=Def(g).impact;
            if(fx!=null)CombatEffects.Spawn(fx,target.transform.position+Vector3.up*.7f,Quaternion.identity,3);
        }
        private BuffState State(DreamItem g)
        {if(!buffs.TryGetValue(g.id,out var b)){b=new BuffState{id=g.id};buffs[g.id]=b;}return b;}
        public void Buff(DreamItem g,string field)
        {
            var b=State(g);b.start=Time.time;b.end=Time.time+C(g,"duration");float value=V(g,field);
            if(field=="hasteAmount")b.haste=value;if(field=="speedAmount"){b.speed=value;b.decay=C(g,"isDecay")>0;}
            if(field=="critBonus")b.crit=value;
            Fx(g,"statusEffect",Owner);
        }
        private IEnumerable<BuffState> Active=>buffs.Values.Where(b=>Time.time<b.end && progression.items.Any(g=>g.id==b.id && g.slot>=0));
        public float Haste=>Active.Sum(b=>b.haste);
        public float CriticalBonus=>Active.Sum(b=>b.crit);
        public float ADBonus=>Active.Sum(b=>b.ad);
        public float Speed=>Active.Sum(b=>b.speed*(b.decay?Mathf.Clamp01((b.end-Time.time)/(b.end-b.start)):1));
        public float FireAmplification=>progression.items.Where(g=>Valid(g) && Def(g).kind==GemKind.Sulfur).Sum(g=>V(g,"fireAmpBonus"));
        public void Love(DreamItem g,CombatEntity target)
        {
            var runtime=target.GemEffects;if(runtime==null){var buff=target.GetComponent<GemAllyBuff>()??target.gameObject.AddComponent<GemAllyBuff>();buff.Apply(V(g,"bonusAmount"),C(g,"duration"));Fx(g,"statusEffect",target);return;}
            var b=runtime.State(g);b.start=Time.time;b.end=Time.time+C(g,"duration");b.haste=b.speed=V(g,"bonusAmount")*(target==Owner?1-C(g,"selfReduction"):1);
            Fx(g,"statusEffect",target);
        }
        public void Barrier(DreamItem g,float amount,float duration)
        {(Owner.GetComponent<GemBarrier>()??Owner.gameObject.AddComponent<GemBarrier>()).Add(g.id,amount,duration);}
        public int ColdSkills(DreamItem g)
        {
            if(!coldCacheTime.TryGetValue(g.id,out var time) || Time.time-time>=C(g,"coldSkillCacheInterval",2))
            {coldCacheTime[g.id]=Time.time;coldCacheCount[g.id]=Enumerable.Range(1,2).Count(s=>progression.Equipped(s)!=null && (progression.catalog.memories[progression.Equipped(s).definition].element==CombatElement.Cold || progression.catalog.memories[progression.Equipped(s).definition].kind==MemoryKind.IceBlock));}
            return coldCacheCount[g.id];
        }
        public void OnCast(GemCast cast)
        {
            foreach(var a in cast.gems)
            {
                if(!cast.Valid(a))continue;var g=a.item;var kind=Def(g).kind;
                if(kind==GemKind.Wind)Buff(g,"hasteAmount");
                if(kind==GemKind.Quicksilver)Buff(g,"speedAmount");
                if(kind==GemKind.Composure)Buff(g,"critBonus");
                if(kind==GemKind.Insatiable)
                {var b=State(g);b.start=Time.time;b.end=Time.time+C(g,"duration");b.ad=V(g,"bonusAttackDamagePercentage");b.heal=V(g,"healAmount");b.cast=cast;Fx(g,"statusEffect",Owner);}
                if(kind==GemKind.Regeneration && InCombat)
                {var b=State(g);b.interval=C(g,"tickInterval");b.nextTick=Time.time+b.interval;b.ticks=Mathf.RoundToInt(C(g,"totalTicks"));b.heal=V(g,"healPerTick");b.cast=cast;b.start=Time.time;b.end=float.PositiveInfinity;Fx(g,"statusEffect",Owner);}
                if(kind==GemKind.Purity && Ready(g))
                {int count=Enum.GetValues(typeof(CombatElement)).Cast<CombatElement>().Count(e=>e!=CombatElement.None && (Owner.Elements?.Stacks(e)??0)>0);if(count>0){Owner.Elements.Clear();Owner.Heal(V(g,"healPerElemental")*count,cast);Use(g);Fx(g,"fxHealEffect",Owner);}}
            }
        }
        public bool InCombat=>CombatEntity.Active.Any(e=>e!=Owner && e.IsAlive && e.faction!=Owner.faction);
        public void Taken(CombatEntity from,float amount)
        {
            if(!Owner.IsAlive || from==null || from.faction==Owner.faction)return;
            foreach(var g in progression.items.Where(Valid).ToArray())
            {
                var kind=Def(g).kind;
                if(kind==GemKind.Composure && buffs.TryGetValue(g.id,out var b))b.end=0;
                if(kind==GemKind.Blood && Owner.Health/Owner.maxHealth<=C(g,"activateHealthThreshold") && Ready(g) && g.quality>10)
                {int sacrificed=Mathf.Min(80,g.quality-10);g.quality-=sacrificed;Owner.Heal(Owner.maxHealth*C(g,"healMaxHpRatio")*sacrificed/C(g,"sacrificedQuality"));Use(g);Fx(g,"fxActivate",Owner);progression.Refresh();}
            }
        }
        public void ShieldReceived(float amount)
        {
            if(glassHealing || !InCombat)return;
            glassHealing=true;
            try{foreach(var g in progression.items.Where(Valid).Where(g=>Def(g).kind==GemKind.Glass))
            {float total=(glassCache.TryGetValue(g.id,out var old)?old:0)+amount*V(g,"healByShieldRatio");if(total>1){Owner.Heal(total);Fx(g,"fxHeal",Owner);total=0;}glassCache[g.id]=total;}}
            finally{glassHealing=false;}
        }
        public void OwnerHit(CombatElement element,float proc,float attackStrength)
        {
            if(element==CombatElement.Light)foreach(var g in progression.items.Where(Valid).Where(g=>Def(g).kind==GemKind.Flow).ToArray())
            {float ratio=V(g,"reduceRatio")*Mathf.Clamp01(proc)*(g.slot==3?C(g,"ultRatio"):1);progression.ReduceCooldownRatio(g.slot,ratio);Fx(g,"reduceCooldownEffect",Owner);}
            if(attackStrength>0)foreach(var b in Active.Where(b=>b.ad>0).ToArray())Owner.Heal(b.heal*attackStrength,b.cast);
        }
        public void NightSky(DreamItem g,CombatElement element,float proc)
        {
            var b=State(g);b.start=Time.time;b.end=Time.time+C(g,"duration");float max=V(g,element==CombatElement.Dark?"maxAtkSpdDark":"maxAtkSpdNormal");
            if(b.haste<=max)b.haste=Mathf.MoveTowards(b.haste,max,V(g,"perHitAtkSpd")*(C(g,"useProcCoefficient")>0?Mathf.Clamp01(proc):1));Use(g);
        }
        public void RoomEntered(int node)
        {
            ClearEffects();bool first=visited.Add(node);
            if(!first || !progression.flow.HasStarted || node==0)return;
            foreach(var g in progression.items.Where(Valid).Where(g=>Def(g).kind==GemKind.Adventure).ToArray())
            {var others=progression.Gems(g.slot).Where(x=>x!=g).ToArray();if(others.Length>0)others[UnityEngine.Random.Range(0,others.Length)].quality+=Mathf.RoundToInt(V(g,"upgradeGemAmount"));progression.flow.AddGold(Mathf.RoundToInt(V(g,"goldAmount")));Fx(g,"fxReward",Owner);}
        }
        public void Forget(int id){buffs.Remove(id);glassCache.Remove(id);coldCacheTime.Remove(id);coldCacheCount.Remove(id);Owner.GetComponent<GemBarrier>()?.Remove(id);}
        public void ClearEffects(){buffs.Clear();glassCache.Clear();coldCacheTime.Clear();coldCacheCount.Clear();Owner.GetComponent<GemBarrier>()?.Clear();}
        public void ResetRun(){ClearEffects();cooldowns.Clear();visited.Clear();}
        private void Update()
        {
            if(progression==null || progression.flow.run.round==null)return;
            if(!Owner.IsAlive){ClearEffects();return;}
            foreach(var b in Active.ToArray())if(b.ticks>0 && Time.time>b.nextTick)
            {b.nextTick=Time.time+b.interval;b.ticks--;Owner.Heal(b.heal,b.cast);if(b.ticks==0)b.end=0;}
            foreach(var key in buffs.Keys.ToArray())if(!progression.items.Any(g=>g.id==key && g.slot>=0) || Time.time>=buffs[key].end)buffs.Remove(key);
        }
    }
}
