using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using MZXFake.World;
using MZXFake.Combat;

namespace MZXFake.Gameplay
{
    public sealed partial class GameplaySmokeRunner : MonoBehaviour
    {
        [Serializable] private sealed class Check {public string name,details;public bool passed;}
        [Serializable] private sealed class Report {public string utc;public bool passed;public List<Check> checks;public List<string> runtimeErrors;}
        private readonly List<Check> checks=new List<Check>();
        private readonly List<string> errors=new List<string>();
        private WorldRun run;
        private string output;
        private bool capture;
        private bool finished;
        private float bootTime;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {if(Environment.GetCommandLineArgs().Contains("--mzx-gameplay-test"))new GameObject("SilentGameplayVerification").AddComponent<GameplaySmokeRunner>();}
        private void Awake()
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"--mzx-report");output=index>=0?args[index+1]:Path.GetFullPath("Research/gameplay-test-report.json");
            bootTime=Time.realtimeSinceStartup;capture=args.Contains("--mzx-gameplay-capture");AudioListener.volume=0;Application.runInBackground=true;Application.targetFrameRate=120;Application.logMessageReceived+=Log;
        }
        private void Log(string message,string stack,LogType type)
        {
            if(type!=LogType.Error && type!=LogType.Exception && type!=LogType.Assert)return;
            var camera=Camera.main;
            errors.Add(message+" | room="+run?.CurrentRoomId+" player="+run?.round.player.transform.position+" camera="+camera?.transform.position+" rotation="+camera?.transform.rotation+" dt="+Time.deltaTime+" projection="+camera?.projectionMatrix);
        }
        private void Verify(string name,bool passed,string details="")
        {
            checks.Add(new Check{name=name,passed=passed,details=details});
            if(!passed)Debug.LogWarning("Gameplay check failed: "+name+" "+details);
            if(checks.Count%10==0){Directory.CreateDirectory(Path.GetDirectoryName(output));File.WriteAllText(output+".progress.json",JsonUtility.ToJson(new Report{utc=DateTime.UtcNow.ToString("o"),checks=checks,runtimeErrors=errors},true));}
        }
        private void Update()
        {if(!finished && (Time.realtimeSinceStartup-bootTime>180 || errors.Count>10)){Verify("background verification completed before watchdog",false,"last check="+(checks.LastOrDefault()?.name??"none"));Finish();}}
        private bool Click(Button button)
        {
            Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;
            var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            var hit=hits.FirstOrDefault(h=>h.gameObject.GetComponentInParent<Button>()==button);
            if(hit.gameObject==null)return false;
            ExecuteEvents.ExecuteHierarchy(hit.gameObject,pointer,ExecuteEvents.pointerClickHandler);return true;
        }
        private void Capture(string name)
        {
            if(!capture)return;
            try{typeof(WorldCaptureRunner).GetMethod("Capture",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,new object[]{Path.Combine(Path.GetDirectoryName(output),"gameplay-"+name+".png")});}
            catch(Exception e){Verify("offscreen capture "+name,false,e.ToString());}
        }
        private IEnumerator Start()
        {
            yield return null;yield return null;run=FindObjectOfType<WorldRun>();
            Verify("world gameplay booted",run!=null && run.flow!=null && run.encounter!=null);
            if(run==null){Finish();yield break;}
            var flow=run.flow;var catalog=run.encounter.catalog;
            if(Environment.GetCommandLineArgs().Contains("--mzx-playtest-fix-test")){yield return VerifyPlaytestFixes();Finish();yield break;}
            if(Environment.GetCommandLineArgs().Contains("--mzx-snow-test")){yield return VerifySnow();Finish();yield break;}
            if(Environment.GetCommandLineArgs().Contains("--mzx-hysteria-test")){yield return VerifyHysteria();Finish();yield break;}
            if(Environment.GetCommandLineArgs().Contains("--mzx-difficulty-test")){yield return VerifyDifficulty();Finish();yield break;}
            if(Environment.GetCommandLineArgs().Contains("--mzx-forest-boss-test")){yield return VerifyForestBoss();Finish();yield break;}
            if(Environment.GetCommandLineArgs().Contains("--mzx-boss-reward-test")){yield return VerifyBossRewards();Finish();yield break;}
            if(Environment.GetCommandLineArgs().Contains("--mzx-growth-test")){yield return VerifyGrowth();Finish();yield break;}
            if(Environment.GetCommandLineArgs().Contains("--mzx-economy-test")){yield return VerifyEconomy();Finish();yield break;}
            if(Environment.GetCommandLineArgs().Contains("--mzx-element-visual-test"))
            {
                flow.Begin();run.ShowMap(false);
                int combatNode=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(0,i)&&run.Session.Layout.nodes[i].type==WorldNodeType.Combat);
                run.Travel(combatNode);run.round.player.GetComponent<CombatInput>().enabled=false;run.round.player.invulnerableUntil=999999;
                yield return ClearRoom(false);yield return VerifyElementals();yield return VerifyColdLight();yield return VerifyMemoryExpansion();yield return VerifyBuildcraft();Finish();yield break;
            }
            Verify("title is initial interactive screen",flow.Window==GameplayWindow.Title && flow.startButton.gameObject.activeInHierarchy);
            Verify("title pauses gameplay",Time.timeScale==0 && !run.round.player.GetComponent<CombatInput>().enabled);
            Verify("default scene includes six original monsters",catalog.monsters.Length==6);
            foreach(var monster in catalog.monsters)
            {
                Verify(monster.id+" original model and animation bound",monster.prefab!=null && monster.art.model!=null && monster.art.idle!=null && monster.art.run!=null && monster.art.attack!=null && monster.art.death!=null);
                Verify(monster.id+" original stats restored",monster.health>0 && monster.damage>0 && monster.population>0 && monster.range>0);
                Verify(monster.id+" default skin has no mirage decorations",!monster.prefab.GetComponentsInChildren<Transform>(true).Any(t=>t.name.StartsWith("Deco -")&&t.gameObject.activeSelf));
            }
            Verify("original forest wave parameters",catalog.Rule("spawn_Forest_Default").wavesMin==2 && catalog.Rule("spawn_Forest_Default").wavesMax==3 && catalog.Rule("spawn_Forest_Default").entries.Length==5);
            Verify("all forest prefabs carry original gameplay",run.catalog.rooms.All(r=>r.environment.GetComponent<ForestRoomGameplay>()!=null));
            Verify("all 42 original section polygons restored",run.catalog.rooms.Sum(r=>r.environment.GetComponent<ForestRoomGameplay>().areas.Length)==42);
            Verify("all 25 room navigation assets included",run.catalog.rooms.All(r=>r.environment.GetComponent<ForestRoomGameplay>().bakedNavigation!=null));
            Verify("navigation contains real triangles",NavMesh.CalculateTriangulation().indices.Length>100);
            Capture("title");
            flow.Back();Verify("title escape keeps title visible",flow.Window==GameplayWindow.Title);
            Verify("title settings actual click",Click(flow.title.transform.Find("Main Section/Main Buttons/Settings").GetComponent<Button>()));yield return null;
            Verify("title settings stays outside gameplay",flow.Window==GameplayWindow.Settings && !flow.HasStarted);flow.Back();yield return null;
            Verify("title settings returns to title",flow.Window==GameplayWindow.Title);
            Verify("title skills actual click",Click(flow.title.transform.Find("Main Section/Main Buttons/Recollections").GetComponent<Button>()));yield return null;
            Verify("title skills hides combat HUD",flow.Window==GameplayWindow.Skills && !flow.hud.transform.Find("Playing View").gameObject.activeSelf);
            flow.Back();yield return null;Verify("title skills returns to title",flow.Window==GameplayWindow.Title);
            Verify("start button receives actual EventSystem click",Click(flow.startButton));yield return null;yield return null;
            Verify("start opens route selection",run.MapVisible && flow.HasStarted && run.Session.CurrentNode==0);
            Capture("map");
            int destination=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(0,i)&&run.Session.Layout.nodes[i].type==WorldNodeType.Combat);
            var node=run.map.nodeParent.GetComponentsInChildren<OriginalWorldNode>().First(n=>n.Index==destination);
            Verify("map receives actual node click",Click(node.button));yield return null;
            yield return new WaitForSecondsRealtime(1.15f);Verify("node click loads combat room",run.Session.CurrentNode==destination && !run.MapVisible);
            run.round.player.GetComponent<CombatInput>().enabled=false;run.round.player.invulnerableUntil=999999;
            Verify("uncleared combat cannot travel",!run.Travel(0));
            Verify("room uses original player spawn",Vector3.Distance(run.round.player.transform.position,run.catalog.Find(run.CurrentRoomId).heroSpawn)<.5f);
            Verify("room has navigable floor",NavMesh.SamplePosition(run.round.player.transform.position,out var sample,2,NavMesh.AllAreas));
            run.flow.Show(GameplayWindow.Pause);float paused=Time.time;
            yield return new WaitForSecondsRealtime(.15f);Verify("pause stops simulated time",Mathf.Abs(Time.time-paused)<.001f);
            Capture("pause");
            var settingsButton=flow.pause.transform.Find("Main Section Buttons/Settings").GetComponent<Button>();
            Verify("pause settings actual click",Click(settingsButton));yield return null;
            Verify("settings view opened",flow.Window==GameplayWindow.Settings);
            var settings=flow.settings.GetComponent<OriginalSettingsController>();settings.Category(2);yield return null;Capture("settings");
            Verify("volume setting label has readable dimensions",settings.masterVolume.transform.parent.Find("Name Text").GetComponent<RectTransform>().rect.width>100);
            var volumeScreen=RectTransformUtility.WorldToScreenPoint(null,settings.masterVolume.transform.parent.Find("Name Text").position);
            Verify("volume setting label appears inside screen",volumeScreen.x>0 && volumeScreen.x<Screen.width && volumeScreen.y>0 && volumeScreen.y<Screen.height,volumeScreen.ToString());
            Verify("volume setting percentage matches actual value",settings.masterVolume.GetComponentInChildren<TMPro.TMP_Text>().text==Mathf.RoundToInt(settings.masterVolume.value*100)+"%");
            settings.masterVolume.value=.33f;Verify("settings slider changes actual value",Mathf.Abs(settings.masterVolume.value-.33f)<.001f);
            Verify("settings apply actual click",Click(settings.apply));Verify("testing stays muted",AudioListener.volume==0);
            flow.Show(GameplayWindow.None);yield return null;
            Verify("character HUD button actual click",Click(flow.detailButton));Verify("character window opened",flow.Window==GameplayWindow.Detail);yield return null;Capture("details");
            Verify("character detail displays actual health",flow.detail.transform.Find("Health/GameObject/Value").GetComponent<TMPro.TMP_Text>().text.Contains("220"));
            Verify("character detail has visible dimensions",flow.detail.transform.lossyScale.x>.1f && ((RectTransform)flow.detail.transform.Find("Health")).rect.width>200);
            Verify("detail close actual click",Click(flow.closeButton));yield return null;
            Verify("skills HUD button actual click",Click(flow.skillButton));Verify("skills view opened",flow.Window==GameplayWindow.Skills);Capture("skills");
            Verify("equipment view has six original skill slots",flow.progression.view.slots.Length==6 && flow.progression.view.slots.All(t=>!string.IsNullOrEmpty(t.text)));flow.Show(GameplayWindow.None);
            Verify("equipment and paged inventory controls bound",flow.progression.view.inventoryButtons.Length==8 && flow.progression.catalog.memories.All(m=>m.icon!=null && (m.kind==MemoryKind.Starfall || m.animation!=null || m.kind==MemoryKind.Hysteria && m.hysteria.animations.All(a=>a.entries.All(e=>e.clip!=null)))));
            if(Environment.GetCommandLineArgs().Contains("--mzx-menu-capture-test")){Finish();yield break;}
            run.round.player.GetComponent<CombatInput>().enabled=false;
            Verify("world rewards use original art and exact preparation timings",flow.worldRewards.catalog.memoryShrine!=null && flow.worldRewards.catalog.gemShrine!=null && Mathf.Abs(flow.worldRewards.catalog.memoryModel.prepareDuration-.9f)<.001f && Mathf.Abs(flow.worldRewards.catalog.gemModel.prepareDuration-1.2f)<.001f);
            if(flow.worldRewards.HasShrine)
            {
                run.round.player.Relocate(flow.worldRewards.ShrinePosition+Vector3.up*.08f,Quaternion.identity);
                Verify("uncleared shrine refuses use at close range",flow.worldRewards.Locked && !flow.worldRewards.UseShrine());
            }
            yield return ClearRoom(true);
            Verify("all combat sections cleared before room clear",run.Session.Cleared[destination] && run.encounter.RemainingAreas==0);
            Verify("encounter spawns actual multiwave enemies",run.encounter.Spawned>4 && run.encounter.TotalWaves>=2);
            Verify("clearing unlocks world rewards without pausing combat",flow.Window==GameplayWindow.None);Capture("reward");
            int gold=flow.Gold;Verify("defeated monsters grant currency",gold>0);
            Verify("original gold HUD displays current currency",flow.goldAmount!=null && flow.goldAmount.gameObject.activeInHierarchy && flow.goldAmount.Text==gold.ToString());
            yield return CollectWorldReward();
            Verify("reward cannot be claimed twice",!flow.ClaimReward(0));
            Verify("clearing enables return travel",run.CanTravel(0));int rewards=flow.RewardsClaimed;
            string room=run.CurrentRoomId;
            Verify("visited start return works",run.Travel(0));Verify("completed combat revisit works",run.Travel(destination));yield return null;
            Verify("revisit keeps enemies and rewards cleared",run.CurrentRoomId==room && run.encounter.RemainingAreas==0 && run.encounter.Spawned==0 && flow.RewardsClaimed==rewards && !flow.RewardPending);
            run.round.player.GetComponent<CombatInput>().enabled=false;
            yield return VerifyEnemyAttacks();
            yield return VerifyMemories();
            yield return VerifyElementals();yield return VerifyColdLight();yield return VerifyMemoryExpansion();yield return VerifyBuildcraft();
            yield return VerifyWorldRewards(destination);
            // Walk every graph node through legal adjacent travel. Each new combat is cleared through real spawn coroutines.
            foreach(int target in Enumerable.Range(0,run.Session.Layout.nodes.Length).OrderBy(i=>run.Session.Layout.nodes[i].type==WorldNodeType.ExitBoss?1:0).ToArray())
            {
                if(target==run.Session.CurrentNode)continue;
                var route=Route(run.Session.CurrentNode,target);
                foreach(int next in route)
                {
                    if(!run.Session.Cleared[run.Session.CurrentNode]){yield return ClearRoom(false);if(flow.RewardPending)yield return CollectWorldReward();}
                    if(flow.bossRewards.ExitLocked){yield return ResolveSoul();flow.Show(GameplayWindow.None);}
                    if(!run.Travel(next)){Verify("legal graph traversal to "+next,false);Finish();yield break;}
                    run.round.player.GetComponent<CombatInput>().enabled=false;run.round.player.invulnerableUntil=999999;
                    if(run.Session.Layout.nodes[next].type==WorldNodeType.Merchant)
                    {
                        Verify("merchant opens original shop "+next,flow.Window==GameplayWindow.Shop);yield return null;Capture("shop");
                        Verify("merchant has three memories and three gems "+next,flow.progression.Stock().Take(3).All(s=>!s.item.isGem) && flow.progression.Stock().Skip(3).All(s=>s.item.isGem));
                        Verify("shop labels and icons stay inside their merchandise cards "+next,flow.shopButtons.Select((b,i)=>new{b,i}).All(x=>Mathf.Abs(flow.shopNames[x.i].rectTransform.anchoredPosition.x)<10 && flow.shopIcons[x.i].rectTransform.anchoredPosition.y>=0));
                        Verify("shop refresh requires platinum rather than gold "+next,!flow.progression.RefreshShop());
                        if(flow.shopButtons[0].interactable)
                        {
                            int before=flow.Gold;int cost=flow.Price(0);int quantity=flow.progression.Stock()[0].count;int inventory=flow.progression.items.Count;
                            Verify("shop actual purchase click "+next,Click(flow.shopButtons[0]));Verify("shop charges displayed price "+next,flow.Gold==before-cost);
                            Verify("shop decrements stock and adds inventory "+next,flow.progression.Stock()[0].count==quantity-1 && flow.progression.items.Count==inventory+1);
                            Verify("shop updates gold HUD "+next,flow.goldAmount!=null && flow.goldAmount.Text==flow.Gold.ToString());
                            var purchase=flow.progression.items.Last();int sale=flow.progression.SellPrice(purchase);int balance=flow.Gold;
                            Verify("merchant inventory button actual click "+next,Click(flow.progression.view.openInventory));
                            flow.progression.Select(purchase.id);yield return null;
                            Verify("merchant sell button actual click "+next,Click(flow.progression.view.sell));
                            Verify("merchant sale removes item and pays capped original sale value "+next,flow.Gold==balance+sale && !flow.progression.items.Contains(purchase) && sale<=cost);
                        }
                        else Verify("shop revisit preserves unavailable purchase "+next,!flow.Buy(0));
                        flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;
                    }
                    if(!run.Session.Cleared[next]){yield return ClearRoom(false);if(flow.RewardPending)yield return CollectWorldReward();if(flow.bossRewards.ExitLocked)yield return ResolveSoul();flow.Show(GameplayWindow.None);}
                }
            }
            if(flow.bossRewards.ExitLocked)yield return ResolveSoul();
            Verify("all graph nodes reachable through gameplay",run.Session.Cleared.All(c=>c));
            Verify("forest boss completion recorded",flow.RunCompleted);
            Verify("original reward flow advances for every combat and boss",flow.progression.RewardRooms==run.Session.Layout.nodes.Count(n=>n.type==WorldNodeType.Combat || n.type==WorldNodeType.ExitBoss));
            run.ShowMap(true);run.RestartRun();yield return null;
            Verify("restart clears map and run state",run.Session.CurrentNode==0 && !run.MapVisible && flow.Gold==0 && flow.RewardsClaimed==0 && !flow.RunCompleted);
            Verify("restart restores player and skill levels",run.round.player.Health==220 && flow.ranks.All(r=>r==1) && run.round.player.GetComponent<LacertaCombat>().cannonLevel==1);
            Verify("restart clears inventory, equipment and original reward queue",flow.progression.items.Count==0 && flow.progression.Pending==null && flow.progression.RewardRooms==0);
            Verify("restart clears persisted world rewards",flow.worldRewards.SavedRooms==1 && !flow.worldRewards.HasShrine && !flow.worldRewards.Drops.Any());
            Finish();
        }
        private bool testedWorldPersistence;
        private IEnumerator CollectWorldReward()
        {
            var flow=run.flow;var rewards=flow.worldRewards;
            if(!rewards.HasShrine || rewards.Spent)yield break;
            flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;
            Vector3 point=rewards.ShrinePosition;run.round.player.Relocate(point+Vector3.right*8,Quaternion.identity);
            Verify("world shrine cannot be used remotely "+run.Session.CurrentNode,!rewards.UseShrine());
            Verify("reward UI cannot claim a world item remotely "+run.Session.CurrentNode,!flow.ClaimReward(0) && !flow.progression.Claim(0));
            run.round.player.Relocate(point+Vector3.up*.08f,Quaternion.identity);
            flow.Show(GameplayWindow.Pause);Verify("paused shrine refuses use "+run.Session.CurrentNode,!rewards.UseShrine());flow.Show(GameplayWindow.None);
            run.round.player.GetComponent<CombatInput>().enabled=false;
            Verify("cleared shrine creates one timed drop "+run.Session.CurrentNode,rewards.UseShrine() && rewards.Drops.Count()==1);
            var drop=rewards.Drops.Single();int node=run.Session.CurrentNode;
            Verify("shrine single use survives repeated input "+node,!rewards.UseShrine());
            Verify("drop cannot be picked during original preparation animation "+node,!rewards.Pickup(drop) && drop.readyAt-Time.time>=1.3f);
            if(!testedWorldPersistence)
            {
                testedWorldPersistence=true;
                int previous=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(node,i) && run.Session.Cleared[i]);
                Verify("unclaimed reward permits leaving the room",flow.RewardPending && run.CanTravel(previous) && run.Travel(previous));
                Verify("unclaimed reward room can be revisited",run.Travel(node));yield return null;
                flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;
                Verify("revisit restores spent shrine and exact uncollected item",rewards.Spent && rewards.Drops.Single()==drop && flow.progression.Pending==null);
                Verify("revisit cannot spawn a second reward",!rewards.UseShrine());
            }
            while(Time.time<drop.readyAt)yield return null;
            run.round.player.Relocate(drop.position+Vector3.right*8,Quaternion.identity);
            Verify("drop pickup is restricted to original focus distance "+node,!rewards.Pickup(drop));
            run.round.player.Relocate(drop.position+Vector3.up*.08f,Quaternion.identity);yield return null;Capture("world-loot");
            int claimed=flow.RewardsClaimed;int oldCount=flow.progression.items.Count;
            bool merge=drop.item.isGem && flow.progression.items.Any(i=>i.isGem&&i.slot>=0&&i.definition==drop.item.definition);
            Verify("world item pickup succeeds after preparation "+node,rewards.Interact());
            Verify("world pickup records reward exactly once "+node,flow.RewardsClaimed==claimed+1 && flow.progression.items.Count==oldCount+(merge?0:1) && !flow.RewardPending);
            Verify("collected drop cannot be picked twice "+node,!rewards.Pickup(drop) && !rewards.Drops.Any());
        }
        private IEnumerator VerifyWorldRewards(int node)
        {
            var flow=run.flow;var p=flow.progression;var rewards=flow.worldRewards;
            flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;
            var originals=p.items.ToArray();var slots=originals.Select(i=>i.slot).ToArray();foreach(var i in originals)i.slot=-1;
            var installed=p.Roll(true,new DewRandom(77));installed.definition=0;installed.quality=50;p.items.Add(installed);p.Equip(installed.id,0);
            var incoming=p.Roll(true,new DewRandom(78));incoming.definition=0;incoming.quality=30;p.items.Add(incoming);
            Verify("equipped item cannot be dropped",!rewards.DropInventory(installed.id));
            flow.Show(GameplayWindow.Skills);p.Select(incoming.id);yield return null;Capture("ground-inventory");
            Verify("inventory drop button receives actual click and places item on room floor",Click(p.view.drop) && !p.items.Contains(incoming));
            flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;
            var drop=rewards.Drops.Single(d=>d.item==incoming);
            run.round.player.Relocate(drop.position+Vector3.up*.08f,Quaternion.identity);
            flow.Show(GameplayWindow.Pause);Verify("paused world pickup refuses interaction",!rewards.Pickup(drop));flow.Show(GameplayWindow.None);
            run.round.player.GetComponent<CombatInput>().enabled=false;
            var attackerObject=new GameObject("LootDeathTestSource");var attacker=attackerObject.AddComponent<CombatEntity>();attacker.faction=1;
            run.round.player.invulnerableUntil=0;run.round.player.Damage(1000000,attacker);attackerObject.SetActive(false);Destroy(attackerObject);
            Verify("dead player cannot pick up or drop items",!run.round.player.IsAlive && !rewards.Pickup(drop) && !rewards.DropInventory(installed.id));
            run.round.player.ResetEntity();run.round.player.invulnerableUntil=999999;
            run.round.player.Relocate(drop.position+Vector3.up*.08f,Quaternion.identity);
            Verify("ground gem merges into equipped gem using original additive quality",rewards.Pickup(drop) && installed.quality==80 && installed.slot==0 && !p.items.Contains(incoming));
            Verify("merged gem cannot be consumed twice",!rewards.Pickup(drop) && installed.quality==80);
            p.Unequip(installed.id);p.items.Remove(installed);
            var memory=p.Roll(false,new DewRandom(79));p.items.Add(memory);rewards.DropInventory(memory.id);
            drop=rewards.Drops.Single(d=>d.item==memory);run.round.player.Relocate(drop.position+Vector3.up*.08f,Quaternion.identity);
            Verify("world memory pickup automatically equips empty W slot",rewards.Pickup(drop) && memory.slot==1);
            p.Unequip(memory.id);p.items.Remove(memory);
            for(int i=0;i<originals.Length;i++)originals[i].slot=slots[i];p.Refresh();yield return null;
        }

        private IEnumerator ClearRoom(bool first)
        {
            var encounter=run.encounter;string room=run.CurrentRoomId;
            foreach(var area in encounter.Room.areas.Where(a=>a.selected&&!a.cleared))
            {
                Vector3 entry;
                bool entryValid=SectionSpawnPlacement.TryChoose(encounter.Room,area,run.round.player.transform.position,new DewRandom(927),0,9999,.4f,Array.Empty<Vector3>(),false,out entry,out var entryRotation);
                Verify(room+" section entry is reachable ground "+area.sourcePath,entryValid);if(!entryValid)yield break;
                Verify(room+" section entry is inside original polygon "+area.sourcePath,area.Contains(entry));
                run.round.player.GetComponent<LacertaCombat>().CancelActions();run.round.player.Relocate(entry,Quaternion.identity);run.round.player.invulnerableUntil=999999;
                Time.timeScale=4;float timeout=Time.realtimeSinceStartup+35;int initial=encounter.Spawned;
                while(!area.activated && Time.realtimeSinceStartup<timeout)yield return null;
                Verify(room+" area polygon activates "+area.sourcePath,area.activated);
                while(encounter.Spawned==initial && Time.realtimeSinceStartup<timeout)yield return null;
                Verify(room+" area spawns enemies "+area.sourcePath,encounter.Spawned>initial);
                if(first){Time.timeScale=1;yield return new WaitForSeconds(.2f);Capture("combat");first=false;Time.timeScale=4;}
                while(!area.cleared && Time.realtimeSinceStartup<timeout)
                {
                    foreach(var enemy in encounter.monsters.ToArray())if(enemy!=null && enemy.GetComponent<CombatEntity>().IsAlive)enemy.GetComponent<CombatEntity>().Damage(100000,run.round.player);
                    yield return null;
                }
                Verify(room+" area waits for waves then clears "+area.sourcePath,area.cleared);
                if(!area.cleared)yield break;
            }
            yield return null;yield return null;
            Verify(room+" room clears after all sections",run.Session.Cleared[run.Session.CurrentNode]);
            Verify(room+" barrier opens after completion",encounter.Room.barriers.All(b=>b.closedEffect==null || !b.closedEffect.activeSelf));Time.timeScale=run.flow.BlocksInput?0:1;
        }
        private IEnumerator VerifyEnemyAttacks()
        {
            run.flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;run.round.player.invulnerableUntil=0;
            float originalMax=run.round.player.maxHealth;run.round.player.maxHealth=100000;run.round.player.Heal(100000);
            var area=run.encounter.Room.areas[0];Vector3 center=area.nodes[0];
            foreach(var monster in run.encounter.catalog.monsters)
            {
                run.round.player.Relocate(center,Quaternion.identity);float before=run.round.player.Health;
                var go=Instantiate(monster.prefab);go.SetActive(false);var entity=go.GetComponent<CombatEntity>();entity.ResetEntity();entity.Relocate(center+Vector3.forward*(monster.kind==ForestMonsterKind.SpiderSpitter?6:.8f),Quaternion.LookRotation(Vector3.back));
                var enemy=go.GetComponent<ForestEnemy>();enemy.definition=monster;enemy.target=run.round.player;enemy.area=area;
                Physics.IgnoreCollision(entity.GetComponent<CharacterController>(),run.round.player.GetComponent<CharacterController>());go.SetActive(true);
                float stop=Time.realtimeSinceStartup+5;
                while(run.round.player.Health>=before && Time.realtimeSinceStartup<stop)yield return null;
                Verify(monster.id+" actual attack damages player",run.round.player.Health<before,"attacks="+enemy.AttacksMade+", projectiles="+enemy.ProjectilesFired);
                if(monster.kind==ForestMonsterKind.SpiderSpitter)Verify("spitter uses original projectile",enemy.ProjectilesFired>0);
                go.SetActive(false);Destroy(go);foreach(var projectile in FindObjectsOfType<CombatProjectile>())Destroy(projectile.gameObject);yield return null;
            }
            run.round.player.maxHealth=originalMax;run.round.player.Heal(1);run.round.player.invulnerableUntil=999999;
        }
        private IEnumerator VerifyMemories()
        {
            var flow=run.flow;var p=flow.progression;var combat=p.Combat;
            var original=p.items.ToArray();var oldSlots=original.Select(x=>x.slot).ToArray();foreach(var item in original)item.slot=-1;
            var rng=new DewRandom(9751);
            var bolt=p.Roll(false,rng);bolt.definition=0;var sword=p.Roll(false,rng);sword.definition=1;
            var efficiency=p.Roll(true,rng);efficiency.definition=0;efficiency.quality=30;
            var confidence=p.Roll(true,rng);confidence.definition=1;confidence.quality=30;
            var lethality=p.Roll(true,rng);lethality.definition=2;lethality.quality=30;
            var duplicate=p.Roll(true,rng);duplicate.definition=0;
            var temporary=new[]{bolt,sword,efficiency,confidence,lethality,duplicate,p.Roll(false,rng),p.Roll(false,rng),p.Roll(true,rng)};p.items.AddRange(temporary);
            flow.Show(GameplayWindow.Skills);p.Select(bolt.id);yield return null;
            Verify("original equipment W button receives actual click",Click(p.view.slotButtons[1]));
            Verify("memory equipped into W and selected identity preserved",p.Equipped(1)==bolt && !p.CanEquip(bolt,4));
            p.Select(sword.id);Verify("original equipment E button receives actual click",Click(p.view.slotButtons[2]));
            Verify("normal memory cannot replace identity or ultimate",!p.Equip(sword.id,4) && !p.Equip(sword.id,3));
            p.Select(efficiency.id);Verify("actual gem socket button click",Click(p.view.slotButtons[1]));
            float expected=p.catalog.memories[0].cooldown/(1+18*1.3f*.01f);
            Verify("gem quality applies recovered efficiency formula",Mathf.Abs(p.Duration(1)-expected)<.001f);
            Verify("same gem type cannot be equipped twice globally",!p.Equip(duplicate.id,2));
            p.Unequip(sword.id);Verify("moving a memory returns gems from its vacated socket to inventory",p.Equip(bolt.id,2) && efficiency.slot==-1 && p.Equipped(1)==null);p.Equip(bolt.id,1);p.Equip(sword.id,2);p.Equip(efficiency.id,1);
            Verify("equipping memory updates original HUD icon immediately",flow.hud.GetComponentsInChildren<MZXFake.UI.OriginalSkillHud>(true).Where(s=>s.skillType==1 || s.skillType==2).All(s=>s.icon.enabled && s.icon.sprite==p.Icon(p.Equipped(s.skillType))));
            Capture("equipment");
            Verify("inventory next page actual click",Click(p.view.next));Verify("inventory shows second page",p.view.pageLabel.text.Contains("2 /"));Verify("inventory previous page actual click",Click(p.view.previous));
            p.Unequip(efficiency.id);Verify("unequipping efficiency restores cooldown",Mathf.Abs(p.Duration(1)-4.5f)<.001f);
            var definition=run.encounter.catalog.monsters.First(x=>x.kind==ForestMonsterKind.Hound);
            Vector3 ground=run.encounter.Room.areas[0].nodes[0];if(NavMesh.SamplePosition(ground,out var floor,20,NavMesh.AllAreas))ground=floor.position+Vector3.up*.08f;
            combat.CancelActions();run.round.player.Relocate(ground,Quaternion.identity);run.round.player.invulnerableUntil=999999;
            var go=Instantiate(definition.prefab);go.SetActive(false);go.GetComponent<ForestEnemy>().enabled=false;
            var victim=go.GetComponent<CombatEntity>();victim.maxHealth=10000;victim.ResetEntity();victim.Relocate(ground+Vector3.forward*3,Quaternion.identity);go.SetActive(true);
            Physics.IgnoreCollision(victim.GetComponent<CharacterController>(),run.round.player.GetComponent<CharacterController>());
            flow.Show(GameplayWindow.None);run.round.player.GetComponent<CombatInput>().enabled=false;yield return null;
            float before=victim.Health;
            Verify("equipped W memory can be cast",p.TryCast(1,Vector3.forward));
            Verify("memory cooldown prevents immediate repeat",!p.TryCast(1,Vector3.forward));
            yield return new WaitForSeconds(.35f);
            Verify("Dark Bolt original projectile deals recovered damage",Mathf.Abs(before-victim.Health-2.45f*combat.attackDamage)<.1f,"damage="+(before-victim.Health));
            var display=flow.hud.GetComponentsInChildren<MZXFake.UI.OriginalSkillHud>(true).First(s=>s.skillType==1);display.RefreshNow();
            Verify("W original HUD icon and cooldown reflect equipped memory",display.icon.sprite==p.Icon(bolt) && display.cooldownText.Text!="");
            Verify("memory HUD uses original circular stencil mask",display.icon.transform.parent.GetComponent<Mask>()!=null && !display.icon.transform.parent.GetComponent<Mask>().showMaskGraphic);
            victim.Relocate(ground+Vector3.forward*2,Quaternion.identity);before=victim.Health;
            Verify("equipped E memory can be cast",p.TryCast(2,Vector3.forward));yield return new WaitForSeconds(.25f);
            Verify("Magic Sword original cone deals max AD AP damage",Mathf.Abs(before-victim.Health-2*Mathf.Max(combat.attackDamage,combat.abilityPower))<.1f,"damage="+(before-victim.Health));
            Verify("Magic Sword performs original dash",Vector3.Distance(run.round.player.transform.position,ground)>1.5f);
            combat.CancelActions();run.round.player.Relocate(ground,Quaternion.identity);victim.Relocate(ground+Vector3.forward*2,Quaternion.identity);
            p.Equip(confidence.id,1);Verify("confidence amplifies nearby target by quality",Mathf.Abs(p.Damage(1,100,victim)-126f)<.01f);
            victim.Relocate(ground+Vector3.forward*7,Quaternion.identity);Verify("confidence leaves distant damage unchanged",Mathf.Abs(p.Damage(1,100,victim)-100)<.01f);p.Unequip(confidence.id);
            p.Equip(lethality.id,1);Verify("lethality amplifies high health target",Mathf.Abs(p.Damage(1,100,victim)-139f)<.01f);
            victim.Damage(6000,run.round.player);Verify("lethality does not amplify below threshold",Mathf.Abs(p.Damage(1,100,victim)-100)<.01f);p.Unequip(lethality.id);
            victim.maxHealth=10000;victim.ResetEntity();victim.Relocate(ground+Vector3.forward*3,Quaternion.identity);
            int procs=combat.IdentityProcs;int targetCount=combat.BasicAttackCount+4;
            float stop=Time.realtimeSinceStartup+5;
            while(combat.BasicAttackCount<targetCount && Time.realtimeSinceStartup<stop)
            {combat.Submit(new CombatCommand{attack=true,aimPoint=victim.transform.position});yield return null;}
            combat.Submit(default);yield return new WaitForSeconds(.7f);
            Verify("D trait increases attack speed by original 15 percent at level one",Mathf.Abs(combat.EffectiveAttackInterval-combat.attackInterval/1.15f)<.0001f);
            Verify("D trait fourth basic attack launches original explosion",combat.IdentityProcs>procs);
            victim.maxHealth=10000;victim.ResetEntity();victim.Relocate(ground+Vector3.forward*3,Quaternion.identity);combat.criticalChance=1;before=victim.Health;
            while(p.Remaining(1)>0)yield return null;
            Verify("critical chance enables empowered Dark Bolt",p.TryCast(1,Vector3.forward));yield return new WaitForSeconds(.35f);
            Verify("empowered Dark Bolt amplifies damage and refunds half cooldown",Mathf.Abs(before-victim.Health-2.45f*combat.attackDamage*1.8f)<.1f && p.Remaining(1)<2.25f);combat.criticalChance=0;
            foreach(var projectile in FindObjectsOfType<CombatProjectile>())Destroy(projectile.gameObject);foreach(var projectile in FindObjectsOfType<IdentityProjectile>())Destroy(projectile.gameObject);
            go.SetActive(false);Destroy(go);combat.CancelActions();
            foreach(var item in temporary){p.Unequip(item.id);p.items.Remove(item);}
            for(int i=0;i<original.Length;i++)original[i].slot=oldSlots[i];
            if(original.Length>0)p.Select(original[0].id);p.Refresh();yield return null;
        }
        private IEnumerator VerifyElementals()
        {
            var flow=run.flow;var player=run.round.player;var combat=player.GetComponent<LacertaCombat>();var p=flow.progression;var catalog=player.elementalCatalog;
            flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;combat.CancelActions();
            Verify("original Fire/Dark prefab parameters and assets recovered",catalog!=null && catalog.fire.icon!=null && catalog.dark.effect!=null && catalog.fire.maxStacks==1000 && catalog.dark.maxStacks==5 && catalog.fire.duration==5 && catalog.dark.duration==10 && catalog.identityProcCoefficient==1);
            var definition=run.encounter.catalog.monsters.First(d=>d.kind==ForestMonsterKind.Hound);
            var ground=run.encounter.Room.areas[0].nodes[0];if(NavMesh.SamplePosition(ground,out var floor,20,NavMesh.AllAreas))ground=floor.position+Vector3.up*.08f;
            var go=Instantiate(definition.prefab);go.SetActive(false);go.GetComponent<ForestEnemy>().enabled=false;
            var victim=go.GetComponent<CombatEntity>();victim.maxHealth=100000;victim.ResetEntity();victim.Relocate(ground+Vector3.forward*2,Quaternion.identity);go.SetActive(true);
            Physics.IgnoreCollision(victim.GetComponent<CharacterController>(),player.GetComponent<CharacterController>());
            float before=victim.Health;victim.Damage(100,player);
            Verify("non-elemental damage does not attach elemental status",Mathf.Abs(before-victim.Health-100)<.01f && (victim.Elements?.FireStacks??0)==0);
            before=victim.Health;victim.Damage(100,player,CombatElement.Fire);
            var state=victim.Elements;
            Verify("fire hit applies one stack after direct damage without a positive immediate tick",state.FireStacks==1 && Mathf.Abs(before-victim.Health-100)<.01f);
            before=victim.Health;state.Advance(Time.time+.25f);
            Verify("fire ticks at original quarter-second interval for 3.5 damage",Mathf.Abs(before-victim.Health-3.5f)<.02f && state.FireTicks==1);
            victim.Damage(1,player,CombatElement.Fire);state.Advance(Time.time+.5f);
            Verify("additional fire stack uses original linear 30 percent tick increase",state.FireStacks==2 && Mathf.Abs(state.LastFireDamage-4.55f)<.001f);
            player.fireEffectAmp=.5f;victim.Damage(1,player,CombatElement.Fire);state.Advance(Time.time+.75f);player.fireEffectAmp=0;
            Verify("fire status retains strongest applying caster amplification",Mathf.Abs(state.LastFireDamage-8.4f)<.001f);
            float expires=state.ExpiresAt(CombatElement.Fire);yield return new WaitForSeconds(.1f);victim.Damage(1,player,CombatElement.Fire,0);
            Verify("zero-proc fire refreshes active duration without adding a stack",state.FireStacks==3 && state.ExpiresAt(CombatElement.Fire)>expires);
            state.Clear();
            victim.Damage(1,player,CombatElement.Fire,0);Verify("first fire hit ignites even with zero proc coefficient",state.FireStacks==1);state.Clear();
            for(int i=1;i<=6;i++)
            {
                before=victim.Health;victim.Damage(100,player,CombatElement.Dark);
                Verify("dark hit uses existing stacks before applying next stack "+i,Mathf.Abs(before-victim.Health-100*(1+Mathf.Min(i-1,5)*.05f))<.02f && state.DarkStacks==Mathf.Min(i,5));
            }
            Verify("three existing dark stacks mark subsequent dark hits critical",victim.LastDamageCritical);
            before=victim.Health;victim.Damage(100,player);
            Verify("dark stacks do not amplify unrelated non-elemental damage",Mathf.Abs(before-victim.Health-100)<.02f && !victim.LastDamageCritical);
            player.darkEffectAmp=.02f;before=victim.Health;victim.Damage(100,player,CombatElement.Dark);player.darkEffectAmp=0;
            Verify("dark damage uses current attacking caster element amplification",Mathf.Abs(before-victim.Health-135)<.02f);
            before=victim.Health;victim.Damage(100,player,CombatElement.Fire);
            Verify("fire and dark statuses coexist without amplifying fire direct damage",state.FireStacks==1 && state.DarkStacks==5 && Mathf.Abs(before-victim.Health-100)<.02f);
            state.Advance(Time.time+10.01f);Verify("original elemental durations expire all stacks",state.FireStacks==0 && state.DarkStacks==0);
            for(int i=0;i<1002;i++)victim.Damage(.01f,player,CombatElement.Fire);
            Verify("fire stacks stop at original prefab cap",state.FireStacks==1000);state.Clear();
            victim.elementalKind=ElementalVictimKind.Hero;victim.Damage(1,player,CombatElement.Fire);state.Advance(Time.time+.25f);
            Verify("hero fire tick and shortened duration use original multipliers",Mathf.Abs(state.LastFireDamage-.875f)<.001f && Mathf.Abs(state.ExpiresAt(CombatElement.Fire)-Time.time-3.5f)<.01f);state.Clear();
            victim.elementalKind=ElementalVictimKind.Boss;victim.Damage(1,player,CombatElement.Fire);state.Advance(Time.time+.25f);
            Verify("boss fire tick uses original 0.2 multiplier",Mathf.Abs(state.LastFireDamage-.7f)<.001f);state.Clear();victim.elementalKind=ElementalVictimKind.Regular;
            victim.invulnerableUntil=Time.time+1;before=victim.Health;victim.Damage(100,player,CombatElement.Dark);
            Verify("immune hit cannot damage or add element stacks",victim.Health==before && state.DarkStacks==0);victim.invulnerableUntil=0;
            victim.Damage(1,victim,CombatElement.Fire);Verify("friendly fire cannot add elemental status",state.FireStacks==0);
            victim.Damage(1,player,CombatElement.Fire);flow.Show(GameplayWindow.Pause);int ticks=state.FireTicks;
            yield return new WaitForSecondsRealtime(.3f);Verify("pause stops real fire tick progression",state.FireTicks==ticks);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            yield return new WaitForSeconds(.3f);Verify("resume restarts fire damage",state.FireTicks>ticks);
            victim.Damage(1000000,player);Verify("death clears elemental stacks",!victim.IsAlive && state.FireStacks==0 && state.DarkStacks==0);
            victim.ResetEntity();Verify("reset removes stale elemental status",state.FireStacks==0 && state.DarkStacks==0);
            victim.Relocate(ground+Vector3.forward*2,Quaternion.identity);combat.ResetCombat();player.Relocate(ground,Quaternion.identity);
            combat.Submit(new CombatCommand{handCannon=true,aimPoint=victim.transform.position});yield return new WaitForSeconds(.15f);combat.Submit(default);
            Verify("actual hand cannon hit applies fire and close-hit critical marker",state.FireStacks==1 && victim.LastElementalDamageElement==CombatElement.Fire && victim.LastElementalDamageCritical);
            combat.CancelActions();victim.ResetEntity();victim.Relocate(ground+Vector3.forward*3,Quaternion.identity);player.Relocate(ground,Quaternion.identity);
            var original=p.items.ToArray();var slots=original.Select(i=>i.slot).ToArray();foreach(var item in original)item.slot=-1;
            var bolt=p.Roll(false,new DewRandom(880));bolt.definition=0;p.items.Add(bolt);p.Equip(bolt.id,1);p.ReduceCooldownRatio(1,1);combat.criticalChance=0;
            Verify("actual equipped Dark Bolt cast starts",p.TryCast(1,Vector3.forward));yield return new WaitForSeconds(.35f);
            Verify("actual Dark Bolt projectile applies one dark stack",state.DarkStacks==1 && victim.LastElementalDamageElement==CombatElement.Dark);
            victim.Damage(1,player,CombatElement.Fire);flow.AttachHealthBar(victim,ForestMonsterKind.Hound);yield return null;
            var bar=flow.healthBarParent.GetComponentsInChildren<MZXFake.UI.OriginalWorldHealthBar>().First(b=>b.target==victim);var hud=bar.GetComponent<MZXFake.UI.OriginalElementHud>();hud.RefreshNow();
            Verify("original healthbar displays both element icons and counts",hud.fireIcon.gameObject.activeSelf && hud.darkIcon.gameObject.activeSelf && hud.fireText.text=="1" && hud.darkText.text=="1" && hud.fireIcon.sprite==catalog.fire.icon);
            yield return new WaitForSeconds(3.2f);
            Capture("elements");
            state.Clear();victim.Damage(1,player,CombatElement.Fire);combat.ResetCombat();player.Relocate(ground,Quaternion.identity);victim.Relocate(ground+Vector3.forward*3,Quaternion.identity);
            float timeout=Time.realtimeSinceStartup+5;
            while(combat.BasicAttackCount<4 && Time.realtimeSinceStartup<timeout){combat.Submit(new CombatCommand{attack=true,aimPoint=victim.transform.position});yield return null;}
            combat.Submit(default);yield return new WaitForSeconds(.8f);
            Verify("actual fourth-attack powder ignites and doubles damage on burning victim",combat.IdentityProcs>0 && state.FireStacks>=2 && victim.LastElementalDamageElement==CombatElement.Fire && victim.LastElementalDamageCritical && Mathf.Abs(victim.LastElementalDamageAmount-2*1.45f*combat.abilityPower)<.02f);
            state.Clear();victim.ResetEntity();victim.Relocate(ground+Vector3.forward*3,Quaternion.identity);
            var projectile=Instantiate(p.catalog.identityFlight,ground+Vector3.up*.8f,Quaternion.identity).AddComponent<IdentityProjectile>();projectile.Initialize(player,victim,10,p.catalog.identityImpact);yield return new WaitForSeconds(.8f);
            Verify("powder hits non-burning victim without bonus and then ignites",state.FireStacks==1 && Mathf.Abs(victim.LastElementalDamageAmount-10)<.01f && !victim.LastElementalDamageCritical);
            foreach(var shot in FindObjectsOfType<CombatProjectile>())Destroy(shot.gameObject);foreach(var shot in FindObjectsOfType<IdentityProjectile>())Destroy(shot.gameObject);
            p.Unequip(bolt.id);p.items.Remove(bolt);for(int i=0;i<original.Length;i++)original[i].slot=slots[i];p.Refresh();combat.CancelActions();
            go.SetActive(false);Destroy(go);bar.gameObject.SetActive(false);Destroy(bar.gameObject);player.Elements?.Clear();yield return null;
        }

                private IEnumerator VerifyColdLight()
        {
            var flow=run.flow;var player=run.round.player;var combat=player.GetComponent<LacertaCombat>();var p=flow.progression;var catalog=player.elementalCatalog;
            flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;combat.CancelActions();
            Verify("Cold and Light original icons, effects, stack caps and durations",catalog.cold.icon!=null && catalog.cold.effect!=null && catalog.light.icon!=null && catalog.light.effect!=null && catalog.cold.maxStacks==1 && catalog.cold.duration==5 && catalog.light.maxStacks==5 && catalog.light.duration==10);
            var ice=p.catalog.memories.First(m=>m.kind==MemoryKind.IceBlock);var star=p.catalog.memories.First(m=>m.kind==MemoryKind.Starfall);
            Verify("original IceBlock shield, heal, range, timing and icon recovered",ice.icon!=null && ice.animation!=null && ice.startEffect!=null && ice.endEffect!=null && ice.impact!=null && ice.duration==3 && ice.cooldown==6 && ice.range==3.5f && ice.shieldFactor==1.3f && ice.apFactor==1.6f && ice.healFactor==.6f && ice.shieldScaling==.75f);
            Verify("original Starfall target range, weighted count, damage and projectile recovered",star.icon!=null && star.flight!=null && star.impact!=null && star.castEffect!=null && star.cooldown==8 && star.castRange==8 && star.range==9.5f && star.StarCount(1)==4 && star.StarCount(5)==5 && star.apFactor==.7f && star.damageScaling==.45f && star.interval==.075f && star.startHeight==20 && star.speed==30 && star.procCoefficient==.7f);
            Verify("new memories use original level scaling coefficients",Mathf.Abs(star.DamageMultiplier(5)-1.45f)<.001f && Mathf.Abs(ice.DamageMultiplier(5)-2)<.001f);
            var definition=run.encounter.catalog.monsters.First(d=>d.kind==ForestMonsterKind.SpiderSpitter);var ground=run.encounter.Room.areas[0].nodes[0];
            if(NavMesh.SamplePosition(ground,out var floor,20,NavMesh.AllAreas))ground=floor.position+Vector3.up*.08f;
            var go=Instantiate(definition.prefab);go.SetActive(false);var enemy=go.GetComponent<ForestEnemy>();enemy.definition=definition;enemy.enabled=false;
            var victim=go.GetComponent<CombatEntity>();victim.maxHealth=100000;victim.ResetEntity();victim.Relocate(ground+Vector3.forward*2,Quaternion.identity);go.SetActive(true);
            Physics.IgnoreCollision(victim.GetComponent<CharacterController>(),player.GetComponent<CharacterController>());
            victim.Damage(100,player,CombatElement.Cold,0);var state=victim.Elements;
            Verify("cold applies despite zero proc and uses original 35 percent slow and 25 percent cripple",state.ColdStacks==1 && Mathf.Abs(victim.MovementMultiplier-.65f)<.001f && Mathf.Abs(victim.AttackMultiplier-.75f)<.001f);
            Verify("cold changes enemy actual movement speed",Mathf.Abs(enemy.EffectiveMovementSpeed-definition.speed*.65f)<.001f);
            float expires=state.ExpiresAt(CombatElement.Cold);yield return new WaitForSeconds(.05f);victim.Damage(1,player,CombatElement.Cold);
            Verify("cold remains one stack and refreshes five second duration",state.ColdStacks==1 && state.ExpiresAt(CombatElement.Cold)>expires && Mathf.Abs(state.ExpiresAt(CombatElement.Cold)-Time.time-5)<.01f);
            victim.tenacity=50;Verify("original tenacity scales cold strength",Mathf.Abs(victim.MovementMultiplier-.825f)<.001f && Mathf.Abs(victim.AttackMultiplier-.875f)<.001f);victim.tenacity=0;
            victim.crowdControlImmune=true;Verify("crowd control immunity suppresses cold speed changes while retaining elemental status",state.ColdStacks==1 && victim.MovementMultiplier==1 && victim.AttackMultiplier==1);victim.crowdControlImmune=false;
            state.Clear();victim.elementalKind=ElementalVictimKind.Hero;victim.Damage(1,player,CombatElement.Cold);
            Verify("unamplified hero cold uses original 0.6 CC multiplier",Mathf.Abs(victim.MovementMultiplier-.79f)<.001f && Mathf.Abs(victim.AttackMultiplier-.85f)<.001f);
            state.Clear();victim.elementalKind=ElementalVictimKind.Boss;victim.Damage(1,player,CombatElement.Cold);
            Verify("unamplified boss cold uses original 0.35 CC multiplier",Mathf.Abs(victim.MovementMultiplier-.8775f)<.001f && Mathf.Abs(victim.AttackMultiplier-.9125f)<.001f);
            player.coldEffectAmp=.5f;victim.Damage(1,player,CombatElement.Cold);player.coldEffectAmp=0;
            Verify("cold amp update follows original UpdateEffectStrength without victim multiplier",Mathf.Abs(victim.MovementMultiplier-.475f)<.001f && Mathf.Abs(victim.AttackMultiplier-.625f)<.001f);
            state.Clear();victim.elementalKind=ElementalVictimKind.Regular;
            for(int i=1;i<=6;i++)
            {
                float before=victim.Health;victim.Damage(100,player,CombatElement.Light,0);
                Verify("light damage uses prior stack count then adds next stack "+i,Mathf.Abs(before-victim.Health-100*(1+Mathf.Min(i-1,5)*.05f))<.03f && state.LightStacks==Mathf.Min(i,5) && victim.LastDamageCritical==(i>=4));
            }
            player.lightEffectAmp=.02f;float health=victim.Health;victim.Damage(100,player,CombatElement.Light);player.lightEffectAmp=0;
            Verify("light amplification uses current attacker amp per existing stack",Mathf.Abs(health-victim.Health-135)<.03f);
            health=victim.Health;victim.Damage(100,player,CombatElement.Dark);Verify("light stacks do not amplify dark damage",Mathf.Abs(health-victim.Health-100)<.03f && state.DarkStacks==1);
            victim.Damage(1,player,CombatElement.Cold);victim.Damage(1,player,CombatElement.Fire);Verify("all four elemental states coexist",state.FireStacks==1 && state.ColdStacks==1 && state.LightStacks==5 && state.DarkStacks==1);
            state.Advance(Time.time+10.1f);Verify("four elemental states expire and speed recovers",state.FireStacks==0 && state.ColdStacks==0 && state.LightStacks==0 && state.DarkStacks==0 && victim.MovementMultiplier==1 && victim.AttackMultiplier==1);
            victim.invulnerableUntil=Time.time+1;victim.Damage(1,player,CombatElement.Cold);victim.Damage(1,player,CombatElement.Light);
            Verify("invulnerability rejects Cold and Light",state.ColdStacks==0 && state.LightStacks==0);victim.invulnerableUntil=0;
            victim.Damage(1,player,CombatElement.Cold);victim.Damage(1,player,CombatElement.Light);go.SetActive(false);
            Verify("disable clears Cold and Light",state.ColdStacks==0 && state.LightStacks==0);go.SetActive(true);
            victim.ResetEntity();victim.Relocate(ground+Vector3.forward*2,Quaternion.identity);player.Relocate(ground,Quaternion.identity);
            var oldItems=p.items.ToArray();var oldSlots=oldItems.Select(i=>i.slot).ToArray();foreach(var item in oldItems)item.slot=-1;
            var iceItem=p.Roll(false,new DewRandom(903));iceItem.definition=System.Array.FindIndex(p.catalog.memories,m=>m.kind==MemoryKind.IceBlock);p.items.Add(iceItem);p.Equip(iceItem.id,1);p.ReduceCooldownRatio(1,1);
            var starItem=p.Roll(false,new DewRandom(904));starItem.definition=System.Array.FindIndex(p.catalog.memories,m=>m.kind==MemoryKind.Starfall);p.items.Add(starItem);p.Equip(starItem.id,2);p.ReduceCooldownRatio(2,1);
            go.SetActive(false);Verify("Starfall cannot cast without an enemy and does not consume cooldown",!p.TryCast(2,Vector3.forward) && p.Remaining(2)==0);go.SetActive(true);
            player.invulnerableUntil=0;player.ResetEntity();player.Relocate(ground,Quaternion.identity);player.Damage(100,victim);float startHealth=player.Health;
            Verify("equipped original IceBlock starts",p.TryCast(1,Vector3.forward));var shield=player.GetComponent<OriginalIceShield>();
            Verify("IceBlock grants original 130 percent AP shield",shield!=null && Mathf.Abs(shield.Amount-1.3f*combat.abilityPower)<.01f && shield.Count==1);
            player.Damage(10,victim);Verify("shield absorbs damage before health",Mathf.Abs(player.Health-startHealth)<.01f && Mathf.Abs(shield.Amount-(1.3f*combat.abilityPower-10))<.01f);
            yield return null;
            var playerBar=flow.hud.GetComponentsInChildren<MZXFake.UI.OriginalWorldHealthBar>(true).First(b=>b.target==player);playerBar.RefreshNow();
            Verify("player original healthbar displays remaining shield",playerBar.shieldFill!=null && playerBar.shieldFill.gameObject.activeSelf && playerBar.shieldFill.fillAmount>0);
            float locked=p.Remaining(1);yield return new WaitForSeconds(.2f);
            Verify("IceBlock cooldown stays locked while shield lives",Mathf.Abs(p.Remaining(1)-locked)<.01f && !p.TryCast(1,Vector3.forward));
            p.Unequip(iceItem.id);p.Equip(starItem.id,1);p.ReduceCooldownRatio(1,1);
            Verify("swapping and reducing cooldown cannot bypass active shield lock",!p.TryCast(1,Vector3.forward));p.Unequip(starItem.id);p.Equip(iceItem.id,1);p.Equip(starItem.id,2);
            health=victim.Health;float remainingShield=shield.Amount;player.Damage(100,victim);float afterDamage=player.Health;
            yield return new WaitForSeconds(.15f);
            Verify("shield break causes exactly one original cold explosion",shield.Amount==0 && shield.Explosions==1 && shield.LastHitCount==1 && state.ColdStacks==1 && Mathf.Abs(health-victim.Health-1.6f*combat.abilityPower)<.04f);
            Verify("shield break passes only unabsorbed damage to health",Mathf.Abs(startHealth-afterDamage-(100-remainingShield))<.02f);
            Verify("IceBlock heals 60 percent AP per affected enemy",Mathf.Abs(player.Health-afterDamage-.6f*combat.abilityPower)<.02f);
            p.ReduceCooldownRatio(1,1);victim.ResetEntity();victim.Relocate(ground+Vector3.forward*2,Quaternion.identity);player.Relocate(ground,Quaternion.identity);player.invulnerableUntil=999999;
            Verify("second shield starts after original effect ends",p.TryCast(1,Vector3.forward));float fullShield=shield.Amount;flow.Show(GameplayWindow.Pause);
            yield return new WaitForSecondsRealtime(.2f);Verify("pause preserves shield amount and duration",shield.Amount==fullShield);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            yield return new WaitForSeconds(3.15f);
            Verify("natural shield expiry explodes and starts six-second cooldown",shield.Amount==0 && shield.Explosions==2 && state.ColdStacks==1 && p.Remaining(1)>5.5f && p.Remaining(1)<=6);
            state.Clear();victim.ResetEntity();victim.Relocate(ground+Vector3.forward*2,Quaternion.identity);player.Relocate(ground,Quaternion.identity);combat.CancelActions();p.ReduceCooldownRatio(2,1);health=victim.Health;
            Verify("equipped original Starfall starts",p.TryCast(2,Vector3.forward));yield return new WaitForSeconds(1.4f);
            Verify("four original Starfall projectiles hit and attach four Light stacks",state.LightStacks==4 && victim.LastDamageElement==CombatElement.Light && victim.LastDamageCritical && Mathf.Abs(health-victim.Health-4.3f*.7f*combat.abilityPower)<.05f,"stacks="+state.LightStacks+" damage="+(health-victim.Health));
            Verify("Starfall uses actual cooldown after launch",p.Remaining(2)>6 && p.Remaining(2)<8);
            var dummy=new GameObject("Weighted Starfall Test").AddComponent<CombatEntity>();dummy.maxHealth=300000;
            var targets=new List<CombatEntity>{victim,dummy};Verify("Starfall weighted selection honors max-health intervals",OriginalStarfall.WeightedTarget(targets,.24f)==victim && OriginalStarfall.WeightedTarget(targets,.26f)==dummy && OriginalStarfall.WeightedTarget(targets,.99f)==dummy);Destroy(dummy.gameObject);
            victim.Damage(1,player,CombatElement.Cold);victim.Damage(1,player,CombatElement.Fire);victim.Damage(1,player,CombatElement.Dark);flow.AttachHealthBar(victim,ForestMonsterKind.SpiderSpitter);yield return null;
            var bar=flow.healthBarParent.GetComponentsInChildren<MZXFake.UI.OriginalWorldHealthBar>().First(b=>b.target==victim);var hud=bar.GetComponent<MZXFake.UI.OriginalElementHud>();hud.RefreshNow();
            Verify("original healthbar displays all four original icons and counts",hud.fireIcon.sprite==catalog.fire.icon && hud.coldIcon.sprite==catalog.cold.icon && hud.lightIcon.sprite==catalog.light.icon && hud.darkIcon.sprite==catalog.dark.icon && hud.coldText.text=="1" && hud.lightText.text=="4" && hud.darkText.text=="1");
            yield return new WaitForSeconds(3.2f);Capture("cold-light");
            shield.Clear();player.Elements?.Clear();p.Unequip(iceItem.id);p.Unequip(starItem.id);p.items.Remove(iceItem);p.items.Remove(starItem);
            for(int i=0;i<oldItems.Length;i++)oldItems[i].slot=oldSlots[i];p.Refresh();combat.CancelActions();player.Heal(99999);player.invulnerableUntil=999999;
            go.SetActive(false);Destroy(go);bar.gameObject.SetActive(false);Destroy(bar.gameObject);yield return null;
        }

                private IEnumerator VerifyMemoryExpansion()
        {
            var flow=run.flow;var p=flow.progression;var player=run.round.player;var combat=player.GetComponent<LacertaCombat>();
            flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;combat.CancelActions();player.ClearControl();
            Verify("expanded original memory pool contains seven common skills",p.catalog.memories.Count(m=>m.rarity==0)==7 && p.catalog.memories.All(m=>m.icon!=null));
            var spear=p.catalog.memories.First(m=>m.kind==MemoryKind.DarkSpear);var slash=p.catalog.memories.First(m=>m.kind==MemoryKind.SwiftSlash);var water=p.catalog.memories.First(m=>m.kind==MemoryKind.SparklingWaterGun);
            Verify("original names and control skill assets bound",spear.title=="黑色长矛" && slash.title=="敏捷斩击" && water.title=="沁爽水枪" && spear.empoweredImpact!=null && slash.castEffect!=null && water.flight!=null && water.verticalCurve.length==2);
            Verify("DarkSpear exact source combat parameters",spear.adFactor==2.3f && spear.cooldown==5 && spear.windup==.175f && spear.stunDuration==.45f && spear.boxSize==new Vector2(2.5f,6.5f) && spear.boxOffset==new Vector2(0,3.25f) && spear.empoweredAmp==1 && spear.shieldDamageAmp==1 && spear.empowerHealAD==.2f && spear.element==CombatElement.Dark);
            Verify("SwiftSlash exact source dash and refund parameters",slash.adFactor==2.2f && slash.dashDistance==5.5f && slash.dashDuration==.22f && slash.cooldownRefundRatio==.4f && slash.cooldown==7);
            Verify("water exact source charges, literal damage, heal and stun",water.maxCharges==3 && water.cooldown==4 && water.literalDamage==1 && water.friendlyHealAP==.7f && water.stunDuration==1.5f && water.collisionRadius==1 && !water.collideTerrain);
            var definition=run.encounter.catalog.monsters.First(d=>d.kind==ForestMonsterKind.Scarab);var ground=run.encounter.Room.areas[0].nodes[0];if(NavMesh.SamplePosition(ground,out var floor,20,NavMesh.AllAreas))ground=floor.position+Vector3.up*.08f;
            Vector3 direction=Vector3.forward;
            for(int i=0;i<8;i++){var d=Quaternion.Euler(0,i*45,0)*Vector3.forward;if(!NavMesh.Raycast(ground,ground+d*6,out var hit,NavMesh.AllAreas)){direction=d;break;}}
            var side=Vector3.Cross(Vector3.up,direction);var rotation=Quaternion.LookRotation(direction);
            var enemies=new List<CombatEntity>();
            for(int i=0;i<3;i++)
            {
                var go=Instantiate(definition.prefab);go.SetActive(false);go.GetComponent<ForestEnemy>().enabled=false;go.GetComponent<ForestEnemy>().definition=definition;
                var e=go.GetComponent<CombatEntity>();e.maxHealth=200000;e.ResetEntity();go.SetActive(true);Physics.IgnoreCollision(e.GetComponent<CharacterController>(),player.GetComponent<CharacterController>());enemies.Add(e);
            }
            var victim=enemies[0];var second=enemies[1];var outside=enemies[2];
            void PlaceTargets(){victim.ResetEntity();second.ResetEntity();outside.ResetEntity();victim.Relocate(ground+direction*4+side*.8f,rotation);second.Relocate(ground+direction*8,rotation);outside.Relocate(ground+direction*4+side*3,rotation);player.Relocate(ground,rotation);combat.CancelActions();player.ClearControl();}
            var oldItems=p.items.ToArray();var oldSlots=oldItems.Select(i=>i.slot).ToArray();foreach(var item in oldItems)item.slot=-1;
            DreamItem Add(MemoryKind kind,int seed){var item=p.Roll(false,new DewRandom((uint)seed));item.definition=Array.FindIndex(p.catalog.memories,m=>m.kind==kind);p.items.Add(item);return item;}
            var spearItem=Add(MemoryKind.DarkSpear,920);var slashItem=Add(MemoryKind.SwiftSlash,921);var waterItem=Add(MemoryKind.SparklingWaterGun,922);
            PlaceTargets();combat.criticalChance=0;p.Equip(spearItem.id,1);p.ReduceCooldownRatio(1,1);float health=victim.Health;
            Verify("actual DarkSpear cast starts",p.TryCast(1,direction));yield return new WaitForSeconds(.2f);
            Verify("DarkSpear delayed hit deals original 230 percent AD and attaches Dark",Mathf.Abs(health-victim.Health-2.3f*combat.attackDamage)<.04f && victim.Elements.DarkStacks==1 && victim.LastDamageElement==CombatElement.Dark && !victim.LastDamageCritical);
            Verify("DarkSpear box excludes targets outside width and length",second.Health==second.maxHealth && outside.Health==outside.maxHealth);
            Verify("DarkSpear applies source stun and pulls toward cast centerline",victim.IsStunned && Mathf.Abs(Vector3.Dot(victim.transform.position-ground,side))<.7f);
            var motor=victim.GetComponent<ForestEnemy>();motor.target=player;motor.enabled=true;yield return new WaitForSeconds(.1f);var frozen=victim.transform.position;yield return new WaitForSeconds(.15f);
            Verify("stun stops actual forest enemy locomotion",Vector3.Distance(frozen,victim.transform.position)<.08f);yield return new WaitForSeconds(.5f);
            Verify("forest enemy resumes after stun expiry",!victim.IsStunned && Vector3.Distance(frozen,victim.transform.position)>.1f);motor.enabled=false;
            victim.tenacity=50;victim.ApplyStun(1);Verify("stun duration scales by original tenacity",Mathf.Abs(victim.StunnedUntil-Time.time-.5f)<.01f);victim.tenacity=0;victim.ClearControl();victim.crowdControlImmune=true;Verify("control immunity rejects stun",!victim.ApplyStun(1));victim.crowdControlImmune=false;
            victim.ApplyStun(1);victim.gameObject.SetActive(false);Verify("disable clears stale control state",victim.StunnedUntil==0);victim.gameObject.SetActive(true);
            PlaceTargets();player.invulnerableUntil=0;player.Damage(100,victim);float playerHealth=player.Health;combat.criticalChance=1;p.ReduceCooldownRatio(1,1);health=victim.Health;
            Verify("empowered DarkSpear actual cast starts",p.TryCast(1,direction));yield return new WaitForSeconds(.35f);
            Verify("empowered DarkSpear doubles damage and marks critical",Mathf.Abs(health-victim.Health-2*2.3f*combat.attackDamage)<.05f && victim.LastDamageCritical);
            Verify("empowered DarkSpear heals original 20 percent AD per hit",Mathf.Abs(player.Health-playerHealth-.2f*combat.attackDamage)<.02f);combat.criticalChance=0;
            var targetCombat=victim.gameObject.AddComponent<LacertaCombat>();targetCombat.enabled=false;targetCombat.abilityPower=combat.abilityPower;
            var targetShield=victim.gameObject.AddComponent<OriginalIceShield>();var ice=p.catalog.memories.First(m=>m.kind==MemoryKind.IceBlock);
            victim.ResetEntity();victim.Relocate(ground+direction*10,rotation);targetShield.Apply(victim,ice,1,null,1);float shieldAmount=targetShield.Amount;health=victim.Health;
            victim.Damage(100,player,CombatElement.None,1,false,2);
            Verify("shield damage multiplier consumes shield without multiplying remaining health damage",targetShield.Amount==0 && Mathf.Abs(health-victim.Health-(100-shieldAmount/2))<.04f);targetShield.Clear();
            PlaceTargets();targetShield.Apply(victim,ice,1,null,1);p.ReduceCooldownRatio(1,1);Verify("shielded DarkSpear branch casts",p.TryCast(1,direction));yield return new WaitForSeconds(.35f);
            Verify("DarkSpear shield hit marks critical and depletes original shield",victim.LastElementalDamageCritical && victim.Elements.DarkStacks==1 && targetShield.Amount==0);targetShield.Clear();Destroy(targetShield);Destroy(targetCombat);
            PlaceTargets();victim.Relocate(ground+direction*3,rotation);second.Relocate(ground+direction*5,rotation);p.Equip(slashItem.id,1);p.ReduceCooldownRatio(1,1);player.invulnerableUntil=0;playerHealth=player.Health;var start=player.transform.position;health=victim.Health;float secondHealth=second.Health;
            Verify("actual SwiftSlash starts",p.TryCast(1,direction));yield return new WaitForSeconds(.05f);
            Verify("SwiftSlash grants source unstoppable during dash",!player.ApplyStun(1));player.Damage(5,victim);Verify("unstoppable still allows damage",Mathf.Abs(playerHealth-player.Health-5)<.02f);yield return new WaitForSeconds(.3f);
            Verify("SwiftSlash moves up to original dash distance",Vector3.Distance(start,player.transform.position)>1 && Vector3.Distance(start,player.transform.position)<=5.6f,"distance="+Vector3.Distance(start,player.transform.position));
            Verify("SwiftSlash sweep hits two targets once each",Mathf.Abs(health-victim.Health-2.2f*combat.attackDamage)<.04f && Mathf.Abs(secondHealth-second.Health-2.2f*combat.attackDamage)<.04f,"first="+(health-victim.Health)+" second="+(secondHealth-second.Health));
            Verify("SwiftSlash first hit refunds forty percent once",p.Remaining(1)>3.3f && p.Remaining(1)<4.3f,"remaining="+p.Remaining(1));Verify("SwiftSlash excludes side target",outside.Health==outside.maxHealth);player.invulnerableUntil=999999;
            PlaceTargets();victim.Relocate(ground+direction*4,rotation);second.Relocate(ground+direction*7,rotation);p.Equip(waterItem.id,2);p.ReduceCooldownRatio(2,1);yield return null;
            var friend=new GameObject("Water Friend Test").AddComponent<CombatEntity>();friend.faction=player.faction;friend.maxHealth=200;friend.ResetEntity();friend.transform.position=ground+direction*3;friend.Damage(100,victim);friend.Damage(1,victim,CombatElement.Fire);friend.Damage(1,victim,CombatElement.Cold);float friendHealth=friend.Health;health=victim.Health;
            Verify("water begins with three source charges",p.Charges(2)==3);Verify("actual water first cast starts",p.TryCast(2,direction));yield return new WaitForSeconds(.25f);
            Verify("water projectile damages and stuns two enemies",Mathf.Abs(health-victim.Health-1)<.02f && victim.IsStunned && Mathf.Abs(second.maxHealth-second.Health-1)<.02f && second.IsStunned);
            Verify("water heals friend and removes only Fire",Mathf.Abs(friend.Health-friendHealth-.7f*combat.abilityPower)<.02f && friend.Elements.FireStacks==0 && friend.Elements.ColdStacks==1);
            Verify("water consumes one charge while remaining usable",p.Charges(2)==2 && p.Remaining(2)==0 && p.RechargeRemaining(2)>3.5f && p.RechargeRemaining(2)<=4);
            friend.isSummon=true;friendHealth=friend.Health;Verify("water second stored charge casts",p.TryCast(2,direction));yield return new WaitForSeconds(.25f);
            Verify("water applies original summon heal amplification",Mathf.Abs(friend.Health-friendHealth-.7f*combat.abilityPower*1.4f)<.02f);
            Verify("water third stored charge casts",p.TryCast(2,direction));yield return new WaitForSeconds(.25f);Verify("water rejects fourth cast when three charges exhausted",p.Charges(2)==0 && !p.TryCast(2,direction));
            var waterHud=flow.hud.GetComponentsInChildren<MZXFake.UI.OriginalSkillHud>(true).First(h=>h.skillType==2);waterHud.RefreshNow();
            Verify("water HUD shows exhausted charges and recharge progress",waterHud.multipleCharges.activeSelf && waterHud.chargesText.text=="0" && waterHud.chargesFill.fillAmount>0 && waterHud.cooldownFill.fillAmount>0);
            float remaining=p.RechargeRemaining(2);flow.Show(GameplayWindow.Pause);yield return new WaitForSecondsRealtime(.2f);
            Verify("pause freezes charged memory recharge",Mathf.Abs(p.RechargeRemaining(2)-remaining)<.01f);flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;
            p.Equip(waterItem.id,1);Verify("moving water to another socket preserves exhausted charge bank",p.Charges(1)==0 && !p.TryCast(1,direction));p.Equip(waterItem.id,2);
            yield return new WaitForSeconds(p.RechargeRemaining(2)+.15f);Verify("water regenerates exactly one sequential charge",p.Charges(2)==1 && p.RechargeRemaining(2)>3.5f);p.ReduceCooldownRatio(2,1);Verify("cooldown ratio refund restores one pending charge",p.Charges(2)==2);p.ReduceCooldownRatio(2,1);Verify("charge refunds stop at source maximum",p.Charges(2)==3 && p.RechargeRemaining(2)==0);
            player.invulnerableUntil=0;player.ApplyStun(.5f);Verify("stunned player cannot cast equipped memories",!p.TryCast(2,direction));player.ClearControl();player.invulnerableUntil=999999;
            p.Equip(spearItem.id,1);p.Select(waterItem.id);flow.Show(GameplayWindow.Skills);yield return null;Capture("memory-expansion-inventory");flow.Show(GameplayWindow.None);player.GetComponent<CombatInput>().enabled=false;yield return null;Capture("memory-expansion-hud");
            foreach(var shot in FindObjectsOfType<CombatProjectile>())Destroy(shot.gameObject);foreach(var e in enemies){e.gameObject.SetActive(false);Destroy(e.gameObject);}friend.gameObject.SetActive(false);Destroy(friend.gameObject);
            p.Unequip(spearItem.id);p.Unequip(slashItem.id);p.Unequip(waterItem.id);p.items.Remove(spearItem);p.items.Remove(slashItem);p.items.Remove(waterItem);for(int i=0;i<oldItems.Length;i++)oldItems[i].slot=oldSlots[i];p.Refresh();combat.CancelActions();player.ClearControl();player.Elements?.Clear();player.Heal(999999);player.invulnerableUntil=999999;yield return null;
        }

        private int[] Route(int start,int end)
        {
            var q=new Queue<int>();q.Enqueue(start);var previous=new Dictionary<int,int>{{start,-1}};
            while(q.Count>0){int current=q.Dequeue();if(current==end)break;for(int i=0;i<run.Session.Layout.nodes.Length;i++)if(run.Session.Layout.Connected(current,i)&&!previous.ContainsKey(i)){previous[i]=current;q.Enqueue(i);}}
            var result=new List<int>();for(int at=end;at!=start;at=previous[at])result.Add(at);result.Reverse();return result.ToArray();
        }
        private void Finish()
        {
            if(finished)return;finished=true;Application.logMessageReceived-=Log;Time.timeScale=1;bool passed=errors.Count==0&&checks.All(c=>c.passed);
            Directory.CreateDirectory(Path.GetDirectoryName(output));File.WriteAllText(output,JsonUtility.ToJson(new Report{utc=DateTime.UtcNow.ToString("o"),passed=passed,checks=checks,runtimeErrors=errors},true));Application.Quit(passed?0:1);
        }
    }
}


