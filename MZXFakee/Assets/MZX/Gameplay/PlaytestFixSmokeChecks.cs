using System;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using MZXFake.UI;
using MZXFake.World;
using MZXFake.Combat;
namespace MZXFake.Gameplay
{
    public sealed partial class GameplaySmokeRunner
    {
        private IEnumerator VerifyPlaytestFixes()
        {
            var flow=run.flow;var player=run.round.player;
            flow.Begin();run.ShowMap(false);player.GetComponent<CombatInput>().enabled=false;
            Time.timeScale=0;player.GetComponent<LacertaCombat>().enabled=false;player.GetComponent<CharacterController>().enabled=false;run.encounter.enabled=false;run.CurrentEnvironment.SetActive(false);
            foreach(var catalog in Environment.GetCommandLineArgs().Contains("--mzx-playtest-ui-only")?Array.Empty<OriginalRoomCatalog>():new[]{run.forestCatalog,run.snowCatalog})
            foreach(var art in catalog.rooms)
            {
                var obj=Instantiate(art.environment);var room=obj.GetComponent<ForestRoomGameplay>();room.Initialize(1412,true);
                yield return null;Physics.SyncTransforms();
                var triangles=NavMesh.CalculateTriangulation();
                var centers=Enumerable.Range(0,triangles.indices.Length/3).Select(n=>(triangles.vertices[triangles.indices[n*3]]+triangles.vertices[triangles.indices[n*3+1]]+triangles.vertices[triangles.indices[n*3+2]])/3).ToArray();
                foreach(var area in room.areas)
                {
                    Verify(art.id+" / "+area.sourcePath+" includes original triangle weights",area.HasOriginalSpawnGeometry);
                    var rules=art.id.Contains("SnowMountain")?run.snowGameplay:run.forestGameplay;
                    var rule=rules.Rule(area.rule);
                    var inside=centers.Where(p=>area.Contains(p)).OrderBy(p=>Vector3.Distance(p,area.Center)).ToArray();
                    bool any=false;Vector3 pivot=default;
                    foreach(var p in inside.Take(150))
                        if(SectionSpawnPlacement.Filter(room,area,p,p,.4f,Array.Empty<Vector3>(),0,out pivot)){any=true;break;}
                    Verify(art.id+" / "+area.sourcePath+" has walkable section interior",any);
                    if(!any)continue;
                    for(int sample=0;sample<16;sample++)
                    {
                        // Test the center and a walkable edge, with spacing from an existing monster.
                        var edgePoint=pivot;foreach(var edgeCandidate in inside.Reverse().Take(150)){if(SectionSpawnPlacement.Filter(room,area,edgeCandidate,pivot,.4f,Array.Empty<Vector3>(),0,out edgePoint))break;}var from=sample%3==0?pivot:edgePoint;
                        if(sample%3==2 && NavMesh.SamplePosition(art.heroSpawn,out var entryNav,2,NavMesh.AllAreas))from=entryNav.position;
                        if(!NavMesh.SamplePosition(from,out var fromNav,1,NavMesh.AllAreas))fromNav.position=pivot;
                        var occupied=sample%2==0?Array.Empty<Vector3>():new[]{pivot};
                        var positionRandom=new DewRandom((uint)(sample*7907+718));Vector3 point=default;Quaternion rotation=Quaternion.identity;bool chosen=false;int retries=0;
                        // Exercise the same persistent RNG retry used by SpawnWaves. Narrow raised
                        // walkways may legitimately defer rather than returning an unsafe point.
                        while(!chosen && retries<8){chosen=SectionSpawnPlacement.TryChoose(room,area,fromNav.position,positionRandom,rule.spawnMin,rule.spawnMax,.4f,occupied,false,out point,out rotation);retries++;}
                        bool valid=chosen && area.Contains(point) && NavMesh.SamplePosition(point,out var nav,.2f,NavMesh.AllAreas);
                        var path=new NavMeshPath();valid=valid && NavMesh.CalculatePath(fromNav.position,point,NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete;
                        valid=valid && Vector2.Distance(new Vector2(fromNav.position.x,fromNav.position.z),new Vector2(point.x,point.z))>=rule.spawnMin-.001f;
                        valid=valid && !occupied.Any(p=>Vector3.Distance(p,point)<.99f);
                        bool bandExists=inside.Any(p=>Vector2.Distance(new Vector2(p.x,p.z),new Vector2(fromNav.position.x,fromNav.position.z))>=rule.spawnMin+.1f && Vector2.Distance(new Vector2(p.x,p.z),new Vector2(fromNav.position.x,fromNav.position.z))<rule.spawnMax-.1f && SectionSpawnPlacement.Filter(room,area,p,fromNav.position,.4f,occupied,0,out var legal));
                        if(bandExists)valid=valid && Vector2.Distance(new Vector2(point.x,point.z),new Vector2(fromNav.position.x,fromNav.position.z))<rule.spawnMax+.001f;
                        Verify(art.id+" / "+area.sourcePath+" source placement "+sample+" is inside, reachable and obeys original distance",valid,"position="+point+" player="+fromNav.position+" distance="+Vector2.Distance(new Vector2(point.x,point.z),new Vector2(fromNav.position.x,fromNav.position.z))+" retries="+retries+" bandExists="+bandExists+" chosen="+chosen+" contains="+area.Contains(point)+" nav="+NavMesh.SamplePosition(point,out var diagnosticNav,.2f,NavMesh.AllAreas)+" path="+path.status);
                    }
                    if(area.spawnOverride!=null)
                    {
                        bool chosen=SectionSpawnPlacement.TryChoose(room,area,pivot,new DewRandom(53),4,18,.4f,Array.Empty<Vector3>(),true,out var point,out var rotation);
                        Verify(art.id+" original override is valid and preserves rotation",chosen&&Vector3.Distance(point,area.spawnOverride.position)<1&&Quaternion.Angle(rotation,area.spawnOverride.rotation)<.01f);
                        if(chosen)
                        {
                            bool blocked=SectionSpawnPlacement.TryChoose(room,area,pivot,new DewRandom(53),3,10,.4f,new[]{point},true,out var blockedPoint,out var blockedRotation);
                            Verify(art.id+" occupied fixed source spawn waits instead of choosing a random point",!blocked);
                        }
                    }
                }
                obj.SetActive(false);Destroy(obj);yield return null;
            }
            run.CurrentEnvironment.SetActive(true);run.CurrentEnvironment.GetComponent<ForestRoomGameplay>().BuildNavigation();
            player.GetComponent<LacertaCombat>().enabled=true;player.GetComponent<CharacterController>().enabled=true;run.encounter.enabled=true;flow.Begin();run.ShowMap(false);
            int node=Enumerable.Range(0,run.Session.Layout.nodes.Length).First(i=>run.Session.Layout.Connected(0,i)&&run.Session.Layout.nodes[i].type==WorldNodeType.Combat);
            Capture("transition-before");run.Session.ClearCurrent();run.ShowMap(true);yield return null;yield return null;int old=run.Session.CurrentNode;
            var button=run.map.nodeParent.GetComponentsInChildren<OriginalWorldNode>().First(n=>n.Index==node).button;
            Verify("map click starts original transition",Click(button)&&run.UITravelPending&&run.Session.CurrentNode==old);
            Verify("transition blocks duplicate clicks and combat",!run.RequestTravel(node)&&!player.GetComponent<CombatInput>().enabled&&Time.timeScale==0);
            yield return new WaitForSecondsRealtime(.25f);
            Verify("transition advances while gameplay is paused",run.roomTransition.Visible&&run.roomTransition.Progress>0);
            Verify("transition overlay spans actual screen",TransitionSpansScreen());
            Verify("standalone transition retains original texture sampler",hudTransitionImages().All(i=>i.materialForRendering.GetFloat("_MZXUIUseSpriteRect")==0));
            Capture("transition-cover");
            Verify("transition changes rendered pixels",TransitionPixelsChanged(),string.Join(" | ",hudTransitionImages().Select(i=>i.name+" rect="+i.rectTransform.rect+" alpha="+i.canvasRenderer.GetAlpha()+" cull="+i.canvasRenderer.cull+" threshold="+i.materialForRendering.GetFloat("_AlphaRoundThreshold")+" uv="+UnityEngine.Sprites.DataUtility.GetOuterUV(i.sprite)+" shader="+i.materialForRendering.shader.name)));
            yield return new WaitForSecondsRealtime(.32f);
            Verify("new room loads only after coverage",run.Session.CurrentNode==node&&run.LastTravelCoverage>=.999f);
            yield return new WaitForSecondsRealtime(.6f);
            Verify("transition restores controls and removes overlay",!run.UITravelPending&&!run.roomTransition.Visible&&Time.timeScale==1&&player.GetComponent<CombatInput>().enabled);
            yield return run.roomTransition.Cover(true);Capture("transition-full");
            Verify("full transition covers every screen region",TransitionFullyCovers());
            yield return run.roomTransition.Cover(false);Capture("transition-revealed");
            Verify("reveal completes and disables full-screen overlay",!run.roomTransition.Visible&&run.roomTransition.Progress==0);
            player.GetComponent<CombatInput>().enabled=false;run.encounter.enabled=false;
            foreach(var m in run.encounter.monsters)if(m!=null)m.gameObject.SetActive(false);
            var enemy=Instantiate(run.encounter.catalog.monsters[0].prefab);enemy.SetActive(false);var source=enemy.GetComponent<CombatEntity>();source.faction=1;
            var bar=FindObjectsOfType<OriginalWorldHealthBar>().First(b=>b.target==player);var hud=flow.hud;
            var healthPosition=player.transform.position;var healthRotation=player.transform.rotation;player.ResetEntity();player.Relocate(healthPosition,healthRotation);player.invulnerableUntil=0;hud.RefreshNow();bar.RefreshNow();yield return new WaitForSecondsRealtime(.7f);
            Capture("health-full");VerifyBarGeometry(hud.healthFill,1,"HUD full health");VerifyBarGeometry(bar.fill,1,"overhead full health");
            player.Damage(player.maxHealth*.5f,source,pure:true);hud.RefreshNow();bar.RefreshNow();
            Verify("damage leaves a visible trailing delta",bar.delta.transform.localScale.x>bar.fill.fillAmount&&hud.healthDelta.transform.localScale.x>hud.healthFill.fillAmount);
            yield return new WaitForSecondsRealtime(.8f);Capture("health-half");VerifyBarGeometry(hud.healthFill,.5f,"HUD half health");VerifyBarGeometry(bar.fill,.5f,"overhead half health");
            Verify("delta settles to remaining health",Mathf.Abs(bar.delta.transform.localScale.x-.5f)<.01f&&Mathf.Abs(hud.healthDelta.transform.localScale.x-.5f)<.01f);
            player.Damage(player.maxHealth*.45f,source,pure:true);yield return new WaitForSecondsRealtime(.8f);Capture("health-low");VerifyBarGeometry(bar.fill,.05f,"overhead low health");
            var shield=player.GetComponent<OriginalIceShield>()??player.gameObject.AddComponent<OriginalIceShield>();
            var def=flow.progression.catalog.memories.First(m=>m.kind==MemoryKind.IceBlock);shield.Apply(player,def,1,flow.progression,0);
            yield return new WaitForSecondsRealtime(.5f);Capture("health-shield");
            float maximum=Mathf.Max(player.maxHealth,player.Health+player.Shield);
            Verify("shield extends behind HP and HUD text includes amount",bar.shieldFill.gameObject.activeInHierarchy&&Mathf.Abs(bar.shieldFill.transform.localScale.x-(player.Health+player.Shield)/maximum)<.01f&&hud.healthText.Text.Contains(" + "));
            shield.Clear();player.Heal(player.maxHealth);yield return new WaitForSecondsRealtime(.8f);Capture("health-healed");VerifyBarGeometry(bar.fill,1,"healing returns to full width");
            var mask=hud.healthFill.transform.parent;
            Verify("unapplied curse overlay stays hidden",!mask.Find("Curse Overlay").gameObject.activeSelf);
            Destroy(enemy);run.encounter.enabled=true;player.invulnerableUntil=999999;
            // Exercise a real multi-wave section, rather than only calling the placement helper.
            int actualSpawns=0;
            Action<ForestEnemy> observe=enemy=>
            {
                enemy.enabled=false;
                var rule=run.encounter.catalog.Rule(enemy.area.rule);var point=enemy.transform.position;var from=player.transform.position;
                float distance=Vector2.Distance(new Vector2(point.x,point.z),new Vector2(from.x,from.z));
                bool fixedPosition=enemy.area.spawnOverride!=null;
                Verify("actual wave source spawn "+actualSpawns,enemy.area.Contains(point) && (fixedPosition || distance>=rule.spawnMin-.001f),"monster="+enemy.definition.id+" point="+point+" player="+from+" distance="+distance);
                if(actualSpawns++==0)Capture("spawn-source-frozen");
            };
            run.encounter.MonsterSpawned+=observe;
            yield return ClearRoom(false);
            run.encounter.MonsterSpawned-=observe;
            Verify("real forest waves checked before AI movement",actualSpawns>4);
            Verify("forest clear still unlocks room and rewards",run.Session.Cleared[node]&&run.encounter.Spawned>4&&run.encounter.RemainingAreas==0&&flow.Window==GameplayWindow.None);
            Capture("forest-cleared");Time.timeScale=1;
        }
        private void VerifyBarGeometry(Image image,float ratio,string name)
        {
            Canvas.ForceUpdateCanvases();var mesh=image.canvasRenderer.GetMesh();
            float measured=mesh!=null&&mesh.vertexCount>0?mesh.bounds.size.x/image.rectTransform.rect.width:-1;
            Verify(name+" actual rendered mesh width",Mathf.Abs(measured-ratio)<.02f,"measured="+measured+" expected="+ratio);
        }
        private Image[] hudTransitionImages()=>run.roomTransition.PresentationCanvas.GetComponentsInChildren<Image>(true);
        private bool TransitionSpansScreen()
        {
            Canvas.ForceUpdateCanvases();var corners=new Vector3[4];
            foreach(var image in hudTransitionImages())
            {
                image.rectTransform.GetWorldCorners(corners);
                var min=RectTransformUtility.WorldToScreenPoint(null,corners[0]);var max=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
                if(Vector2.Distance(min,Vector2.zero)>2||Vector2.Distance(max,new Vector2(Screen.width,Screen.height))>2)return false;
            }
            return true;
        }
        private bool TransitionFullyCovers()
        {
            if(!capture)return false;var texture=new Texture2D(2,2);
            texture.LoadImage(System.IO.File.ReadAllBytes(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(output),"gameplay-transition-full.png")));
            var pixels=texture.GetPixels32();int dark=0,sampled=0;
            for(int y=1;y<texture.height-1;y+=7)for(int x=1;x<texture.width-1;x+=7)
            {var c=pixels[y*texture.width+x];if(c.r<15&&c.g<15&&c.b<15)dark++;sampled++;}
            Destroy(texture);return sampled>0&&dark/(float)sampled>.995f;
        }
        private bool TransitionPixelsChanged()
        {
            if(!capture)return false;
            string dir=System.IO.Path.GetDirectoryName(output);
            var a=new Texture2D(2,2);var b=new Texture2D(2,2);
            a.LoadImage(System.IO.File.ReadAllBytes(System.IO.Path.Combine(dir,"gameplay-transition-before.png")));
            b.LoadImage(System.IO.File.ReadAllBytes(System.IO.Path.Combine(dir,"gameplay-transition-cover.png")));
            var pa=a.GetPixels32();var pb=b.GetPixels32();long delta=0;
            for(int i=0;i<pa.Length;i+=16)delta+=Math.Abs(pa[i].r-pb[i].r)+Math.Abs(pa[i].g-pb[i].g)+Math.Abs(pa[i].b-pb[i].b);
            double average=delta/(double)(pa.Length/16*3*255);Destroy(a);Destroy(b);return average>.04;
        }
    }
}


