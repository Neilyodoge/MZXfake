using System;
using System.Collections.Generic;
using UnityEngine;
using MZXFake.Combat;

namespace MZXFake.Gameplay
{
    public enum ForestMonsterKind { Scarab, SpiderSpitter, SpiderWarrior, Hound, Treant, BossDemon, SnowWolf, Scavenger, LivingShards, IceElemental, VikingWarrior, BossSkoll }
    [Serializable] public sealed class ForestAbility
    {
        public string id;
        public float cooldown=8,windup=.6f,duration=.5f,distance=5,radius=3,damageFactor=1;
        public AnimationClip animation;
        public GameObject effect;
    }
    [Serializable] public sealed class ForestMonsterDefinition
    {
        public string id;
        public ForestMonsterKind kind;
        public CombatArtSet art;
        public GameObject prefab;
        public float health,damage,speed,radius,population,range,cooldown,windup,projectileSpeed,projectileRange;
        public ForestAbility[] abilities;
    }
    [Serializable] public sealed class ForestPoolEntry
    {
        public string monster;
        public float chance;
        public int countMin,countMax,minCleared;
    }
    [Serializable] public sealed class ForestSpawnRule
    {
        public string id;
        public Vector2 initialDelay,population,threshold;
        public int wavesMin,wavesMax;
        public float timeoutMin,timeoutMax,spawnMin,spawnMax;
        public bool isBoss;
        public ForestPoolEntry[] entries;
    }
    public sealed class ForestGameplayCatalog : ScriptableObject
    {
        public ForestMonsterDefinition[] monsters;
        public ForestSpawnRule[] rules;
        public ForestMonsterDefinition Monster(string id)
        {foreach(var m in monsters)if(m.id==id)return m;throw new InvalidOperationException("Unknown original monster "+id);}
        public ForestSpawnRule Rule(string id)
        {foreach(var r in rules)if(r.id==id)return r;throw new InvalidOperationException("Unknown original spawn rule "+id);}
        public IEnumerable<ForestMonsterDefinition> Pool(ForestSpawnRule rule,MZXFake.World.DewRandom rng,int cleared)
        {
            var entries=new List<ForestPoolEntry>(rule.entries);int index=0,skips=0;
            if(entries.Count==0)throw new InvalidOperationException("Original spawn pool is empty: "+rule.id);
            Shuffle(entries,rng);
            while(true)
            {
                var e=entries[index];int count=rng.Range(e.countMin,e.countMax+1);
                float chance=skips>=10?float.NegativeInfinity:rng.Value();
                bool valid=chance<=e.chance && cleared>=e.minCleared && count>0;
                if(!valid && skips<=16)skips++;
                else for(int n=0;n<count;n++){skips=0;yield return Monster(e.monster);}
                if(++index>=entries.Count){index=0;Shuffle(entries,rng);}
            }
        }
        private static void Shuffle<T>(List<T> list,MZXFake.World.DewRandom rng)
        {for(int i=list.Count-1;i>0;i--){int j=rng.Range(0,i+1);var a=list[i];list[i]=list[j];list[j]=a;}}
    }
}
