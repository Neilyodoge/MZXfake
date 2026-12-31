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
        private IEnumerator WaitSoulReady()
        {float end=Time.realtimeSinceStartup+9;while(run.flow.bossRewards.Phase!=BossSoulPhase.Ready && Time.realtimeSinceStartup<end)yield return null;Verify("soul becomes interactable after death and shrine delays",run.flow.bossRewards.Phase==BossSoulPhase.Ready);}
        private IEnumerator CollectSoulStars()
        {
            var service=run.flow.bossRewards;float end=Time.realtimeSinceStartup+8;
            while(!service.ReadyToFinish && Time.realtimeSinceStartup<end)
            {
                var star=service.Stars.FirstOrDefault();if(star!=null){run.round.player.Relocate(star.transform.position+Vector3.up*.08f,Quaternion.identity);service.InteractStardust();}
                yield return null;
            }
        }
        private IEnumerator ResolveSoul()
        {
            var flow=run.flow;var service=flow.bossRewards;flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;
            yield return WaitSoulReady();run.round.player.Relocate(service.SoulPosition+Vector3.up*.08f,Quaternion.identity);yield return null;
            Verify("forest boss offers actual free-upgrade UI",service.OpenSoul());yield return null;
            Verify("forest soul base slot gets actual EventSystem click",Click(flow.progression.view.slotButtons[0]));
            Verify("forest soul free upgrade gets actual EventSystem click",Click(flow.progression.view.upgrade));run.round.player.GetComponent<CombatInput>().enabled=false;
            yield return CollectSoulStars();flow.economy.FlushPickups();
            Verify("forest normal soul awards eighteen interactable stardust",service.StardustReleased==18 && service.Stardust>=18 && service.ReadyToFinish);
            Verify("forest free upgrade has arrived",flow.ranks[0]==2 && !service.UpgradeInFlight);
            Verify("forest settlement becomes available after reward collection",flow.FinishForest());
        }
        private IEnumerator VerifyBossRewards()
        {
            var flow=run.flow;var service=flow.bossRewards;var player=run.round.player;var p=flow.progression;var economy=flow.economy;
            flow.Begin();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;yield return null;
            Verify("boss catalog includes six original visual prefabs",service!=null && service.catalog.soul!=null && service.catalog.stardust!=null && service.catalog.regen!=null && service.catalog.healProjectile!=null && service.catalog.upgradeProjectile!=null && service.catalog.healEffect!=null);
            Verify("soul name comes from original Chinese localization",service.catalog.soulName=="贝尔福梅特的灵魂");
            Verify("serialized normal difficulty adds two stardust",service.catalog.bossStardust==18);
            Verify("serialized regen projectile heals once at 12.5 percent",service.catalog.healRatio==.125f && service.catalog.healRange==10);
            Verify("serialized regen orb has no timeout magnet",service.catalog.regen.expirationTime==16 && !service.catalog.regen.motion.enableTimeoutMagnet && service.catalog.regen.motion.pickupDelay==.5f && service.catalog.regen.motion.attractionRange==5);
            Verify("original category regen chance scales with hero health",Mathf.Abs(service.RegenChance(ForestMonsterKind.Scarab,1)-.0025f)<.00001f && Mathf.Abs(service.RegenChance(ForestMonsterKind.Hound,.5f)-.0375f)<.00001f && service.RegenChance(ForestMonsterKind.BossDemon,0)==1);
            var attacker=new GameObject("RegenTestSource").AddComponent<CombatEntity>();attacker.faction=1;player.invulnerableUntil=0;player.Damage(110,attacker,pure:true);float wounded=player.Health;
            var orb=service.SpawnRegen(player.transform.position+Vector3.right*2);yield return new WaitForSeconds(.1f);
            Verify("fresh orb is not instantly collected",!orb.Collected && player.Health==wounded);
            flow.Show(GameplayWindow.Pause);float age=orb.Age,expiry=orb.ExpirationAge;yield return new WaitForSecondsRealtime(.15f);
            Verify("pause freezes regen motion and expiration",orb.Age==age && orb.ExpirationAge==expiry && !orb.Collect());flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            yield return new WaitForSeconds(.6f);Capture("regen-orb");float timeout=Time.realtimeSinceStartup+5;
            while(orb!=null && !orb.Collected && Time.realtimeSinceStartup<timeout){player.Relocate(orb.transform.position+Vector3.up*.08f,Quaternion.identity);yield return null;}
            Verify("regen pickup launches a directed healing effect",orb!=null && orb.Collected);
            while(service.Projectiles>0 && Time.realtimeSinceStartup<timeout)yield return null;
            Verify("regen flight restores exactly 12.5 percent max health",Mathf.Abs(player.Health-(wounded+27.5f))<.01f && service.HealArrivals==1);
            Verify("collected regen cannot heal twice",orb==null || !orb.Collect());
            player.Heal(10000);orb=service.SpawnRegen(player.transform.position);yield return new WaitForSeconds(.6f);timeout=Time.realtimeSinceStartup+5;
            while(orb!=null && !orb.Collected && Time.realtimeSinceStartup<timeout){player.Relocate(orb.transform.position+Vector3.up*.08f,Quaternion.identity);yield return null;}
            while(service.Projectiles>0 && Time.realtimeSinceStartup<timeout)yield return null;
            Verify("full-health heroes still consume original regen orb",service.HealArrivals==2 && player.Health==player.maxHealth);
            orb=service.SpawnRegen(player.transform.position+Vector3.right*45);orb.expirationTime=1.2f;yield return new WaitForSeconds(.6f);Verify("distant orb consumes no-target expiry budget",orb!=null && !orb.Attracted && orb.ExpirationAge>.5f);
            float previous=orb.ExpirationAge;player.Relocate(orb.transform.position+Vector3.right*3,Quaternion.identity);yield return new WaitForSeconds(.04f);
            Verify("attraction acquires an eligible hero",orb!=null && orb.Attracted);player.Relocate(player.transform.position+Vector3.right*100,Quaternion.identity);yield return new WaitForSeconds(.8f);
            Verify("valid attraction preserves orb beyond total expiration age",orb!=null && !orb.Collected && orb.Age>1.2f && orb.ExpirationAge<previous+.1f);
            player.Damage(10000,attacker,pure:true);yield return new WaitForSeconds(.8f);Verify("lost dead target resumes original accumulated expiry",orb==null || orb.Collected);
            player.ResetEntity();flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            orb=service.SpawnRegen(player.transform.position+Vector3.right*30);economy.DropCurrency(false,7,player.transform.position+Vector3.right*30);int dust=p.DreamDust;
            Verify("healing orbs do not enter currency dust totals",economy.PendingDust==7);int node=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(0,i));EconomyTravel(node);yield return null;
            Verify("travel settles currency and discards local regen without healing",p.DreamDust==dust+7 && !service.RegenOrbs.Any());
            run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;player.invulnerableUntil=999999;
            int boss=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.nodes[i].type==WorldNodeType.ExitBoss);EconomyTravel(boss);yield return null;yield return ClearRoom(false);
            Verify("real forest boss death starts a soul stage without victory pause",service.Phase==BossSoulPhase.Waiting && !flow.RunCompleted && flow.Window==GameplayWindow.None && service.ExitLocked);
            Verify("boss kill guarantees a real regen orb",service.RegenOrbs.Any() || service.HealArrivals>0);
            Verify("boss waiting locks legal travel",!run.CanTravel(Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(boss,i))));
            service.BeginSoul();Verify("repeated room clear cannot create a second soul",FindObjectsOfType<BossSoulVisual>().Length==0 && service.Phase==BossSoulPhase.Waiting);
            float before=Time.time;flow.Show(GameplayWindow.Pause);yield return new WaitForSecondsRealtime(.1f);Verify("boss death timer respects pause",Time.time==before && service.Phase==BossSoulPhase.Waiting);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            yield return new WaitForSeconds(3);Verify("soul cannot appear before original four seconds",service.Phase==BossSoulPhase.Waiting && !service.OpenSoul());
            yield return WaitSoulReady();Verify("soul uses original world effect exactly once",FindObjectsOfType<BossSoulVisual>().Length==1);Capture("boss-soul");
            player.Relocate(service.SoulPosition+Vector3.right*12,Quaternion.identity);Verify("distant soul cannot open selection",!service.OpenSoul());player.Relocate(service.SoulPosition+Vector3.up*.08f,Quaternion.identity);
            var rng=new DewRandom(170);var gem=p.Roll(true,rng);gem.definition=Array.FindIndex(p.catalog.gems,g=>g.kind==GemKind.Wind);gem.quality=30;var bag=p.Roll(true,rng);p.items.AddRange(new[]{gem,bag});p.Equip(gem.id,0);economy.FlushPickups();dust=p.DreamDust;
            Verify("soul opens actual equipped-item UI",service.OpenSoul());yield return null;Capture("boss-soul-selection");
            Verify("soul selection pauses through existing equipment panel",flow.Window==GameplayWindow.Skills && Time.timeScale==0 && service.SelectionActive);
            Verify("soul provider blocks ordinary equip unequip and dust edits",!p.CanEdit && !p.Equip(bag.id,3) && !p.Unequip(gem.id) && !p.Dismantle(bag.id) && !p.Upgrade(gem.id));
            Verify("soul provider hides removal actions",!p.view.drop.gameObject.activeSelf && !p.view.unequip.gameObject.activeSelf && !p.view.merge.gameObject.activeSelf);
            p.Select(bag.id);Verify("soul rejects unequipped inventory",!service.CanConfirm && !service.Confirm());
            flow.Back();Verify("cancel leaves the once-per-hero reward unused",!service.Used && service.NearbySoul && !service.SelectionActive);player.GetComponent<CombatInput>().enabled=false;
            Verify("soul can reopen after cancel",service.OpenSoul());p.Select(gem.id);yield return null;
            Verify("soul shows free price without dust requirement",service.CanConfirm && p.view.upgrade.GetComponentInChildren<TMPro.TMP_Text>().text.Contains("免费"));
            Verify("soul upgrade receives actual EventSystem click",Click(p.view.upgrade));player.GetComponent<CombatInput>().enabled=false;
            Verify("soul records use and launches upgrade before applying quality",service.Used && service.UpgradeInFlight && gem.quality==30 && p.DreamDust==dust && !service.SelectionActive && flow.Window==GameplayWindow.None);
            Verify("soul repeated confirm cannot award twice",!service.Confirm() && !service.OpenSoul());
            yield return new WaitForSeconds(.12f);Verify("soul gold and dust release before stardust",service.GoldReleased>=20 && service.GoldReleased<=30 && service.DustReleased>=30 && service.DustReleased<=40 && service.StardustReleased==0 && service.ExitLocked);
            yield return new WaitForSeconds(.6f);Verify("stardust releases after original half second",service.StardustReleased==18 && service.Stars.Any());
            timeout=Time.realtimeSinceStartup+5;while(service.UpgradeInFlight && Time.realtimeSinceStartup<timeout)yield return null;
            Verify("upgrade projectile adds serialized eighty quality on arrival",gem.quality==110 && !service.UpgradeInFlight);
            yield return new WaitForSeconds(.7f);Verify("soul unlocks after full reward sequence while play continues",service.Phase==BossSoulPhase.Unlocked && flow.RunCompleted && !service.ExitLocked && flow.Window==GameplayWindow.None);
            Verify("forest settlement waits for physical stardust collection",!flow.FinishForest());
            var firstStar=service.Stars.First();int balance=service.Stardust;player.Relocate(firstStar.transform.position+Vector3.right*10,Quaternion.identity);Verify("stardust requires original nearby interaction",!firstStar.Collect());player.Relocate(firstStar.transform.position+Vector3.up*.08f,Quaternion.identity);yield return new WaitForSeconds(.4f);
            Verify("stardust original pickup credits amount once",firstStar.Collect() && service.Stardust==balance+firstStar.Amount && !firstStar.Collect());Capture("boss-stardust");
            yield return CollectSoulStars();economy.FlushPickups();Verify("boss reward bundle conserves eighteen stardust",service.Stardust==18 && !service.Stars.Any() && service.ReadyToFinish);
            Verify("boss dust and gold settle exactly once",p.DreamDust==dust+service.DustReleased && flow.Gold>=service.GoldReleased);flow.hud.RefreshNow();
            var label=flow.hud.transform.Find("Playing View/Hero InfoBar/Currency Display/Stardust Group/Stardust Text").GetComponent<TMPro.TMP_Text>();Verify("original HUD stardust text shows live wallet",label!=null && label.text=="18");
            int neighbor=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(boss,i));EconomyTravel(neighbor);run.Session.ClearCurrent();flow.RoomCleared();
            Verify("non-boss clearing after boss does not reopen victory or pause play",flow.Window==GameplayWindow.None && Time.timeScale==1);EconomyTravel(boss);yield return null;
            Verify("revisiting resolved boss preserves settlement without a second reward",service.ReadyToFinish && service.Used && service.Stardust==18 && !service.OpenSoul());
            Verify("forest settlement opens original victory panel",flow.FinishForest() && flow.Window==GameplayWindow.Victory && Time.timeScale==0);
            // Both character memory and base skills use the same free arrival route.
            foreach(bool characterBase in new[]{false,true})
            {
                run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;EconomyTravel(boss);yield return null;run.encounter.enabled=false;run.CompleteRoom();
                DreamItem memory=null;int charges=0;
                if(!characterBase){memory=p.Roll(false,new DewRandom(722));memory.definition=Array.FindIndex(p.catalog.memories,m=>m.kind==MemoryKind.SparklingWaterGun);p.items.Add(memory);p.Equip(memory.id,1);p.TryCast(1,Vector3.forward);charges=p.Charges(1);}
                yield return WaitSoulReady();player.Relocate(service.SoulPosition+Vector3.up*.08f,Quaternion.identity);
                if(!characterBase){p.TryCast(1,Vector3.forward);charges=p.Charges(1);}
                service.OpenSoul();yield return null;
                if(characterBase)Verify("base R slot gets actual soul selection click",Click(p.view.slotButtons[3]));else p.Select(memory.id);
                Verify("memory soul upgrade gets actual click "+characterBase,Click(p.view.upgrade));player.GetComponent<CombatInput>().enabled=false;
                timeout=Time.realtimeSinceStartup+3;while(service.UpgradeInFlight && Time.realtimeSinceStartup<timeout)yield return null;
                Verify("free soul memory level applies on arrival "+characterBase,characterBase?flow.ranks[1]==2:memory.level==2);
                if(!characterBase)Verify("free upgrade preserves spent charge bank",p.Charges(1)==charges);
                Verify("free soul memory level consumes no dust "+characterBase,p.DreamDust==0 || p.DreamDust<=service.DustReleased);yield return new WaitForSeconds(.9f);
                run.encounter.enabled=true;
            }
            run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;EconomyTravel(boss);yield return null;run.encounter.enabled=false;run.CompleteRoom();yield return WaitSoulReady();player.Relocate(service.SoulPosition+Vector3.up*.08f,Quaternion.identity);service.OpenSoul();service.SelectBase(0);service.Confirm();
            Verify("restart test begins with active upgrade and delayed rewards",service.UpgradeInFlight && service.Phase==BossSoulPhase.Releasing);run.encounter.enabled=true;
            // Restart during an active upgrade/reward sequence must cancel all callbacks.
            run.RestartRun();run.ShowMap(false);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            yield return new WaitForSeconds(1);Verify("restart cancels delayed upgrade currency and soul",flow.ranks.All(r=>r==1) && p.DreamDust==0 && flow.Gold==0 && service.Stardust==0 && service.Phase==BossSoulPhase.None && !service.Used && service.Projectiles==0 && !service.RegenOrbs.Any() && !service.Stars.Any());
            Destroy(attacker.gameObject);
        }
    }
}
