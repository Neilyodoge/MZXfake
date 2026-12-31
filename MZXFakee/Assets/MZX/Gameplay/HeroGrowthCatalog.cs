using UnityEngine;
using MZXFake.World;
namespace MZXFake.Gameplay
{
    public sealed class HeroGrowthCatalog : ScriptableObject
    {
        public int maxLevel;
        public float baseHealth,baseAD,baseAP,healthFlat,healthPercent,adFlat,apFlat,expDeviation,goldDeviation,expGlobalMultiplier;
        public int[] monsterTypes;
        public float[] goldByType,expByType;
        public CurrencyPickup[] experiencePickups,goldPickups;
        public GameObject levelUpEffect;
        public int MaxExperience(int level)=>level>=maxLevel?0:(int)((50+10*level)*Mathf.Pow(1.2f,level));
        public float MaxHealth(int level)=>(baseHealth+healthFlat*(level-1))*(1+healthPercent*.01f*(level-1));
        public float AttackDamage(int level)=>baseAD+adFlat*(level-1);
        public float AbilityPower(int level)=>baseAP+apFlat*(level-1);
        public int Type(ForestMonsterKind kind)=>monsterTypes[(int)kind];
        public static int RandomRound(float amount,DewRandom random)
        {int floor=Mathf.FloorToInt(amount);return floor+(random.NextFloat()<amount-floor?1:0);}
        // Forest zone zero, one player, current build and difficulty multipliers equal one.
        public int Gold(ForestMonsterKind kind,DewRandom random)=>RandomRound(goldByType[Type(kind)]*random.NextFloat(1-goldDeviation,1+goldDeviation),random);
        public int Experience(ForestMonsterKind kind,DewRandom random)
        {int adjusted=RandomRound(5*expByType[Type(kind)],random);return (int)(adjusted*expGlobalMultiplier*random.NextFloat(1-expDeviation,1+expDeviation));}
        public CurrencyPickup Pickup(bool experience,int amount)
        {int size=experience?(amount>=50?2:amount>=10?1:0):(amount>=100?2:amount>=40?1:0);return (experience?experiencePickups:goldPickups)[size];}
    }
}
