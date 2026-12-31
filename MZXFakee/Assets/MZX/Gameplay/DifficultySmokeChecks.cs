using System;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using MZXFake.Combat;
using MZXFake.World;
namespace MZXFake.Gameplay
{
    public sealed partial class GameplaySmokeRunner
    {
        private IEnumerator VerifyDifficulty()
        {
            var flow=run.flow;var state=flow.difficulty;var view=flow.GetComponent<OriginalDifficultyView>();var player=run.round.player;
            Verify("original four difficulty choices installed",state!=null && view!=null && state.catalog.difficulties.Length==4 && view.options.Length==4);
            if(state==null || view==null)yield break;
            Verify("original default is diffNormal",state.selectedId=="diffNormal" && state.ActiveId=="diffNormal");
            Verify("original four-zone loop retained",state.catalog.zonesInLoop==4);
            foreach(var d in state.catalog.difficulties)
            {
                Verify(d.id+" original icon and localized description",d.icon!=null && !string.IsNullOrEmpty(d.name)&& !string.IsNullOrEmpty(d.description));
                var option=view.options.First(o=>o.id==d.id);
                Verify(d.id+" actual menu pointer click",Click(option.button));yield return null;
                Verify(d.id+" selected state and original faded icon",state.selectedId==d.id && option.selected.activeSelf && Math.Abs(option.iconGroup.alpha-.2f)<.001f);
                Verify(d.id+" menu hover description",view.heading.text==d.name && view.description.text.Contains(d.description));
                Verify(d.id+" title selection preserves prior run",state.ActiveId=="diffNormal");
            }
            Capture("difficulty-nightmare-menu");
            Verify("start dream actual click",Click(flow.startButton));yield return null;run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;
            Verify("new dream freezes chosen nightmare difficulty",state.ActiveId=="diffNightmare");
            Verify("nightmare selects exactly two of four boss zones",state.HardZones.Length==2 && state.HardZones.Distinct().Count()==2 && state.HardZones.All(i=>i>=1&&i<=4));
            var saved=state.HardZones;flow.Show(GameplayWindow.Pause);flow.Show(GameplayWindow.Title);yield return null;
            Verify("change pending setting from title",Click(view.options.First(o=>o.id=="diffEasy").button));yield return null;
            flow.continueButton.gameObject.SetActive(true);yield return null;Verify("continue existing dream actual click",Click(flow.continueButton));yield return null;
            Verify("continue preserves active nightmare and zone selection",state.selectedId=="diffEasy" && state.ActiveId=="diffNightmare" && saved.SequenceEqual(state.HardZones));
            Verify("HUD describes current run instead of pending selection",view.hudName.text==state.Active.name && view.hudIcon.sprite==state.Active.icon);
            Verify("difficulty selection rejected during active play",!state.Select("diffHard"));
            Verify("invalid difficulty rejected",!state.Select("not-a-difficulty"));
            for(int idx=0;idx<state.catalog.difficulties.Length;idx++)
            {
                var d=state.catalog.difficulties[idx];flow.Show(GameplayWindow.Title);state.Select(d.id);flow.Begin();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;yield return null;
                Verify(d.id+" new-run settings",state.ActiveId==d.id);
                int count=d.hardVariantBossZones;Verify(d.id+" original count of hard-variant zones",state.HardZones.Length==count);
                uint seed=run.seed;var repeat=state.HardZones;run.RestartRun();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;yield return null;
                Verify(d.id+" restart preserves seeded variant selection",repeat.SequenceEqual(state.HardZones));
                int node=run.Session.Layout.bossNode;EconomyTravel(node);
                yield return null;run.encounter.enabled=false;foreach(var enemy in run.encounter.monsters)if(enemy!=null)enemy.gameObject.SetActive(false);run.encounter.monsters.Clear();
                var area=run.encounter.Room.areas.First();var origin=area.Center;player.Relocate(origin+Vector3.forward*5,Quaternion.identity);player.ResetEntity();player.invulnerableUntil=999999;
                foreach(var def in run.encounter.catalog.monsters)
                {
                    var obj=Instantiate(def.prefab);obj.SetActive(false);var enemy=obj.GetComponent<ForestEnemy>();enemy.definition=def;enemy.encounter=run.encounter;enemy.target=player;enemy.area=area;
                    state.Apply(enemy);var entity=obj.GetComponent<CombatEntity>();entity.Relocate(origin,Quaternion.identity);obj.SetActive(true);yield return null;enemy.enabled=false;
                    Verify(d.id+" "+def.id+" health scaling",Mathf.Abs(entity.maxHealth-def.health*d.HealthMultiplier)<.02f && entity.Health==entity.maxHealth);
                    Verify(d.id+" "+def.id+" damage and movement scaling",Mathf.Abs(enemy.EffectiveDamage-def.damage*d.PowerMultiplier)<.02f && Mathf.Abs(enemy.EffectiveMovementSpeed-def.speed*entity.MovementMultiplier*d.MovementMultiplier)<.02f);
                    Verify(d.id+" "+def.id+" attack and ability haste scaling",Mathf.Abs(enemy.AttackRate-entity.AttackMultiplier*d.AttackMultiplier)<.001f && Mathf.Abs(enemy.difficultyAbilityRate-d.AbilityRate)<.001f);
                    var boss=obj.GetComponent<OriginalForestBoss>();if(boss!=null)
                    {
                        Verify(d.id+" actual boss receives per-run zone variant",boss.hardVariant==state.ForestHardVariant);
                        Verify(d.id+" boss armor applied",entity.armor==d.heroicBossArmor);
                        Verify(d.id+" original AD and AP scaled without mutating shared catalog",Mathf.Abs(boss.AttackDamage-40*d.PowerMultiplier)<.01f && boss.catalog.attackDamage==40 && Mathf.Abs(boss.AbilityPower-40*d.PowerMultiplier)<.01f);
                        Verify(d.id+" original delayed attack chance scales with difficulty",Mathf.Abs(boss.DelayedChance-.35f*d.specialSkillChanceMultiplier)<.0001f);
                        player.invulnerableUntil=0;player.armor=0;player.Relocate(origin+Vector3.right*7,Quaternion.identity);float health=player.Health;
                        var hazard=new GameObject("DifficultyActualTreeHit");hazard.transform.position=player.transform.position;hazard.AddComponent<ForestBossHazard>().Initialize(boss,boss.catalog.Ability("MainSkill_Stomp_Tree"));yield return new WaitForSeconds(1.1f);
                        Verify(d.id+" actual original tree damage uses run power",Mathf.Abs(health-player.Health-75*d.PowerMultiplier)<.1f);player.ResetEntity();player.invulnerableUntil=999999;
                    }
                    obj.SetActive(false);Destroy(obj);yield return null;
                }
                player.invulnerableUntil=0;player.armor=0;var sourceObj=new GameObject("DifficultyDamageSource");var source=sourceObj.AddComponent<CombatEntity>();source.faction=player.faction+1;player.Damage(100,source);float hp=player.Health;player.Heal(20);
                Verify(d.id+" real healing applies original difficulty multiplier",Mathf.Abs(player.Health-hp-20*d.healRawMultiplier)<.02f);Destroy(sourceObj);player.ResetEntity();player.invulnerableUntil=999999;
                var rewards=flow.bossRewards;int type=flow.growthCatalog.monsterTypes[(int)ForestMonsterKind.Scarab];
                Verify(d.id+" regeneration orb drop curve scaled",Mathf.Abs(rewards.RegenChance(ForestMonsterKind.Scarab,.4f)-Mathf.Lerp(rewards.catalog.regenLow[type],rewards.catalog.regenMax[type],.4f)*d.regenOrbChanceMultiplier)<.0001f);
                run.encounter.StopAllCoroutines();run.CompleteRoom();yield return WaitSoulReady();player.Relocate(rewards.SoulPosition+Vector3.up*.08f,Quaternion.identity);rewards.OpenSoul();rewards.SelectBase(0);
                Verify(d.id+" real soul confirmation starts reward release",rewards.Confirm());player.GetComponent<CombatInput>().enabled=false;yield return new WaitForSeconds(1.8f);
                int expected=d.id=="diffEasy"?16:d.id=="diffNormal"?18:d.id=="diffHard"?20:23;
                Verify(d.id+" actual soul emits original difficulty stardust amount",rewards.StardustReleased==expected);
                yield return CollectSoulStars();Verify(d.id+" physical stardust collection conserves reward",rewards.Stardust==expected && !rewards.Stars.Any());
                run.encounter.enabled=true;
            }
            var nightmare=state.catalog.Find("diffNightmare");Verify("nightmare original health power speed attack haste armor and healing",nightmare.enemyHealthPercentage==25&&nightmare.enemyPowerPercentage==32&&nightmare.enemyMovementSpeedPercentage==15&&nightmare.enemyAttackSpeedPercentage==20&&nightmare.enemyAbilityHasteFlat==25&&nightmare.heroicBossArmor==25&&nightmare.healRawMultiplier==.55f);
            // Verify the partial loop selection never promotes every boss to the hard pool.
            bool normalForest=false,hardForest=false;flow.Show(GameplayWindow.Title);state.Select("diffHard");
            for(uint seed=1;seed<=48;seed++){state.StartRun(seed);normalForest|=!state.ForestHardVariant;hardForest|=state.ForestHardVariant;Verify("hard seed "+seed+" selects one unique zone",state.HardZones.Length==1);}
            Verify("hard difficulty forest can use either original pool",normalForest&&hardForest);
            state.selectedId="diffNormal";run.encounter.enabled=true;run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.Title);yield return null;Capture("difficulty-final-menu");
            Verify("return to default menu keeps all difficulty choices interactive",view.options.All(o=>o.button.IsInteractable()&&o.button.gameObject.activeInHierarchy));
        }
    }
}
