using System;
using System.Linq;
using UnityEngine;
namespace MZXFake.Gameplay
{
    public enum ForestBossMove { Attack, Blink, DelayedAtk, MainSkill, AltSkill, Spawn, SpecialAtk }
    [Serializable] public sealed class BossValue {public string key;public float value;}
    [Serializable] public sealed class BossAnimation
    {
        public AnimationClip clip;public float start,end,duration;public int ease;
        public void Play(MZXFake.Combat.CombatAnimation player,float overrideDuration=0)
        {if(clip!=null)player.PlaySkillTrim(clip,new Vector2(start,end),(end-start)/Mathf.Max(.01f,overrideDuration>0?overrideDuration:duration));}
    }
    [Serializable] public sealed class BossAnimationSet {public string key;public BossAnimation[] entries;}
    [Serializable] public sealed class BossEffect {public string key;public GameObject prefab;}
    [Serializable] public sealed class BossRange
    {
        public int shape;public float radius;public Vector2 size,offset;public Vector2[] points;
        public bool Contains(Vector3 position,Vector3 origin,Quaternion rotation,float padding=0)
        {
            var p=Quaternion.Inverse(rotation)*(position-origin);var q=new Vector2(p.x,p.z)-offset;
            if(shape==0)return q.sqrMagnitude<=(radius+padding)*(radius+padding);
            if(shape==1)return Mathf.Abs(q.x)<=size.x*.5f+padding && Mathf.Abs(q.y)<=size.y*.5f+padding;
            bool inside=false;
            for(int i=0,j=points.Length-1;i<points.Length;j=i++)
            {
                var a=points[i];var b=points[j];var edge=b-a;float t=Mathf.Clamp01(Vector2.Dot(q-a,edge)/Mathf.Max(.0001f,edge.sqrMagnitude));
                if((q-(a+t*edge)).sqrMagnitude<=padding*padding)return true;
                if((a.y>q.y)!=(b.y>q.y) && q.x<(b.x-a.x)*(q.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
            }
            return inside;
        }
    }
    [Serializable] public sealed class BossRangeEntry {public string key;public BossRange range;}
    [Serializable] public sealed class BossTriggerConfig
    {public float cooldown,channel,postDelay,range;public string instance;public BossAnimation[] start,end;}
    [Serializable] public sealed class BossAbility
    {
        public string id,source;public BossValue[] values;public BossEffect[] effects;public BossAnimationSet[] animations;public BossRangeEntry[] ranges;public BossTriggerConfig[] configs;public string[] summons;
        public float Value(string key,float fallback=0)=>values.FirstOrDefault(v=>v.key==key)?.value??fallback;
        public GameObject Effect(string key)=>effects.FirstOrDefault(e=>e.key==key)?.prefab;
        public BossAnimation[] Anim(string key)=>animations.FirstOrDefault(a=>a.key==key)?.entries;
        public BossRange Range(string key="range")=>ranges.FirstOrDefault(r=>r.key==key)?.range;
    }
    public sealed class ForestBossCatalog : ScriptableObject
    {
        public float startCooldown,delayedChance,attackDamage,abilityPower;
        public bool hardVariant;
        public BossAbility[] abilities;
        public BossAbility Ability(string suffix)=>abilities.First(a=>a.id=="Ai_Mon_Forest_BossDemon_"+suffix || a.id=="At_Mon_Forest_BossDemon_"+suffix);
        public BossAbility Trigger(ForestBossMove move)=>abilities.First(a=>a.id=="At_Mon_Forest_BossDemon_"+(move==ForestBossMove.Attack?"Atk":move.ToString()));
    }
}
