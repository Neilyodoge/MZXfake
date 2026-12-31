using System;
using UnityEngine;
using MZXFake.Combat;

namespace MZXFake.Gameplay
{
    [Serializable] public sealed class OriginalScaling
    {
        public int leveling;
        public float scalingMultiplier=1,baseValue,adFactor,apFactor,lvlFactor,armorFactor,addedHpFactor,critPercentageFactor;
        public float Evaluate(int quality,LacertaCombat c)
        {
            int level=Mathf.Max(1,quality)+1;
            var entity=c.GetComponent<CombatEntity>();
            float multiplier=1+(leveling==2?.00999999f:leveling==1?.25f:0)*scalingMultiplier*(level-1);
            return (baseValue+adFactor*c.EffectiveAD+apFactor*c.abilityPower+lvlFactor*level+armorFactor*entity.armor+addedHpFactor*Mathf.Max(0,entity.maxHealth-220)+critPercentageFactor*c.EffectiveCriticalChance*100)*multiplier;
        }
    }
    [Serializable] public sealed class GemParameter {public string name;public OriginalScaling value;}
    [Serializable] public sealed class GemConstant {public string name;public float value;}
    [Serializable] public sealed class GemVisual {public string name;public GameObject prefab;}
}
