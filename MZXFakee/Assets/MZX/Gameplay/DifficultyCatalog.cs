using System;
using System.Linq;
using UnityEngine;
namespace MZXFake.Gameplay
{
    [Serializable] public sealed class DifficultyDefinition
    {
        public string id,name,description,source,iconPath;
        public Sprite icon;
        public Color difficultyColor;
        public float iconScale,maxPopulationMultiplier,regenOrbChanceMultiplier,healRawMultiplier,scoreMultiplier,specialSkillChanceMultiplier;
        public int bossKillBonusStardust,hardVariantBossZones;
        public float enemyHealthPercentage,enemyPowerPercentage,enemyMovementSpeedPercentage,enemyAttackSpeedPercentage,enemyAbilityHasteFlat,miniBossArmor,heroicBossArmor;
        public float beneficialNodeMultiplier,harmfulNodeMultiplier,hunterSpreadChance,healthFactorBeforeLoop,healthFactorAfterLoop,damageFactorBeforeLoop,damageFactorAfterLoop;
        public float positionSampleInterval;
        public int positionSampleCount,positionSampleLagBehindFrames;
        public AnimationCurve prediction;
        public float HealthMultiplier=>1+enemyHealthPercentage*.01f;
        public float PowerMultiplier=>1+enemyPowerPercentage*.01f;
        public float MovementMultiplier=>1+enemyMovementSpeedPercentage*.01f;
        public float AttackMultiplier=>1+enemyAttackSpeedPercentage*.01f;
        public float AbilityRate=>Mathf.Max(.0001f,1+enemyAbilityHasteFlat*.01f);
    }
    public sealed class DifficultyCatalog : ScriptableObject
    {
        public int zonesInLoop=4;
        public DifficultyDefinition[] difficulties;
        public DifficultyDefinition Find(string id)=>difficulties.FirstOrDefault(d=>d.id==id);
    }
}
