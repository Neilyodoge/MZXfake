using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.World
{
    public sealed class WorldSmokeRunner : MonoBehaviour
    {
        [Serializable] private sealed class Check {public string name,details;public bool passed;}
        [Serializable] private sealed class Report {public string utc;public bool passed;public List<Check> checks;public List<string> runtimeErrors;}
        [Serializable] private sealed class Vector {public uint seed;public uint[] values;}
        [Serializable] private sealed class Vectors {public Vector[] vectors;}
        private readonly List<Check> checks=new List<Check>();
        private readonly List<string> errors=new List<string>();
        private bool finished;
        private string reportPath;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if(!Environment.GetCommandLineArgs().Contains("--mzx-world-test"))return;
            new GameObject("BackgroundWorldTests").AddComponent<WorldSmokeRunner>();
        }
        private void Awake()
        {
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"--mzx-report");
            reportPath=i>=0 && i+1<args.Length?args[i+1]:Path.Combine(Application.dataPath,"../world-test-report.json");
            Application.runInBackground=true;Application.targetFrameRate=60;AudioListener.volume=0;Application.logMessageReceived+=Log;
        }
        private void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error||type==LogType.Assert)errors.Add(message);}
        private void Verify(string name,bool passed,string details=""){checks.Add(new Check{name=name,passed=passed,details=details});}
        private IEnumerator Start()
        {
            yield return null;yield return null;
            Exception failure=null;try{ValidateData();}catch(Exception exception){failure=exception;}
            if(failure!=null){Verify("world data validation completed",false,failure.ToString());Finish();yield break;}
            var run=FindObjectOfType<WorldRun>();
            Verify("forest run booted",run!=null && run.Session!=null && run.Session.CurrentNode==0);
            if(run==null){Finish();yield break;}
            run.round.player.GetComponent<CombatInput>().enabled=false;
            try
            {
                Verify("forest room catalog complete",run.catalog.rooms.Length==25 && run.catalog.rooms.All(r=>r.environment!=null));
                Verify("original start room loaded",run.CurrentRoomId=="Room_Forest_Start_0" && run.CurrentEnvironment!=null);
                Verify("original start spawn used",Vector3.Distance(run.round.player.transform.position,run.catalog.Find(run.CurrentRoomId).heroSpawn)<.3f);
                ValidateRoomAssets(run);
            }
            catch(Exception exception){Verify("room art checks completed",false,exception.ToString());}
            run.flow.Begin();run.ShowMap(true);yield return null;yield return null;Canvas.ForceUpdateCanvases();yield return null;
            Verify("world map shows original nodes",run.map.NodeCount==run.Session.Layout.nodes.Length && run.map.NodeCount>0);
            int expectedEdges=0;var layout=run.Session.Layout;for(int a=0;a<layout.nodes.Length;a++)for(int b=a+1;b<layout.nodes.Length;b++)if(layout.Connected(a,b))expectedEdges++;
            Verify("world map draws actual graph edges",run.map.EdgeCount==expectedEdges);
            Verify("original node icons bound",run.map.nodePrefab.normal.sprites.All(s=>s!=null) && run.map.nodePrefab.exitBoss.sprites.All(s=>s!=null));
            Verify("original line sprite bound",run.map.edgePrefab.lineRenderer.OriginalSprite!=null);
            var nodes=run.map.nodeParent.GetComponentsInChildren<OriginalWorldNode>();
            Verify("only adjacent cleared-room destinations enabled",nodes.All(n=>n.button.interactable==run.CanTravel(n.Index)));
            Verify("map freezes combat input",!run.round.player.GetComponent<CombatInput>().enabled && Time.timeScale==0);
            var line=run.map.nodeParent.GetComponentInChildren<OriginalMapLine>();
            Verify("original edge generates visible mesh",line!=null && line.canvasRenderer.GetMesh()!=null && line.canvasRenderer.GetMesh().vertexCount>=4);
            run.ShowMap(false);run.round.player.GetComponent<CombatInput>().enabled=false;
            Verify("map closing restores time",Time.timeScale==1);
            var hud=FindObjectOfType<OriginalCombatHud>();hud.RefreshNow();
            Verify("start room does not show combat victory",!hud.resultView.activeSelf);
            // Multiwave combat, rewards, merchants and graph traversal are verified by GameplaySmokeRunner.
            Finish();
        }
        private void ValidateData()
        {
            var refs=JsonUtility.FromJson<Vectors>(Resources.Load<TextAsset>("MZX/OriginalRandomReference").text);
            foreach(var vector in refs.vectors)
            {
                var random=new DewRandom(vector.seed);bool match=true;foreach(uint expected in vector.values)if(random.NextUInt32()!=expected)match=false;
                Verify("original random golden vector "+vector.seed,match);
            }
            var definition=OriginalWorldDefinition.Load();Verify("all original zones present",definition.zones.Length==8);
            Verify("all original room definitions present",definition.zones.Sum(z=>z.rooms.Length)==182);
            foreach(var zone in definition.zones)foreach(uint seed in new uint[]{0,1,1412,uint.MaxValue})
            {
                var first=OriginalWorldGenerator.Generate(zone.Settings(),seed);
                var second=OriginalWorldGenerator.Generate(zone.Settings(),seed);
                bool stable=JsonUtility.ToJson(first)==JsonUtility.ToJson(second);
                bool reachable=Enumerable.Range(0,first.nodes.Length).All(i=>first.Distance(0,i)<10000);
                bool roles=first.nodes.Count(n=>n.type==WorldNodeType.Start)==1 && first.nodes.Count(n=>n.type==WorldNodeType.ExitBoss)==1;
                int shops=first.nodes.Count(n=>n.type==WorldNodeType.Merchant);
                roles&=shops>=zone.numOfMerchants.minimum && shops<=zone.numOfMerchants.maximum;
                bool matrix=first.distances.Length==first.nodes.Length*first.nodes.Length && Enumerable.Range(0,first.nodes.Length).All(i=>first.Distance(i,i)==0);
                matrix&=Enumerable.Range(0,first.nodes.Length).All(i=>i==first.bossNode || first.Distance(first.bossNode,i)==10000);
                Verify(zone.id+" seed "+seed+" deterministic connected topology",stable&&reachable&&roles&&matrix,"nodes="+first.nodes.Length+", merchants="+shops);
            }
            var session=new WorldSession(definition.Zone("Zone_Forest").Settings(),1412);var layout=session.Layout;
            Verify("initial travel only permits start",session.CanTravel(0) && !session.CanTravel(1) && !session.CanTravel(-1));
            session.Enter(0);session.ClearCurrent();
            Verify("travel reveals adjacent original nodes",Enumerable.Range(0,layout.nodes.Length).All(i=>!layout.Connected(0,i)||layout.nodes[i].status>=WorldNodeStatus.Revealed));
            var rooms=new HashSet<string>();bool unique=true;
            foreach(int node in Enumerable.Range(0,layout.nodes.Length).Where(i=>layout.nodes[i].type==WorldNodeType.Combat))
            {string id=session.ResolveRoom(node);if(!rooms.Add(id))unique=false;}
            Verify("combat room pool has no repeats before refill",unique);
            foreach(int node in Enumerable.Range(0,layout.nodes.Length).Where(i=>layout.nodes[i].type==WorldNodeType.Combat))
            {string id=session.ResolveRoom(node);Verify("room identity persists "+node,id==session.ResolveRoom(node));}
            int far=Enumerable.Range(1,layout.nodes.Length-1).First(i=>!layout.Connected(0,i));
            Verify("nonadjacent room travel rejected",!session.CanTravel(far));
        }
        private void ValidateRoomAssets(WorldRun run)
        {
            foreach(var art in run.catalog.rooms)
            {
                var obj=Instantiate(art.environment);Physics.SyncTransforms();
                bool terrain=obj.GetComponentsInChildren<Terrain>(true).All(t=>!t.drawInstanced && t.terrainData!=null);
                var renderers=obj.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
                bool materials=renderers.All(r=>r.sharedMaterials.All(m=>m!=null));
                // Terrain surface queries exercise each original spawn in the recovered collision geometry.
                bool ground=Physics.Raycast(art.heroSpawn+Vector3.up*2,Vector3.down,out var hit,4,~0,QueryTriggerInteraction.Ignore);
                Verify("original room assets "+art.id,terrain && materials && ground,"activeRenderers="+renderers.Length+", spawnGround="+ground);
                obj.SetActive(false);Destroy(obj);
            }
        }
        private void Finish()
        {
            if(finished)return;finished=true;Time.timeScale=1;
            bool passed=checks.All(c=>c.passed)&&errors.Count==0;
            var report=new Report{utc=DateTime.UtcNow.ToString("o"),passed=passed,checks=checks,runtimeErrors=errors};
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(reportPath)));File.WriteAllText(reportPath,JsonUtility.ToJson(report,true));
            Application.Quit(passed?0:1);
        }
        private void Update(){if(!finished && Time.realtimeSinceStartup>120){Verify("world test completion",false,"timeout");Finish();}}
        private void OnDestroy(){Application.logMessageReceived-=Log;}
    }
}
