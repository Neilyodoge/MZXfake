using UnityEngine;
namespace MZXFake.Gameplay
{
    public sealed class BossRewardCatalog : ScriptableObject
    {
        public BossSoulVisual soul;
        public StardustVisual stardust;
        public RegenOrb regen;
        public DirectedRewardProjectile upgradeProjectile,healProjectile;
        public GameObject healEffect;
        public float[] regenMax,regenLow,stardustChance;
        public float deathDelay=4,soulDelay=.75f,upgradeHeight=2.4f,rewardDelay,stardustDelay=.5f,uniqueDelay=.3f,unlockDelay=.4f;
        public int goldMin=20,goldMax=30,dustMin=30,dustMax=40,bossStardust=16,deathStardust=5,addedQuality=80,addedLevel=1;
        public float healRatio=.125f,healRange=10;
        public string soulName="森林首领的灵魂";
    }
}
