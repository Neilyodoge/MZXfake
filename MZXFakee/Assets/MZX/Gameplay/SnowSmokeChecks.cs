using System;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.Combat;
using MZXFake.World;
using MZXFake.Rendering;
namespace MZXFake.Gameplay
{
    public sealed partial class GameplaySmokeRunner
    {
        private IEnumerator VerifySnow()
        {
            var flow=run.flow;var player=run.round.player;var p=flow.progression;
            flow.Begin();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;player.invulnerableUntil=999999;Time.timeScale=6;
            Verify("snow route configured with 18 original rooms and 6 enemy definitions",run.HasNextZone && run.snowCatalog.rooms.Length==18 && run.snowGameplay.monsters.Length==6);
            Verify("zone travel blocked before boss settlement",!flow.ContinueDream() && !run.AdvanceZone());
            var all=OriginalWorldDefinition.Load();Verify("snow is a source tier-one candidate",all.Zone("Zone_SnowMountain").zoneTier==1);
            foreach(int node in Route(run.Session.CurrentNode,run.Session.Layout.bossNode))
            {if(!run.Session.Cleared[run.Session.CurrentNode])yield return ClearRoom(false);Verify("forest route to next zone remains reachable "+node,run.Travel(node));player.GetComponent<CombatInput>().enabled=false;}
            yield return ClearRoom(false);yield return WaitSoulReady();player.Relocate(flow.bossRewards.SoulPosition+Vector3.up*.08f,Quaternion.identity);yield return null;
            Verify("boss exit stays locked before soul collection",flow.bossRewards.ExitLocked && !flow.ContinueDream());
            Verify("forest soul opens before cross-zone travel",flow.bossRewards.OpenSoul());flow.bossRewards.SelectBase(0);Verify("forest soul confirms one free upgrade",flow.bossRewards.Confirm());
            player.GetComponent<CombatInput>().enabled=false;yield return CollectSoulStars();flow.economy.FlushPickups();
            var item=p.CreateUnique(MemoryKind.Hysteria,1);p.items.Add(item);p.Equip(item.id,1);flow.AddGold(123);p.AddDreamDust(456);flow.ReceiveExperience(90);
            int gold=flow.Gold,dust=p.DreamDust,level=flow.Level,star=flow.bossRewards.Stardust,rank=flow.ranks[0],id=item.id;float hp=player.Health;
            Verify("real soul settlement enables next zone",flow.bossRewards.ReadyToFinish && flow.RunCompleted);
            Verify("actual progression enters snow",flow.ContinueDream());yield return null;player.GetComponent<CombatInput>().enabled=false;
            Verify("zone identity and graph advance without restarting run",run.zoneId=="Zone_SnowMountain" && run.ZoneIndex==1 && run.Session.CurrentNode==0 && run.catalog==run.snowCatalog && run.encounter.catalog==run.snowGameplay);
            Verify("cross-zone progress preserves items and hero state",p.Equipped(1)?.id==id && flow.Gold==gold && p.DreamDust==dust && flow.Level==level && flow.bossRewards.Stardust==star && flow.ranks[0]==rank && Mathf.Abs(player.Health-hp)<.01f);
            Verify("new zone clears old boss lock and room completion",!flow.RunCompleted && flow.bossRewards.Phase==BossSoulPhase.None && !flow.bossRewards.ExitLocked);
            Verify("snow status names original zone",run.statusText.text.Contains("破碎雪山"));Capture("snow-start");
            int sections=0;
            foreach(var art in run.snowCatalog.rooms)
            {
                int next=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(n=>run.Session.Layout.Connected(run.Session.CurrentNode,n));
                run.Session.ClearCurrent();var node=run.Session.Layout.nodes[next];node.room=art.id;node.roomRotIndex=-1;node.type=art.id.Contains("Boss")?WorldNodeType.ExitBoss:WorldNodeType.Combat;run.Session.Layout.nodes[next]=node;
                Verify(art.id+" loads source environment",run.Travel(next));yield return null;player.GetComponent<CombatInput>().enabled=false;
                var room=run.encounter.Room;sections+=room.areas.Length;
                Verify(art.id+" original navigation and rendering present",room.NavigationReady && room.bakedNavigation!=null && run.CurrentEnvironment.GetComponent<OriginalRoomRendering>()!=null);
                Verify(art.id+" original spawn is on reachable navmesh",NavMesh.SamplePosition(player.transform.position,out var spawn,2,NavMesh.AllAreas));
                foreach(var area in room.areas)
                {
                    Verify(art.id+" polygon "+area.sourcePath,area.anchor!=null && area.polygon.Length>=3 && area.nodes.Length>0 && area.nodes.Any(n=>NavMesh.SamplePosition(n,out var sampled,2,NavMesh.AllAreas)));
                }
                Verify(art.id+" has no missing material binding",run.CurrentEnvironment.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled).All(r=>r.sharedMaterials.All(m=>m!=null && m.shader!=null && m.shader.isSupported)));
            }
            Verify("snow original sections were restored",sections>18,"sections="+sections);
            // Exercise live spawned enemy movement, source attack visuals and death rewards in an ordinary snow room.
            var combatArt=run.snowCatalog.rooms.First(a=>a.id.Contains("Combat"));int destination=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(n=>run.Session.Layout.Connected(run.Session.CurrentNode,n));
            run.Session.ClearCurrent();var entry=run.Session.Layout.nodes[destination];entry.room=combatArt.id;entry.type=WorldNodeType.Combat;run.Session.Layout.nodes[destination]=entry;run.Travel(destination);yield return null;
            run.encounter.StopAllCoroutines();foreach(var area in run.encounter.Room.areas){area.selected=false;area.activated=false;}
            var arena=run.encounter.Room.areas.First();player.Relocate(arena.nodes[arena.nodes.Length/2]+Vector3.up*.08f,Quaternion.identity);Time.timeScale=1;
            var spawnMethod=typeof(ForestEncounter).GetMethod("SpawnAt",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            foreach(var def in run.snowGameplay.monsters)
            {
                var e=(ForestEnemy)spawnMethod.Invoke(run.encounter,new object[]{def,arena,false});var live=e.GetComponent<OriginalSnowEnemy>();yield return null;e.enabled=false;
                Verify(def.id+" original local AI and damage attached",live!=null && live.catalog.attacks.Length==31 && def.art.model!=null && def.health>0 && def.damage>0);
                var position=FloorForSnow(player.transform.position+Vector3.forward*3);e.GetComponent<CombatEntity>().Relocate(position,Quaternion.LookRotation(player.transform.position-position));
                string suffix=def.kind==ForestMonsterKind.BossSkoll?"Whirlwind":def.kind==ForestMonsterKind.Scavenger?"Throw":def.kind==ForestMonsterKind.SnowWolf?"Pounce":def.kind==ForestMonsterKind.VikingWarrior?"SpawnSword":"Atk";
                Verify(def.id+" source attack starts "+suffix,live.Cast(suffix));float end=Time.realtimeSinceStartup+10;while(live.Acting && Time.realtimeSinceStartup<end)yield return null;
                Verify(def.id+" source attack releases its action lock",!live.Acting && live.Casts==1);
                if(def.kind==ForestMonsterKind.Scavenger)Verify("scavenger throws original projectile",live.Projectiles==1);
                if(def.kind==ForestMonsterKind.BossSkoll)Capture("snow-skoll");
                if(def.kind==ForestMonsterKind.SnowWolf){player.Heal(999999);player.invulnerableUntil=0;player.Relocate(FloorForSnow(e.transform.position+e.transform.forward),Quaternion.identity);float before=player.Health;Verify("snow wolf basic attack starts with original footprint",live.Cast("Atk"));float wait=Time.realtimeSinceStartup+3;while(live.Acting && Time.realtimeSinceStartup<wait)yield return null;float expected=e.EffectiveDamage*.8f*100/(100+player.armor);Verify("snow wolf original 0.8 AD damage hits once",Mathf.Abs(before-player.Health-expected)<.1f,"expected="+expected+" actual="+(before-player.Health));player.Heal(999999);player.invulnerableUntil=999999;}
                int exp=flow.economy.KillExperienceDropped,coins=flow.economy.KillGoldDropped;e.GetComponent<CombatEntity>().Damage(999999,player);yield return null;
                Verify(def.id+" deaths grant original category rewards",flow.economy.KillExperienceDropped>exp && flow.economy.KillGoldDropped-coins>=Mathf.FloorToInt(flow.growthCatalog.goldByType[flow.growthCatalog.Type(def.kind)]*(1-flow.growthCatalog.goldDeviation)) && flow.economy.KillGoldDropped-coins<=Mathf.CeilToInt(flow.growthCatalog.goldByType[flow.growthCatalog.Type(def.kind)]*(1+flow.growthCatalog.goldDeviation)));
                Verify(def.id+" death cancels active FX and actions",!live.Acting);flow.economy.FlushPickups();
            }
            yield return null;Capture("snow-combat");
            flow.BeginZone();Time.timeScale=6;
            int fightNode=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(n=>run.Session.Layout.Connected(run.Session.CurrentNode,n));run.Session.ClearCurrent();run.Session.Cleared[fightNode]=false;var fight=run.Session.Layout.nodes[fightNode];fight.room=combatArt.id;fight.type=WorldNodeType.Combat;run.Session.Layout.nodes[fightNode]=fight;Verify("snow actual combat room enters uncleared",run.Travel(fightNode));player.GetComponent<CombatInput>().enabled=false;
            yield return ClearRoom(false);Verify("snow original wave encounter reaches room completion",run.Session.Cleared[fightNode] && run.encounter.Spawned>0 && run.encounter.Killed==run.encounter.Spawned);
            int snowBossNode=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(n=>run.Session.Layout.Connected(run.Session.CurrentNode,n));run.Session.ClearCurrent();run.Session.Cleared[snowBossNode]=false;var bossEntry=run.Session.Layout.nodes[snowBossNode];bossEntry.room=run.snowCatalog.rooms.First(r=>r.id.Contains("Boss")).id;bossEntry.type=WorldNodeType.ExitBoss;run.Session.Layout.nodes[snowBossNode]=bossEntry;Verify("snow boss arena loads original boss spawn rule",run.Travel(snowBossNode));player.GetComponent<CombatInput>().enabled=false;
            yield return ClearRoom(false);Verify("snow boss was actually spawned and defeated",run.encounter.monsters.Any(m=>m!=null && m.definition.kind==ForestMonsterKind.BossSkoll && !m.GetComponent<CombatEntity>().IsAlive));
            yield return WaitSoulReady();player.Relocate(flow.bossRewards.SoulPosition+Vector3.up*.08f,Quaternion.identity);yield return null;Verify("snow soul title follows original boss",flow.bossRewards.SoulName=="斯科尔的灵魂");Verify("snow soul opens actual free-upgrade screen",flow.bossRewards.OpenSoul());flow.bossRewards.SelectBase(0);Verify("snow free upgrade confirms",flow.bossRewards.Confirm());player.GetComponent<CombatInput>().enabled=false;yield return CollectSoulStars();Verify("snow reward collection enables terminal settlement",flow.bossRewards.ReadyToFinish && !run.HasNextZone && flow.ContinueDream() && flow.Window==GameplayWindow.Victory);Verify("snow victory names active zone",flow.summaryText.text.Contains("破碎雪山"));flow.Show(GameplayWindow.None);
            
            flow.Show(GameplayWindow.Pause);Verify("snow pause retains original UI and input lock",flow.Window==GameplayWindow.Pause && Time.timeScale==0);flow.Back();
            flow.Begin();yield return null;Verify("new game resets forest and both-zone progress",run.zoneId=="Zone_Forest" && run.ZoneIndex==0 && run.catalog==run.forestCatalog && flow.Level==1 && flow.Gold==0 && p.items.Count==0 && flow.bossRewards.Stardust==0);
            Time.timeScale=1;
        }
        private Vector3 FloorForSnow(Vector3 point)=>NavMesh.SamplePosition(point,out var floor,5,NavMesh.AllAreas)?floor.position:point;
    }
}
