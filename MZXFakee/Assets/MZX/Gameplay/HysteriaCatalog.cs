using System;
using System.Linq;
using UnityEngine;
namespace MZXFake.Gameplay
{
    public sealed class HysteriaCatalog : ScriptableObject
    {
        public float channel,duration,interval,damageDelay,adFactor,damageScaling,healAD,healScaling,healThreshold,healAmp,procCoefficient;
        public float dashDistance,dashDuration,knockbackDistance,knockbackDuration,closeKnockbackMultiplier,closeKnockbackDistance,dropChance;
        public int forestLevelMin,forestLevelMax;
        public BossRange range;
        public BossEffect[] effects;
        public BossAnimationSet[] animations;
        public GameObject Effect(string key)=>effects.FirstOrDefault(e=>e.key==key)?.prefab;
        public void Animate(string key,MZXFake.Combat.CombatAnimation target,float durationOverride=0)
        {var row=animations.FirstOrDefault(a=>a.key==key);if(row?.entries.Length>0 && target!=null){var e=row.entries[0];target.PlaySkillTrimEased(e.clip,new Vector2(e.start,e.end),durationOverride>0?durationOverride:e.duration,e.ease);}}
    }
}
