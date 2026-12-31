using System;
using UnityEngine;

namespace MZXFake.Gameplay
{
    public enum MemoryKind { DarkBolt, MagicSword, IceBlock, Starfall, DarkSpear, SwiftSlash, SparklingWaterGun, Hysteria }
    public enum GemKind { Efficiency, Confidence, Lethality, Sulfur, Wind, Quicksilver, Regeneration, Love, Guidance, Shatter, Talc, Contempt, Bleak, Blood, Purity, Rejuvenation, Rigidity, Glass, Composure, Insatiable, Adventure, Flow, NightSky }
    [Serializable] public sealed class MemoryDefinition
    {
        public MemoryKind kind;
        public int rarity;
        public HysteriaCatalog hysteria;
        public string title,description,source;
        public Sprite icon;
        public GameObject flight,impact,empoweredFlight,empoweredImpact,castEffect;
        public AnimationClip animation;
        public Vector2 animationTrim;
        public float animationSpeed=1,cooldown,windup,range,speed,targetSpeed,acceleration,collisionRadius,adFactor,apFactor;
        public bool collideTerrain;
        public int hitCount=1;
        public Vector2[] polygon;
        public AnimationCurve horizontalCurve;
        public GameObject startEffect,endEffect,shootEffect;
        public float castRange=8,damageScaling=1,shieldFactor,shieldScaling,healFactor,healScaling,duration,knockbackDistance,knockbackDuration;
        public float countBase,countPerLevel,interval,startHeight,procCoefficient=1,minStartPos,maxStartPos,randomCurveMagnitude;
        public int maxCharges=1,shape=1;
        public Combat.CombatElement element;
        public Vector2 boxSize,boxOffset;
        public float postDelay,stunDuration,shieldDamageAmp,empoweredAmp,empowerHealAD,empowerHealScaling,attackEffectStrength;
        public bool displaceToCenter;
        public float centerShiftDuration,centerRandomMagnitude,dashDistance,dashDuration,cooldownRefundRatio;
        public float startInFrontDistance,friendlyHealAP,literalDamage,summonHealAmp;
        public AnimationCurve verticalCurve;
        public int StarCount(int level)=>Mathf.RoundToInt(countBase+countPerLevel*Mathf.Max(1,level));
        public float DamageMultiplier(int level)=>1+.25f*damageScaling*Mathf.Max(0,level-1);
    }
    [Serializable] public sealed class GemDefinition
    {
        public GemKind kind;
        public string title,description,source;
        public Sprite icon;
        public GameObject rangeEffect,impact;
        public float value,radius,healthThreshold;
        public int rarity;
        public GemParameter[] parameters;
        public GemConstant[] constants;
        public GemVisual[] visuals;
    }
    public sealed class MemoryCatalog : ScriptableObject
    {
        public MemoryDefinition[] memories;
        public GemDefinition[] gems;
        public Sprite identityIcon;
        public GameObject identityExplosion,identityCharge,identityFlight,identityImpact;
        public float identityRadius=5;
        public AnimationCurve gemQualityCurve;
    }
    [Serializable] public sealed class DreamItem
    {
        public int id,definition,level=1,quality,maxSellGold=int.MaxValue;
        public bool isGem;
        // -1 is inventory. Gem socket locations use the original Q/W/E/R indices.
        public int slot=-1;
    }
    [Serializable] public sealed class DreamStock
    {
        public DreamItem item;
        public int count,price;
    }
}
