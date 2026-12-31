using System;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.Combat;
using MZXFake.World;
namespace MZXFake.Gameplay
{
    public sealed partial class GameplaySmokeRunner
    {
        private IEnumerator WaitBoss(OriginalForestBoss boss,float timeout=15)
        {float until=Time.realtimeSinceStartup+timeout;while(boss!=null && boss.Acting && Time.realtimeSinceStartup<until)yield return null;Verify("boss cast completes without action lock "+boss?.CurrentMove,boss!=null&&!boss.Acting);}
        private ForestEnemy SpawnTestBoss(ForestCombatArea area)
        {
            var method=typeof(ForestEncounter).GetMethod("Spawn",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            var enemy=(ForestEnemy)method.Invoke(run.encounter,new object[]{run.encounter.catalog.monsters.First(m=>m.kind==ForestMonsterKind.BossDemon),area});return enemy;
        }
        private IEnumerator VerifyForestBoss()
        {
            var flow=run.flow;var player=run.round.player;flow.Begin();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;player.invulnerableUntil=999999;
            int node=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.nodes[i].type==WorldNodeType.ExitBoss);EconomyTravel(node);yield return null;run.encounter.StopAllCoroutines();run.encounter.enabled=false;
            foreach(var other in run.encounter.monsters.ToArray())if(other!=null){other.gameObject.SetActive(false);Destroy(other.gameObject);}run.encounter.monsters.Clear();yield return null;
            var area=run.encounter.Room.areas.First(a=>a.selected);area.activated=true;var enemy=SpawnTestBoss(area);var boss=enemy.GetComponent<OriginalForestBoss>();yield return null;enemy.enabled=false;
            Verify("real boss prefab has original controller",boss!=null&&boss.catalog!=null);if(boss==null)yield break;
            var c=boss.catalog;var entity=boss.Entity;var origin=area.spawnOverride!=null?area.spawnOverride.position:area.Center;
            if(NavMesh.SamplePosition(origin,out var center,10,NavMesh.AllAreas))origin=center.position+Vector3.up*.08f;
            entity.Relocate(origin,Quaternion.identity);player.Relocate(origin+Vector3.forward*4,Quaternion.identity);yield return null;
            Verify("normal boss starts in original main pool",!boss.hardVariant && c.startCooldown==8 && c.delayedChance==.35f);
            Verify("original AD and AP restored separately",c.attackDamage==40&&c.abilityPower==40);
            Verify("boss has original permanent unstoppable",entity.crowdControlImmune&&!entity.ApplyStun(3));entity.Knockback(Vector3.right,5,1);yield return null;Verify("boss ignores forced knockback",Vector3.Distance(entity.transform.position,origin)<.05f);
            Verify("seven original triggers and fourteen original instances restored",c.abilities.Count(a=>a.id.StartsWith("At_"))==7&&c.abilities.Count(a=>a.id.StartsWith("Ai_"))==14);
            foreach(var a in c.abilities)
            {
                Verify(a.id+" effect references bound",a.effects.All(e=>e.prefab!=null));
                Verify(a.id+" animation slices valid",a.animations.All(s=>s.entries.All(e=>e.clip!=null&&e.end>e.start&&e.duration>0))&&a.configs.All(x=>x.start.Concat(x.end).All(e=>e.clip!=null&&e.end>e.start)));
                Verify(a.id+" generated visuals have working shaders",a.effects.SelectMany(e=>e.prefab.GetComponentsInChildren<Renderer>(true)).Where(r=>!(r is ParticleSystemRenderer) || ((ParticleSystemRenderer)r).renderMode!=ParticleSystemRenderMode.None).SelectMany(r=>r.sharedMaterials).All(m=>m!=null&&m.shader!=null&&m.shader.isSupported&&m.shader.name!="Hidden/InternalErrorShader"));
            }
            var rect=c.Ability("AltSkill_LineAtk").Range();Verify("line restores original 3 by 17 rectangle",rect.size==new Vector2(3,17)&&rect.Contains(new Vector3(1,0,8),Vector3.zero,Quaternion.identity)&&!rect.Contains(new Vector3(2,0,8),Vector3.zero,Quaternion.identity));
            var polygon=c.Ability("DelayedAtk").Range("delayedAtkRange");Verify("delayed attack restores original six-point range",polygon.shape==2&&polygon.points.Length==6&&polygon.Contains(new Vector3(0,0,8),Vector3.zero,Quaternion.identity)&&!polygon.Contains(new Vector3(2,0,8),Vector3.zero,Quaternion.identity));
            var segment=c.Ability("SpecialAtk_Instance").Range();Verify("special restores forward 8 by 4 rectangle",segment.offset==new Vector2(0,2)&&segment.Contains(new Vector3(3,0,3),Vector3.zero,Quaternion.identity)&&!segment.Contains(new Vector3(0,0,-1),Vector3.zero,Quaternion.identity));
            var lineWarning=Instantiate(c.Ability("AltSkill_LineAtk").Effect("fxReady"),origin,Quaternion.identity);var box=lineWarning.GetComponentInChildren<OriginalBossBoxTelegraph>(true);yield return new WaitForSeconds(.1f);
            Verify("original line warning restores box animation controller",box!=null && box.width==3 && box.height==17 && box.duration==1.5f);
            float warningValue=box?.Value??0;float initialInner=box!=null?box.inners[0].size.y:0;flow.Show(GameplayWindow.Pause);yield return new WaitForSecondsRealtime(.15f);
            Verify("line warning animation freezes while paused",box!=null && box.Value==warningValue);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;yield return new WaitForSeconds(.6f);
            Verify("original line warning inner box fills after outer box",box!=null && box.Value>warningValue && box.inners[0].size.y>initialInner && box.outers[0].size.y>box.inners[0].size.y);
            yield return new WaitForSeconds(.9f);Verify("line warning hides at original damage time",box!=null && box.Value==0 && box.whites.All(r=>!r.gameObject.activeSelf) && box.reds.All(r=>!r.gameObject.activeSelf));Destroy(lineWarning);
            // Resolve an actual tree warning against the live player, including pause and evasion.
            player.invulnerableUntil=0;player.armor=0;player.Relocate(origin+Vector3.right*6,Quaternion.identity);var tree=c.Ability("MainSkill_Stomp_Tree");float hp=player.Health;
            var hazard=new GameObject("OriginalTreeDamageTiming");hazard.transform.position=player.transform.position;hazard.AddComponent<ForestBossHazard>().Initialize(boss,tree);
            yield return new WaitForSeconds(.4f);Verify("tree warning precedes original one-second damage",player.Health==hp&&hazard!=null);flow.Show(GameplayWindow.Pause);float age=hazard.GetComponent<ForestBossHazard>().Age;yield return new WaitForSecondsRealtime(.15f);
            Verify("pause freezes actual tree lifetime and damage",hazard!=null&&hazard.GetComponent<ForestBossHazard>().Age==age&&player.Health==hp);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;player.Relocate(origin+Vector3.right*10,Quaternion.identity);yield return new WaitForSeconds(.75f);
            Verify("moving outside the tree warning avoids damage",player.Health==hp&&hazard==null);
            hazard=new GameObject("OriginalTreeHit");hazard.transform.position=player.transform.position;hazard.AddComponent<ForestBossHazard>().Initialize(boss,tree);yield return new WaitForSeconds(1.1f);
            Verify("tree hits with original 1.875 AP multiplier",Mathf.Abs(hp-player.Health-75)<.02f);player.Heal(9999);player.invulnerableUntil=999999;
            // Both main configurations run their actual coroutines and projectile simulation.
            entity.Relocate(origin,Quaternion.identity);player.Relocate(origin+Vector3.forward*7,Quaternion.identity);Verify("main initial charge respects original eight seconds",!boss.TryCast(ForestBossMove.MainSkill));
            Verify("main config zero begins ring missiles",boss.TryCast(ForestBossMove.MainSkill,true));yield return new WaitForSeconds(.95f);
            var missile=FindObjectsOfType<ForestBossMissile>().FirstOrDefault();Verify("first wave launches three real accelerated missiles",boss.MissilesFired==3&&missile!=null&&missile.Speed>3);
            flow.Show(GameplayWindow.Pause);var pos=missile!=null?missile.transform.position:Vector3.zero;float speed=missile?.Speed??0;int fired=boss.MissilesFired;yield return new WaitForSecondsRealtime(.15f);
            Verify("pause freezes missile movement and future waves",missile!=null&&missile.transform.position==pos&&missile.Speed==speed&&boss.MissilesFired==fired);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;Capture("boss-ring-missiles");yield return WaitBoss(boss);
            Verify("all five ring waves grow 3 5 7 9 11",boss.MissilesFired==35&&boss.MainConfig==1);
            entity.Relocate(origin,Quaternion.identity);Verify("main configuration one begins stomp",boss.TryCast(ForestBossMove.MainSkill,true));yield return new WaitForSeconds(1.5f);Capture("boss-main-trees");yield return WaitBoss(boss);
            Verify("main stomp spawns three waves of twelve trees",boss.TreesSpawned==36&&boss.MainConfig==0);yield return new WaitForSeconds(1.2f);Verify("completed tree hazards clear",boss.ActiveHazards==0);
            entity.Relocate(origin,Quaternion.identity);player.Relocate(origin+Vector3.forward*5,Quaternion.identity);
            Verify("alternate config zero begins line spawner",boss.TryCast(ForestBossMove.AltSkill,true));yield return new WaitForSeconds(1.5f);Capture("boss-lines");yield return WaitBoss(boss);
            Verify("line spawner completes four waves of ten",boss.LinesSpawned==40&&boss.AltConfig==1);
            int trees=boss.TreesSpawned;entity.Relocate(origin,Quaternion.identity);Verify("alternate config one begins bent stomp",boss.TryCast(ForestBossMove.AltSkill,true));yield return new WaitForSeconds(2.1f);Capture("boss-bent-trees");yield return WaitBoss(boss);
            Verify("three bent-tree stomps use overlap-limited placement",boss.TreesSpawned>trees+10&&boss.TreesSpawned<=trees+60&&boss.AltConfig==0);yield return new WaitForSeconds(1.1f);
            entity.Relocate(origin,Quaternion.identity);player.Relocate(origin+Vector3.forward*3,Quaternion.identity);float before=entity.transform.position.z;Verify("delayed attack starts target-attached warning",boss.TryCast(ForestBossMove.DelayedAtk,true));yield return new WaitForSeconds(.4f);
            Verify("delayed attack waits before moving",Mathf.Abs(entity.transform.position.z-before)<.05f&&boss.ActiveEffects>0);Capture("boss-delayed-charge");yield return WaitBoss(boss);Verify("delayed attack executes original five-unit sweep",Vector3.Distance(entity.transform.position,origin)>3);
            entity.Relocate(origin,Quaternion.identity);player.Relocate(origin+Vector3.forward*10,Quaternion.identity);Verify("blink begins original smooth sweep",boss.TryCast(ForestBossMove.Blink,true));yield return new WaitForSeconds(.1f);
            float moved=Vector3.Distance(entity.transform.position,origin);Verify("blink is a continuous movement before completion",moved>.1f&&moved<10&&boss.Acting);yield return WaitBoss(boss);Verify("blink respects clamped destination",Vector3.Distance(entity.transform.position,origin)<=16.1f);
            // Summon entries, lifetime lock, and zero loot use the real encounter registry.
            entity.Relocate(origin,Quaternion.identity);int gold=flow.economy.KillGoldDropped,xp=flow.economy.KillExperienceDropped,kills=run.encounter.Killed;
            Verify("summon sequence starts",boss.TryCast(ForestBossMove.Spawn,true));yield return WaitBoss(boss);
            var adds=run.encounter.monsters.Where(m=>m!=null&&m!=enemy).ToArray();foreach(var add in adds)add.enabled=false;
            Verify("single hero summons original four entries plus three bonus",adds.Length==7&&boss.SummonsSpawned==7);
            Verify("summoned units spread across original section nodes",adds.Select(a=>a.transform.position).Distinct().Count()>=4);
            Verify("summon entry order matches Hound Spitter Warrior Treant",adds.Take(4).Select(a=>a.definition.id).SequenceEqual(c.Ability("Spawn").summons));
            Verify("summoned units retain original no-loot and level metadata",adds.All(a=>a.disableLoot&&a.summonedBonusLevel==4&&a.GetComponent<CombatEntity>().isSummon));
            Verify("active summons lock another summon cast",!boss.TryCast(ForestBossMove.Spawn));foreach(var add in adds){add.GetComponent<CombatEntity>().Damage(99999,player);run.encounter.MonsterDied(add);}yield return null;
            Verify("summon deaths count once but grant no gold XP or regen drops",run.encounter.Killed==kills+7&&flow.economy.KillGoldDropped==gold&&flow.economy.KillExperienceDropped==xp);
            boss.hardVariant=true;Verify("special attack stays gated above sixty percent",!boss.TryCast(ForestBossMove.SpecialAtk));entity.Damage(entity.maxHealth*.45f,player,pure:true);entity.Relocate(origin,Quaternion.identity);player.Relocate(origin+Vector3.forward*10,Quaternion.identity);
            Verify("low-health special cast becomes available",boss.TryCast(ForestBossMove.SpecialAtk));yield return new WaitForSeconds(2.9f);Capture("boss-special-warning");yield return WaitBoss(boss);Verify("special creates ten original forward segments",boss.SpecialSegments==10);
            // Player death cancels all owned sequences even while the defeat menu freezes game time.
            Verify("boss starts ring before player death",boss.TryCast(ForestBossMove.MainSkill,true));yield return new WaitForSeconds(1);player.invulnerableUntil=0;player.Damage(99999,entity,pure:true);yield return null;
            Verify("player death cancels boss warnings and future damage",!boss.Acting && boss.ActiveHazards==0 && boss.ActiveEffects==0);player.ResetEntity();player.invulnerableUntil=999999;flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            // A real cast remains uninterrupted by ordinary hit animations, then cancels on death.
            boss.hardVariant=false;entity.Relocate(origin,Quaternion.identity);player.Relocate(origin+Vector3.forward*8,Quaternion.identity);if(boss.MainConfig==1){boss.TryCast(ForestBossMove.MainSkill,true);yield return WaitBoss(boss);}
            Verify("boss begins final real ring cast",boss.TryCast(ForestBossMove.MainSkill,true));yield return new WaitForSeconds(1);
            Verify("live cast owns outstanding projectile and FX objects",boss.ActiveHazards>0&&boss.ActiveEffects>0);entity.Damage(999999,player,pure:true);yield return null;
            Verify("boss death clears projectiles warnings and action lock",!boss.Acting&&boss.ActiveHazards==0&&boss.ActiveEffects==0&&FindObjectsOfType<ForestBossMissile>().Length==0);
            int count=boss.MissilesFired;yield return new WaitForSeconds(.8f);Verify("dead boss never schedules another wave",boss.MissilesFired==count&&!boss.TryCast(ForestBossMove.Attack,true));
            Verify("actual boss kill preserves ordinary boss reward path",flow.economy.KillExperienceDropped>xp);run.encounter.enabled=true;area.cleared=true;yield return null;
            Verify("boss room proceeds into existing soul stage",flow.bossRewards.Phase==BossSoulPhase.Waiting&&!flow.RunCompleted);Capture("boss-death");
            run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;yield return null;
            Verify("restart clears all boss hazard and warning instances",FindObjectsOfType<OriginalForestBoss>().Length==0&&FindObjectsOfType<ForestBossHazard>().Length==0&&FindObjectsOfType<ForestBossMissile>().Length==0&&run.encounter.Spawned==0);
            // Exercise pool selection through the actual enemy update loop, without forced casts.
            EconomyTravel(node);yield return null;run.encounter.StopAllCoroutines();run.encounter.enabled=false;area=run.encounter.Room.areas.First(a=>a.selected);area.activated=true;
            foreach(bool hard in new[]{false,true})
            {
                var autonomous=SpawnTestBoss(area);var ai=autonomous.GetComponent<OriginalForestBoss>();ai.hardVariant=hard;ai.Entity.Relocate(origin,Quaternion.identity);player.Relocate(origin+Vector3.forward*8,Quaternion.identity);player.invulnerableUntil=999999;
                Time.timeScale=6;float deadline=Time.realtimeSinceStartup+20;
                while(Time.realtimeSinceStartup<deadline && (hard?!ai.History.Any(h=>h.StartsWith("Spawn:")) || !ai.History.Any(h=>h.StartsWith("AltSkill:")):!ai.History.Any(h=>h.StartsWith("MainSkill:"))))yield return null;
                Verify("autonomous boss selects original pool "+hard,hard?ai.History.Any(h=>h.StartsWith("Spawn:"))&&ai.History.Any(h=>h.StartsWith("AltSkill:")):ai.History.Any(h=>h.StartsWith("MainSkill:")),string.Join(",",ai.History));
                Verify("autonomous pool excludes other variant skills "+hard,hard?!ai.History.Any(h=>h.StartsWith("MainSkill:")||h.StartsWith("DelayedAtk:")):!ai.History.Any(h=>h.StartsWith("AltSkill:")||h.StartsWith("Spawn:")||h.StartsWith("SpecialAtk:")));
                autonomous.gameObject.SetActive(false);Destroy(autonomous.gameObject);foreach(var add in run.encounter.monsters.Where(m=>m!=null&&m!=autonomous).ToArray()){add.gameObject.SetActive(false);Destroy(add.gameObject);}run.encounter.monsters.Clear();yield return null;Time.timeScale=1;
            }
            run.encounter.enabled=true;run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;

        }
    }
}

