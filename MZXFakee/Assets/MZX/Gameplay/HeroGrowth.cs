using UnityEngine;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    public sealed partial class GameplayFlow
    {
        public HeroGrowthCatalog growthCatalog;
        public int Experience=>experience;
        public int MaxLevel=>growthCatalog.maxLevel;
        public int MaxExperience=>growthCatalog.MaxExperience(Level);
        public float ExperienceFill=>MaxExperience==0?1:Mathf.Clamp01((float)experience/MaxExperience);
        public int LevelUps {get;private set;}
        public float LastLevelHeal {get;private set;}
        private void ResetGrowth()
        {
            Level=1;experience=LevelUps=0;LastLevelHeal=0;
            var combat=run.round.player.GetComponent<LacertaCombat>();
            run.round.player.maxHealth=growthCatalog.MaxHealth(1);combat.attackDamage=growthCatalog.AttackDamage(1);combat.abilityPower=growthCatalog.AbilityPower(1);
        }
        public bool ReceiveExperience(int amount)
        {
            if(amount<=0 || !HasStarted || !run.round.player.IsAlive)return false;
            if(Level>=MaxLevel){experience=0;return false;}
            experience=(int)System.Math.Min(int.MaxValue,(long)experience+amount);
            while(Level<MaxLevel && experience>=MaxExperience)
            {
                experience-=MaxExperience;int old=Level++;LevelUps++;
                var player=run.round.player;var combat=player.GetComponent<LacertaCombat>();float before=player.Health,previousMax=player.maxHealth;
                player.maxHealth=growthCatalog.MaxHealth(Level);combat.attackDamage=growthCatalog.AttackDamage(Level);combat.abilityPower=growthCatalog.AbilityPower(Level);
                player.Heal(Mathf.Max(0,player.maxHealth-previousMax));
                player.Heal((player.maxHealth-player.Health)*Mathf.Clamp(.2f-old*.0075f,.05f,1));LastLevelHeal=player.Health-before;
                if(growthCatalog.levelUpEffect!=null)CombatEffects.Spawn(growthCatalog.levelUpEffect,player.transform.position,Quaternion.identity,4);
            }
            if(Level>=MaxLevel)experience=0;Refresh();hud.RefreshNow();return true;
        }
    }
}
