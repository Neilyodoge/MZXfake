using System;
using System.Linq;
using System.Collections;
using UnityEngine;
using MZXFake.Combat;
using MZXFake.World;
namespace MZXFake.Gameplay
{
    public sealed partial class GameplaySmokeRunner
    {
        private IEnumerator VerifyGrowth()
        {
            var flow=run.flow;var economy=flow.economy;var player=run.round.player;var combat=player.GetComponent<LacertaCombat>();var catalog=flow.growthCatalog;
            flow.Begin();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;yield return null;
            Verify("serialized original maximum is thirty",flow.MaxLevel==30 && flow.Level==1 && flow.Experience==0 && flow.MaxExperience==72);
            Verify("original XP artwork is bound",flow.hud.experienceFill!=null && flow.hud.experienceDelta!=null && flow.hud.experienceFill.sprite!=null);
            Verify("initial XP artwork is empty",flow.hud.experienceFill.fillAmount==0 && flow.hud.experienceDelta.transform.localScale.x==0);
            Verify("six original currency sizes and level-up effect bound",catalog.experiencePickups.Length==3 && catalog.goldPickups.Length==3 && catalog.experiencePickups.All(p=>p!=null && p.experience && !p.gold) && catalog.goldPickups.All(p=>p!=null && p.gold && !p.experience) && catalog.levelUpEffect!=null);
            foreach(var prefab in catalog.experiencePickups.Concat(catalog.goldPickups))
            {
                Verify("generated orb contains no unavailable script "+prefab.name,!prefab.GetComponentsInChildren<Transform>(true).Any(t=>t.GetComponents<MonoBehaviour>().Any(m=>m==null)));
                Verify("original orb physics "+prefab.name,prefab.motion.pickupDelay==.2f && prefab.motion.pickupRange==.5f && prefab.motion.attractionRange==6 && prefab.motion.enableTimeoutMagnet);
            }
            Verify("experience denomination thresholds",catalog.Pickup(true,9)==catalog.experiencePickups[0] && catalog.Pickup(true,10)==catalog.experiencePickups[1] && catalog.Pickup(true,50)==catalog.experiencePickups[2]);
            Verify("gold denomination thresholds",catalog.Pickup(false,39)==catalog.goldPickups[0] && catalog.Pickup(false,40)==catalog.goldPickups[1] && catalog.Pickup(false,100)==catalog.goldPickups[2]);
            foreach(var kind in (ForestMonsterKind[])Enum.GetValues(typeof(ForestMonsterKind)))
            {
                var rng=new DewRandom(5621);int sumGold=0,sumExp=0,minExp=int.MaxValue,maxExp=0;
                for(int i=0;i<10000;i++){sumGold+=catalog.Gold(kind,rng);int exp=catalog.Experience(kind,rng);sumExp+=exp;minExp=Math.Min(minExp,exp);maxExp=Math.Max(maxExp,exp);}
                float expectedGold=kind==ForestMonsterKind.Scarab?.15f:kind==ForestMonsterKind.BossDemon?0:.8f;
                Verify("original randomized gold distribution "+kind,Mathf.Abs(sumGold/10000f-expectedGold)<.02f,sumGold.ToString());
                Verify("original exp truncation and category "+kind,kind==ForestMonsterKind.Scarab?minExp==0 && maxExp==2:kind==ForestMonsterKind.BossDemon?minExp==72 && maxExp==87:minExp==4 && maxExp==5,minExp+".."+maxExp);
            }
            int destination=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(0,i) && run.Session.Layout.nodes[i].type==WorldNodeType.Combat);EconomyTravel(destination);yield return null;run.encounter.enabled=false;
            var area=run.encounter.Room.areas.First(a=>a.selected);var spawn=typeof(ForestEncounter).GetMethod("Spawn",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            var enemy=(ForestEnemy)spawn.Invoke(run.encounter,new object[]{run.encounter.catalog.Monster("Mon_Forest_SpiderSpitter"),area});yield return null;enemy.enabled=false;
            var victim=enemy.GetComponent<CombatEntity>();victim.Relocate(player.transform.position+Vector3.forward*2,Quaternion.identity);player.invulnerableUntil=999999;
            int spawned=run.encounter.Spawned,kills=run.encounter.Killed,shots=combat.BasicAttackCount;float hp=victim.Health;
            combat.Submit(new CombatCommand{attack=true,aimPoint=victim.transform.position});float until=Time.realtimeSinceStartup+3;
            while(victim.Health>=hp && Time.realtimeSinceStartup<until)yield return null;combat.Submit(default);
            Verify("real basic projectile hits original forest enemy",combat.BasicAttackCount>shots && victim.Health<hp);
            if(victim.Health>=hp){Finish();yield break;}
            victim.Damage(10000,player,pure:true);Verify("actual death emits original category reward",!victim.IsAlive && run.encounter.Killed==kills+1 && economy.KillExperienceDropped>=4 && economy.KillExperienceDropped<=5 && flow.Experience==0 && economy.PendingExperience==economy.KillExperienceDropped);
            int goldTotal=economy.PendingGold,expTotal=economy.PendingExperience;run.encounter.MonsterDied(enemy);victim.Damage(10000,player);Verify("duplicate death cannot emit another reward",run.encounter.Killed==kills+1 && economy.PendingGold==goldTotal && economy.PendingExperience==expTotal);
            var outsider=new GameObject("UnregisteredDeadEnemy");var outsiderEntity=outsider.AddComponent<CombatEntity>();outsiderEntity.faction=1;outsiderEntity.Damage(10000,player);var outsiderEnemy=outsider.AddComponent<ForestEnemy>();outsiderEnemy.definition=enemy.definition;run.encounter.MonsterDied(outsiderEnemy);Verify("unregistered death cannot grant reward",run.encounter.Killed==kills+1 && economy.PendingExperience==expTotal);Destroy(outsider);
            var pickup=FindObjectsOfType<CurrencyPickup>().First(p=>p.experience && !p.Collected);float age=pickup.Age;Vector3 pos=pickup.transform.position;
            flow.Show(GameplayWindow.Pause);yield return new WaitForSecondsRealtime(.15f);Verify("pause freezes XP orb wallet and queued spawning",pickup.Age==age && pickup.transform.position==pos && flow.Experience==0 && economy.PendingExperience==expTotal);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            player.Relocate(pos+Vector3.up*.08f,Quaternion.identity);yield return new WaitForSeconds(2);
            Verify("XP attraction grants only upon arrival",economy.PendingExperience==0 && flow.Experience==expTotal);
            Verify("gold arrival keeps shared wallet exact",economy.PendingGold==0 && flow.Gold==goldTotal);
            Verify("collected XP cannot grant again",!pickup.Collect() && flow.Experience==expTotal);
            Vector3 orbPosition=player.transform.position+Vector3.forward*2;economy.DropRewardOrbs(true,150,orbPosition);Verify("three-way original XP split retains total across queued frames",economy.PendingExperience==150 && economy.QueuedCount==2);
            yield return null;yield return null;Verify("split schedules all three orbs",economy.QueuedCount==0 && FindObjectsOfType<CurrencyPickup>().Count(p=>p.experience && !p.Collected)==3);
            EconomyCamera(orbPosition);yield return new WaitForSeconds(.21f);Capture("growth-experience-orbs");economy.FlushPickups();Verify("explicit settlement awards exact split once",flow.Experience==expTotal+150-72 && flow.Level==2);int xp=flow.Experience;economy.FlushPickups();Verify("repeated settlement is idempotent",flow.Experience==xp);
            // Restart isolates exact threshold and wounded-health checks from the encounter.
            run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;yield return null;
            Verify("restart resets hero XP stats and pending rewards",flow.Level==1 && flow.Experience==0 && economy.PendingExperience==0 && economy.KillExperienceDropped==0 && player.maxHealth==220 && combat.attackDamage==43 && combat.abilityPower==41);
            var source=new GameObject("GrowthDamageSource").AddComponent<CombatEntity>();source.faction=1;player.invulnerableUntil=0;player.Damage(120,source,pure:true);float wounded=player.Health;
            Verify("sub-threshold experience keeps first-level stats",flow.ReceiveExperience(71) && flow.Level==1 && flow.Experience==71 && player.maxHealth==220);
            yield return new WaitForSeconds(.5f);Verify("original XP fill follows live fractional experience",Mathf.Abs(flow.hud.experienceFill.fillAmount-71/72f)<.005f && Mathf.Abs(flow.hud.experienceDelta.transform.localScale.x-71/72f)<.001f);
            Capture("growth-xp-hud");
            Verify("one point crosses exact original threshold",flow.ReceiveExperience(1) && flow.Level==2 && flow.Experience==0 && flow.MaxExperience==100);
            float expectedHealth=wounded+44+(220-wounded)*.1925f;
            Verify("level grows original max health AD and AP",Mathf.Abs(player.maxHealth-264)<.001f && combat.attackDamage==44 && combat.abilityPower==42);
            Verify("level heals max-health delta then missing health ratio",Mathf.Abs(player.Health-expectedHealth)<.005f && Mathf.Abs(flow.LastLevelHeal-(expectedHealth-wounded))<.005f);
            Verify("hero growth does not upgrade skill ranks",flow.ranks.All(r=>r==1) && combat.cannonLevel==1 && combat.burstLevel==1 && combat.IdentityLevel==1);
            yield return new WaitForSeconds(.1f);Capture("growth-level-up");flow.Show(GameplayWindow.Detail);yield return null;Verify("detail UI shows new live attack power",flow.detail.transform.Find("AD/GameObject/Value").GetComponent<TMPro.TMP_Text>().text=="44");Capture("growth-detail");flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            Verify("multiple levels preserve remainder",flow.ReceiveExperience(345) && flow.Level==4 && flow.Experience==107 && flow.MaxExperience==186 && combat.attackDamage==46 && combat.abilityPower==44 && Mathf.Abs(player.maxHealth-352)<.001f);
            economy.DropRewardOrbs(true,31,player.transform.position+Vector3.right*50);economy.DropRewardOrbs(false,301,player.transform.position+Vector3.right*50);int balance=flow.Gold;
            Verify("transition test includes unspawned XP and gold",economy.QueuedCount==4 && economy.PendingExperience==31 && economy.PendingGold==301);EconomyTravel(destination);yield return null;
            Verify("room transition settles queued and flying amounts once",flow.Experience==138 && flow.Gold==balance+301 && economy.PendingExperience==0 && economy.PendingGold==0 && economy.QueuedCount==0);
            EconomyTravel(0);yield return null;Verify("revisiting settled room cannot grant twice",flow.Experience==138 && flow.Gold==balance+301);
            flow.ReceiveExperience(int.MaxValue);Verify("huge experience caps original thirty levels safely",flow.Level==30 && flow.Experience==0 && flow.MaxExperience==0 && combat.attackDamage==72 && combat.abilityPower==70 && Mathf.Abs(player.maxHealth-1496)<.01f);
            flow.hud.RefreshNow();Verify("max level XP bar is full",flow.ExperienceFill==1 && flow.hud.experienceDelta.transform.localScale.x==1);
            Verify("max-level additional XP is ignored",!flow.ReceiveExperience(100) && flow.Level==30 && flow.Experience==0);economy.DropMonsterReward(ForestMonsterKind.Hound,player.transform.position);Verify("max level emits no new experience orb",economy.PendingExperience==0);
            economy.FlushPickups();economy.DropRewardOrbs(true,1000,player.transform.position+Vector3.right*50);economy.DropRewardOrbs(false,301,player.transform.position+Vector3.right*50);run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;yield return null;
            Verify("restart drops queued rewards and restores base hero",flow.Level==1 && flow.Experience==0 && flow.Gold==0 && economy.PendingGold==0 && economy.PendingExperience==0 && economy.QueuedCount==0 && player.Health==220 && player.maxHealth==220);
            Verify("invalid XP cannot lower or grow level",!flow.ReceiveExperience(-1) && !flow.ReceiveExperience(0) && flow.Level==1 && flow.Experience==0);
            player.invulnerableUntil=0;player.Damage(10000,source,pure:true);Verify("dead hero cannot collect XP",!flow.ReceiveExperience(72) && flow.Level==1 && flow.Experience==0);Destroy(source.gameObject);
            run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            int boss=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.nodes[i].type==WorldNodeType.ExitBoss);EconomyTravel(boss);yield return null;run.encounter.enabled=false;
            economy.DropMonsterReward(ForestMonsterKind.BossDemon,player.transform.position+Vector3.right*50);int bossExp=economy.PendingExperience;Verify("boss kill gold is zero and XP is original range",economy.PendingGold==0 && bossExp>=72 && bossExp<=87);run.CompleteRoom();
            Verify("boss death leaves XP flying while soul stage stays playable",flow.Window==GameplayWindow.None && flow.bossRewards.ExitLocked);
            yield return ResolveSoul();
            Verify("forest settlement collects boss XP before victory pause",flow.Window==GameplayWindow.Victory && economy.PendingExperience==0 && flow.Level==2 && flow.Experience==bossExp-72);
            run.RestartRun();yield return null;Verify("final restart leaves clean title-free prototype",flow.Level==1 && player.Health==220 && economy.PendingExperience==0 && economy.PendingGold==0);run.encounter.enabled=true;
        }
    }
}
