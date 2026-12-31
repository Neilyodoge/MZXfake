using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MZXFake.Gameplay;

namespace MZXFake.Combat
{
    public sealed class OriginalStarfall : MonoBehaviour
    {
        private CombatEntity owner;
        private MemoryDefinition definition;
        private MemoryProgression progression;
        private int level,slot;private GemCast cast;
        public int StarsSpawned {get;private set;}
        public void Initialize(CombatEntity source,MemoryDefinition memory,int memoryLevel,MemoryProgression inventory,int socket,GemCast context=null)
        {owner=source;definition=memory;level=memoryLevel;progression=inventory;slot=socket;cast=context;StartCoroutine(Sequence());}
        private static List<CombatEntity> Targets(CombatEntity caster,float radius)
        {
            var result=new List<CombatEntity>();
            foreach(var target in CombatEntity.Active)
            {
                if(target==null || !target.IsAlive || target.faction==caster.faction)continue;
                var delta=target.transform.position-caster.transform.position;delta.y=0;
                if(delta.magnitude<=radius+(target.GetComponent<CharacterController>()?.radius??0))result.Add(target);
            }
            return result;
        }
        public static bool HasTargets(CombatEntity caster,float radius)=>caster!=null && Targets(caster,radius).Count>0;
        public static CombatEntity WeightedTarget(List<CombatEntity> targets,float unitDraw)
        {
            float sum=0;foreach(var t in targets)sum+=t.maxHealth;
            float draw=Mathf.Clamp01(unitDraw)*sum;
            foreach(var t in targets){draw-=t.maxHealth;if(draw<=0)return t;}
            return targets.Count==0?null:targets[targets.Count-1];
        }
        private IEnumerator Sequence()
        {
            for(int i=0;i<definition.StarCount(level) && owner!=null && owner.IsAlive;i++)
            {
                var targets=Targets(owner,definition.range);
                if(targets.Count>0)
                {
                    var target=WeightedTarget(targets,Random.value);
                    var shoot=owner.transform.position+Vector3.up*.8f+Random.insideUnitSphere.normalized*Random.Range(definition.minStartPos,definition.maxStartPos);
                    if(definition.shootEffect!=null)CombatEffects.Spawn(definition.shootEffect,shoot,Quaternion.identity,2);
                    if(definition.castEffect!=null)CombatEffects.Spawn(definition.castEffect,owner.transform.position,Quaternion.identity,2);
                    var go=Instantiate(definition.flight,target.transform.position+Vector3.up*definition.startHeight,Quaternion.LookRotation(Vector3.down));go.SetActive(true);
                    go.AddComponent<OriginalStarProjectile>().Initialize(owner,target,definition,level,progression,slot,cast);StarsSpawned++;
                }
                yield return new WaitForSeconds(definition.interval);
            }
            Destroy(gameObject);
        }
    }
}
