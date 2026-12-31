using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.World;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.Gameplay
{
    public sealed class ForestEncounter : MonoBehaviour
    {
        public ForestGameplayCatalog catalog;
        public WorldRun run;
        public ForestRoomGameplay Room {get;private set;}
        public int Wave {get;private set;}
        public int TotalWaves {get;private set;}
        public int Spawned {get;private set;}
        public int Killed {get;private set;}
        public event Action<ForestEnemy> MonsterSpawned;
        public bool Active=>Room!=null && Room.areas.Any(a=>a.activated&&!a.cleared);
        public int RemainingAreas=>Room==null?0:Room.areas.Count(a=>a.selected&&!a.cleared);
        public readonly List<ForestEnemy> monsters=new List<ForestEnemy>();
        public float Population=>monsters.Where(m=>m!=null && m.GetComponent<CombatEntity>().IsAlive).Sum(m=>m.definition.population);
        private bool roomCleared;
        private readonly System.Collections.Generic.HashSet<ForestEnemy> rewarded=new System.Collections.Generic.HashSet<ForestEnemy>();
        private readonly Dictionary<ForestCombatArea,DewRandom> positions=new Dictionary<ForestCombatArea,DewRandom>();
        public void EnterRoom(ForestRoomGameplay room,bool cleared)
        {
            StopAllCoroutines();foreach(var enemy in monsters)if(enemy!=null){enemy.gameObject.SetActive(false);Destroy(enemy.gameObject);}monsters.Clear();
            rewarded.Clear();Room=room;roomCleared=cleared;Wave=TotalWaves=Spawned=Killed=0;
            if(room==null)throw new InvalidOperationException("Original room has no restored gameplay data");
            room.Initialize(unchecked(run.seed+(uint)run.Session.CurrentNode),cleared);
            positions.Clear();
            run.round.enemies=Array.Empty<PrototypeEnemy>();
        }
        private void Update()
        {
            if(Room==null || roomCleared || !run.round.player.IsAlive || run.Session.Layout.nodes[run.Session.CurrentNode].type==WorldNodeType.Start || run.Session.Layout.nodes[run.Session.CurrentNode].type==WorldNodeType.Merchant)return;
            foreach(var area in Room.areas)
                if(area.selected && !area.activated && area.Contains(run.round.player.transform.position))
                {area.activated=true;Room.CloseBarriers(true);StartCoroutine(SpawnWaves(area));}
            if(RemainingAreas==0 && Population<=.05f)
            {roomCleared=true;Room.CloseBarriers(false);run.CompleteRoom();}
        }
        public Vector3 NextObjective
        {get{var area=Room?.areas.FirstOrDefault(a=>a.selected&&!a.activated);return area!=null?area.Center:run.round.player.transform.position;}}
        private uint StableHash(string value)
        {unchecked{uint h=2166136261;foreach(byte c in System.Text.Encoding.UTF8.GetBytes(value)){h=(h^c)*16777619;}return h;}}
        private IEnumerator SpawnWaves(ForestCombatArea area)
        {
            var rule=catalog.Rule(area.rule);var rng=new DewRandom(unchecked(run.seed+(uint)run.Session.CurrentNode)^StableHash(area.sourcePath));
            positions[area]=new DewRandom(rng.initialSeed^0xDEADBEEF);
            yield return new WaitForSeconds(rng.Range(rule.initialDelay.x,rule.initialDelay.y)+rng.Range(area.addedDelay.x,area.addedDelay.y));
            int waves=rule.isBoss?1:rng.Range(rule.wavesMin,rule.wavesMax+1);TotalWaves+=waves;
            for(int wave=0;wave<waves && run.round.player.IsAlive;wave++)
            {
                Wave++;float started=Time.time,timeout=rng.Range(rule.timeoutMin,rule.timeoutMax),population=rng.Range(rule.population.x,rule.population.y)*(rule.isBoss?1:run.flow?.difficulty?.Active?.maxPopulationMultiplier??1);
                float threshold=Mathf.Clamp(rng.Range(rule.threshold.x,rule.threshold.y),.0001f,population-.1f);
                int cleared=run.Session.Cleared.Count(v=>v);
                using(var pool=catalog.Pool(rule,rng,cleared).GetEnumerator())
                {
                    float spawned=0;bool first=true;
                    while(spawned<=population && run.round.player.IsAlive)
                    {
                        if(!pool.MoveNext())break;var monster=pool.Current;
                        if(!first)yield return new WaitForSeconds(rng.Range(.1f,.5f));first=false;
                        while(!rule.isBoss && (Population+monster.population>7 || AreaPopulation(area)+monster.population>5) && run.round.player.IsAlive)yield return null;
                        if(!run.round.player.IsAlive)yield break;
                        // A temporarily blocked source position must not discard this monster from the wave.
                        while(run.round.player.IsAlive && Spawn(monster,area)==null)yield return new WaitForSeconds(.25f);
                        if(!run.round.player.IsAlive)yield break;
                        rng.Value();spawned+=monster.population;
                        if(rule.isBoss)break;
                    }
                }
                while(AreaPopulation(area)>threshold && Time.time-started<timeout && run.round.player.IsAlive)yield return new WaitForSeconds(.25f);
            }
            while(AreaPopulation(area)>.05f && run.round.player.IsAlive)yield return new WaitForSeconds(.25f);
            if(run.round.player.IsAlive){area.cleared=true;if(!Active)Room.CloseBarriers(false);}
        }
        private float AreaPopulation(ForestCombatArea area)=>monsters.Where(m=>m!=null && m.area==area && m.GetComponent<CombatEntity>().IsAlive).Sum(m=>m.definition.population);
        public bool TrySpawnPosition(ForestMonsterDefinition definition,ForestCombatArea area,bool useOverride,out Vector3 point,out Quaternion rotation)
        {
            if(!positions.TryGetValue(area,out var rng)){rng=new DewRandom(unchecked(run.seed+(uint)run.Session.CurrentNode)^StableHash(area.sourcePath)^0xDEADBEEF);positions[area]=rng;}
            var rule=catalog.Rule(area.rule);var cc=definition.prefab.GetComponent<CharacterController>();
            var occupied=monsters.Where(m=>m!=null&&m.GetComponent<CombatEntity>().IsAlive).Select(m=>m.transform.position).ToArray();
            return SectionSpawnPlacement.TryChoose(Room,area,run.round.player.transform.position,rng,rule.spawnMin,rule.spawnMax,cc!=null?cc.radius:.4f,occupied,useOverride,out point,out rotation);
        }
        private ForestEnemy Spawn(ForestMonsterDefinition definition,ForestCombatArea area)=>SpawnAt(definition,area,true);
        private ForestEnemy SpawnAt(ForestMonsterDefinition definition,ForestCombatArea area,bool useOverride)
        {
            if(!TrySpawnPosition(definition,area,useOverride,out var point,out var rotation))return null;
            var prefab=Instantiate(definition.prefab);prefab.SetActive(false);prefab.name=definition.id+"_"+Spawned;
            var entity=prefab.GetComponent<CombatEntity>();entity.maxHealth=definition.health;entity.ResetEntity();
            var behaviour=prefab.GetComponent<ForestEnemy>();behaviour.definition=definition;behaviour.target=run.round.player;behaviour.encounter=this;behaviour.area=area;run.flow?.difficulty?.Apply(behaviour);
            // Difficulty resets health and transform; place only after every initializer has finished.
            entity.Relocate(point,rotation);
            var wrapper=prefab.GetComponent<PrototypeEnemy>();wrapper.target=run.round.player;wrapper.enabled=false;
            foreach(var other in CombatEntity.Active)if(other!=null && other.GetComponent<CharacterController>()!=null)Physics.IgnoreCollision(entity.GetComponent<CharacterController>(),other.GetComponent<CharacterController>());
            monsters.Add(behaviour);run.round.enemies=monsters.Where(m=>m!=null).Select(m=>m.GetComponent<PrototypeEnemy>()).ToArray();
            prefab.SetActive(true);Spawned++;run.flow?.AttachHealthBar(entity,definition.kind);MonsterSpawned?.Invoke(behaviour);return behaviour;
        }
        public ForestEnemy SpawnSummon(string id,ForestCombatArea area,int bonusLevel)
        {var enemy=SpawnAt(catalog.Monster(id),area,false);if(enemy==null)return null;enemy.disableLoot=true;enemy.summonedBonusLevel=bonusLevel;enemy.GetComponent<CombatEntity>().isSummon=true;return enemy;}
        public void SpawnAdds(ForestCombatArea area,int count)
        {for(int i=0;i<count && Population<7;i++)Spawn(catalog.Monster("Mon_Forest_Scarab"),area);}
        public void MonsterDied(ForestEnemy enemy)
        {if(enemy==null || !monsters.Contains(enemy) || enemy.GetComponent<CombatEntity>().IsAlive || !rewarded.Add(enemy))return;Killed++;if(enemy.disableLoot)return;run.flow?.economy?.DropMonsterReward(enemy.definition.kind,enemy.transform.position);}
    }
}
