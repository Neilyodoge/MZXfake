using System;
using System.Linq;
using UnityEngine;
using MZXFake.World;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    public sealed class RunDifficulty : MonoBehaviour
    {
        public DifficultyCatalog catalog;
        public GameplayFlow flow;
        public string selectedId="diffNormal";
        public DifficultyDefinition Selected=>catalog.Find(selectedId)??catalog.Find("diffNormal");
        public DifficultyDefinition Active {get;private set;}
        public string ActiveId=>Active?.id;
        private int[] hardZones=Array.Empty<int>();
        public int[] HardZones=>hardZones.ToArray();
        // The playable forest is the first combat zone after the original lobby (index zero).
        public bool ForestHardVariant=>hardZones.Contains(1);
        public bool Select(string id)
        {
            if(flow.Window!=GameplayWindow.Title || catalog.Find(id)==null)return false;
            selectedId=id;GetComponent<OriginalDifficultyView>()?.Refresh();return true;
        }
        public void StartRun(uint seed)
        {
            Active=Selected;
            var indices=Enumerable.Range(1,catalog.zonesInLoop).ToArray();
            var random=new DewRandom(seed^0xd1ff1c01u);
            for(int i=indices.Length-1;i>0;i--){int j=random.Range(0,i+1);int value=indices[i];indices[i]=indices[j];indices[j]=value;}
            hardZones=indices.Take(Mathf.Clamp(Active.hardVariantBossZones,0,indices.Length)).ToArray();
            GetComponent<OriginalDifficultyView>()?.Refresh();
        }
        public void Apply(ForestEnemy enemy)
        {
            var settings=Active??Selected;var entity=enemy.GetComponent<CombatEntity>();
            entity.maxHealth=enemy.definition.health*settings.HealthMultiplier;
            entity.armor=(enemy.definition.kind==ForestMonsterKind.BossDemon || enemy.definition.kind==ForestMonsterKind.BossSkoll)?settings.heroicBossArmor:0;
            enemy.difficultyPower=settings.PowerMultiplier;
            enemy.difficultyMovement=settings.MovementMultiplier;
            enemy.difficultyAttack=settings.AttackMultiplier;
            enemy.difficultyAbilityRate=settings.AbilityRate;
            var boss=enemy.GetComponent<OriginalForestBoss>();if(boss!=null)boss.hardVariant=ForestHardVariant;
            entity.ResetEntity();
        }
    }
}
