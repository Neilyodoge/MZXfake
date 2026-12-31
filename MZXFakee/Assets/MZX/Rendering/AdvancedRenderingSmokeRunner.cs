using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using MZXFake.Combat;
using MZXFake.Gameplay;
using MZXFake.World;

namespace MZXFake.Rendering
{
    public sealed class AdvancedRenderingSmokeRunner:MonoBehaviour
    {
        [Serializable] private sealed class Check{public string name,details;public bool passed;}
        [Serializable] private sealed class Report{public bool passed;public string utc,device;public Check[] checks;public string[] runtimeErrors;}
        private readonly List<Check> checks=new List<Check>();
        private readonly List<string> errors=new List<string>();
        private string output,directory;private float start;private bool finished;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot(){if(Environment.GetCommandLineArgs().Contains("--mzx-advanced-render-test"))new GameObject("SilentAdvancedRenderingVerification").AddComponent<AdvancedRenderingSmokeRunner>();}
        private void Awake(){var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"--mzx-report");output=i>=0?args[i+1]:Path.GetFullPath("Research/advanced-rendering-report.json");directory=Path.GetDirectoryName(output);Directory.CreateDirectory(directory);AudioListener.volume=0;Application.runInBackground=true;Application.targetFrameRate=120;start=Time.realtimeSinceStartup;Application.logMessageReceived+=Log;}
        private void Log(string text,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(text+" | "+stack);}
        private void Verify(string name,bool passed,string details=""){checks.Add(new Check{name=name,passed=passed,details=details});Save(output+".progress.json");}
        private void Save(string path){File.WriteAllText(path,JsonUtility.ToJson(new Report{utc=DateTime.UtcNow.ToString("o"),device=SystemInfo.graphicsDeviceName,passed=checks.All(c=>c.passed)&&errors.Count==0,checks=checks.ToArray(),runtimeErrors=errors.ToArray()},true));}
        private void Finish(){if(finished)return;finished=true;Save(output);Application.logMessageReceived-=Log;Time.timeScale=1;Application.Quit(checks.All(c=>c.passed)&&errors.Count==0?0:1);}
        private void Update(){if(!finished&&Time.realtimeSinceStartup-start>140){Verify("advanced rendering watchdog",false);Finish();}}
        private Texture2D Read(RenderTexture target,string filename=null){var prior=RenderTexture.active;try{RenderTexture.active=target;var pixels=new Texture2D(target.width,target.height,TextureFormat.RGBA32,false);pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);pixels.Apply();if(filename!=null)File.WriteAllBytes(Path.Combine(directory,filename+".png"),pixels.EncodeToPNG());return pixels;}finally{RenderTexture.active=prior;}}
        private Texture2D Capture(Camera camera,string filename=null){var target=new RenderTexture(640,360,24,RenderTextureFormat.ARGBHalf);target.Create();var prior=camera.targetTexture;try{camera.targetTexture=target;RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=target});return Read(target,filename);}finally{camera.targetTexture=prior;target.Release();Destroy(target);}}
        private static long Difference(Texture2D a,Texture2D b){var aa=a.GetPixels32();var bb=b.GetPixels32();long delta=0;for(int i=0;i<aa.Length;i+=4)delta+=Math.Abs(aa[i].r-bb[i].r)+Math.Abs(aa[i].g-bb[i].g)+Math.Abs(aa[i].b-bb[i].b);return delta;}
        private Texture2D CaptureHDR(Camera camera){var target=new RenderTexture(640,360,24,RenderTextureFormat.ARGBHalf);target.Create();var previous=camera.targetTexture;var active=RenderTexture.active;try{camera.targetTexture=target;RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=target});RenderTexture.active=target;var pixels=new Texture2D(640,360,TextureFormat.RGBAFloat,false);pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();return pixels;}finally{camera.targetTexture=previous;RenderTexture.active=active;target.Release();Destroy(target);}}
        private static double HDRDifference(Texture2D a,Texture2D b){var aa=a.GetPixels();var bb=b.GetPixels();double delta=0;for(int i=0;i<aa.Length;i+=4)delta+=Math.Abs(aa[i].r-bb[i].r)+Math.Abs(aa[i].g-bb[i].g)+Math.Abs(aa[i].b-bb[i].b);return delta;}
        private void Inspect(Texture2D pixels,string label){var data=pixels.GetPixels32();Verify(label+" GPU has no error material",data.Count(p=>p.r>248&&p.b>248&&p.g<5)<data.Length*.01f);Verify(label+" GPU contains texture detail",data.Max(p=>p.r+p.g+p.b)-data.Min(p=>p.r+p.g+p.b)>8);}
        private static void Layer(GameObject go){foreach(var tr in go.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=31;}
        private static Renderer[] Body(CombatEntity entity){return entity.GetComponentsInChildren<Renderer>(true).Where(r=>!(r is ParticleSystemRenderer)&&r.sharedMaterials.Any(m=>m!=null&&m.HasProperty("_FireStrength")&&m.HasProperty("_DissolveStrength"))).ToArray();}
        private static void Frame(Camera camera,Renderer[] body){if(body.Length==0)return;var bounds=body[0].bounds;foreach(var r in body.Skip(1))bounds.Encapsulate(r.bounds);camera.orthographicSize=Mathf.Max(1,bounds.extents.y*1.4f,bounds.extents.x*.85f);camera.transform.position=bounds.center+new Vector3(0,bounds.extents.y*.15f,-Mathf.Max(8,bounds.size.magnitude));camera.transform.LookAt(bounds.center);}
        private Texture2D PassMask(Camera camera,Mesh mesh,Material material,int pass,Material probe,string filename){
            var depth=new RenderTexture(256,256,24,RenderTextureFormat.ARGB32);depth.Create();var mask=new RenderTexture(256,256,0,RenderTextureFormat.ARGB32);mask.Create();
            var cmd=new CommandBuffer{name="Original dissolve pass visibility"};
            try{
                // Unity converts the API's far depth (1) to the backend's
                // reversed-Z value. Passing 0 incorrectly clears to near depth.
                cmd.SetRenderTarget(depth);cmd.ClearRenderTarget(true,true,Color.black,1);
                cmd.SetViewProjectionMatrices(camera.worldToCameraMatrix,GL.GetGPUProjectionMatrix(camera.projectionMatrix,true));
                cmd.SetGlobalVector("_WorldSpaceCameraPos",camera.transform.position);cmd.SetGlobalVector("_LightDirection",Vector3.back);cmd.SetGlobalVector("_ShadowBias",Vector4.zero);
                cmd.DrawMesh(mesh,Matrix4x4.TRS(Vector3.zero,Quaternion.Euler(0,17,0),Vector3.one*4),material,0,pass);Graphics.ExecuteCommandBuffer(cmd);
                probe.SetTexture("_MZXDepthTexture",depth,RenderTextureSubElement.Depth);Graphics.Blit(depth,mask,probe);
                return Read(mask,filename);
            }finally{cmd.Release();depth.Release();mask.Release();Destroy(depth);Destroy(mask);}
        }
        private IEnumerator Start(){
            yield return null;yield return null;
            var run=FindObjectOfType<WorldRun>();var assets=Resources.Load<AdvancedRenderingVerificationAssets>("MZXAdvancedRenderingVerification");
            Verify("advanced rendering assets and world loaded",run!=null&&assets!=null);if(run==null||assets==null){Finish();yield break;}
            run.flow.Begin();run.ShowMap(false);Time.timeScale=1;run.round.player.GetComponent<CombatInput>().enabled=false;run.round.player.invulnerableUntil=999999;
            foreach(var enemy in FindObjectsOfType<ForestEnemy>())enemy.enabled=false;
            var cameraObject=new GameObject("AdvancedOffscreenCamera");var camera=cameraObject.AddComponent<Camera>();camera.enabled=false;camera.orthographic=true;camera.orthographicSize=2.4f;camera.transform.position=new Vector3(9000,2,-6);camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<31;camera.farClipPlane=100;
            camera.GetUniversalAdditionalCameraData().volumeLayerMask=0;camera.GetUniversalAdditionalCameraData().renderPostProcessing=false;
            var sphere=GameObject.CreatePrimitive(PrimitiveType.Sphere);Layer(sphere);sphere.transform.position=new Vector3(9000,2,0);sphere.transform.localScale=Vector3.one*4;var renderer=sphere.GetComponent<Renderer>();
            Verify("seven original galaxy materials included",assets.galaxies.Length==7);
            foreach(var source in assets.galaxies){
                var material=new Material(source);bool sky=material.shader.name.Contains("Skybox");
                Verify(source.name+" original stars are a cubemap",material.GetTexture("_StarsTexture") is Cubemap);
                Verify(source.name+" original cloud binding matches actual dependency",(material.GetFloat("_MZXCloudsBound")>.5f)==(material.GetTexture("_CloudsTexture")!=null));
                material.SetFloat("_MZXTimeOverride",1);material.SetFloat("_MZXTime",0);renderer.sharedMaterial=material;sphere.SetActive(!sky);camera.clearFlags=sky?CameraClearFlags.Skybox:CameraClearFlags.SolidColor;RenderSettings.skybox=material;
                var normal=Capture(camera,"advanced-galaxy-"+source.name);Inspect(normal,source.name);
                material.SetFloat("_MZXTime",12);var animated=Capture(camera);long animationDelta=Difference(normal,animated);Verify(source.name+" time rotates original cubemap pixels",animationDelta>500,"delta="+animationDelta);
                material.SetFloat("_FinalPower",0);var dark=Capture(camera);Verify(source.name+" original final power controls GPU pixels",Difference(normal,dark)>1000);
                Destroy(normal);Destroy(animated);Destroy(dark);Destroy(material);
            }
            sphere.SetActive(false);Destroy(sphere);camera.clearFlags=CameraClearFlags.SolidColor;
            // Compare actual depth writes for every pass, including ShadowCaster
            // which intentionally has ColorMask 0. A depth probe makes it visible.
            Verify("depth probe shader supported",assets.depthProbe!=null&&assets.depthProbe.isSupported);var probe=new Material(assets.depthProbe);
            var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);var mesh=quad.GetComponent<MeshFilter>().sharedMesh;quad.SetActive(false);
            camera.transform.SetPositionAndRotation(new Vector3(0,0,-6),Quaternion.identity);camera.orthographicSize=2.4f;
            foreach(var source in assets.entities){
                var material=new Material(source);material.SetFloat("_ZWrite",1);material.SetFloat("_Cull",0);material.SetFloat("_SrcBlend",1);material.SetFloat("_DstBlend",0);material.SetFloat("_CMOpacity",1);material.SetColor("_CMBaseColor",Color.white);material.SetTexture("_BaseMap",Texture2D.whiteTexture);material.DisableKeyword("_ALPHATEST_ON");
                foreach(float amount in new[]{0f,.5f,1f}){
                    material.SetFloat("_DissolveStrength",amount);Texture2D reference=null;int referenceCount=0;
                    foreach(string passName in new[]{"ForwardLit","ShadowCaster","DepthOnly","DepthNormals"}){
                        int pass=material.FindPass(passName);Verify(source.shader.name+" "+passName+" exists",pass>=0);if(pass<0)continue;
                        var mask=PassMask(camera,mesh,material,pass,probe,"advanced-dissolve-"+source.shader.name.Split('/').Last()+"-"+passName+"-"+amount.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture));int count=mask.GetPixels32().Count(p=>p.r>128);
                        Verify(source.shader.name+" "+passName+" visibility at "+amount,amount==1?count==0:amount==0?count>12000:count>5000&&count<22000,"covered="+count);
                        if(reference==null){reference=mask;referenceCount=count;}else{long difference=Difference(reference,mask);Verify(source.shader.name+" "+passName+" matches forward dissolve mask at "+amount,difference<20000&&Math.Abs(referenceCount-count)<120,"pixelDelta="+difference);Destroy(mask);}
                    }
                    if(reference!=null)Destroy(reference);
                }
                Destroy(material);
            }
            Destroy(quad);Destroy(probe);
            var effects=Resources.Load<OriginalRenderingVerificationAssets>("MZXRenderingVerification");
            var treantEffect=effects.effects.First(p=>p.name.Contains("Treant_PowerBomb"));
            var fx=Instantiate(treantEffect,new Vector3(9000,2,0),Quaternion.identity);Layer(fx);fx.SetActive(true);
            foreach(var ps in fx.GetComponentsInChildren<ParticleSystem>(true)){ps.gameObject.SetActive(true);ps.Simulate(.4f,false,true,true);ps.Pause(false);}
            var particleRenderers=fx.GetComponentsInChildren<ParticleSystemRenderer>(true);
            camera.transform.SetPositionAndRotation(new Vector3(9000,6,-7),Quaternion.LookRotation(new Vector3(0,-4,7)));camera.orthographicSize=3;
            foreach(string family in new[]{"Simple","Advanced","Depth"}){
                var chosen=particleRenderers.First(r=>r.sharedMaterial.shader.name.EndsWith("DissolveParticle"+family));
                foreach(var r in particleRenderers)r.enabled=r==chosen;
                if(chosen.GetComponent<ParticleSystem>().particleCount==0){var ps=chosen.GetComponent<ParticleSystem>();ps.Simulate(.08f,false,true,true);ps.Pause(false);}
                var custom=new List<Vector4>();chosen.GetComponent<ParticleSystem>().GetCustomParticleData(custom,ParticleSystemCustomData.Custom1);
                Verify(family+" source emitter supplies live custom vectors",custom.Count>0&&custom.Any(v=>v.sqrMagnitude>.01f),"particles="+custom.Count);
                var block=new MaterialPropertyBlock();chosen.GetPropertyBlock(block);block.SetFloat("_MZXUseCustom1",0);chosen.SetPropertyBlock(block);var constant=CaptureHDR(camera);
                block.SetFloat("_MZXUseCustom1",1);chosen.SetPropertyBlock(block);var dynamic=CaptureHDR(camera);var preview=Capture(camera,"advanced-particle-"+family);
                Verify(family+" original particle vectors change actual GPU effect",HDRDifference(constant,dynamic)>1,"HDR delta="+HDRDifference(constant,dynamic));Inspect(preview,family+" particle dynamics");Destroy(constant);Destroy(dynamic);Destroy(preview);
            }
            fx.SetActive(false);Destroy(fx);yield return null;
            Time.timeScale=3;
            var sourceObject=new GameObject("DeathVerificationSource");var attacker=sourceObject.AddComponent<CombatEntity>();attacker.faction=0;
            foreach(var definition in assets.forest.monsters){
                var go=Instantiate(definition.prefab);go.SetActive(false);go.name="DeathVerification_"+definition.id;var entity=go.GetComponent<CombatEntity>();var enemy=go.GetComponent<ForestEnemy>();enemy.enabled=false;go.GetComponent<PrototypeEnemy>().enabled=false;Layer(go);go.SetActive(true);entity.ResetEntity();entity.Relocate(new Vector3(9000,2,0),Quaternion.identity);yield return null;yield return null;
                var visual=entity.GetComponent<OriginalEntityRendering>();var body=Body(entity);var art=entity.visuals.art;Frame(camera,body);var alive=Capture(camera,"advanced-entity-"+definition.id+"-alive");
                Verify(definition.id+" has original body renderers",body.Length>0&&body.Any(r=>r.enabled));Verify(definition.id+" uses source death animation speed",art.deathSpeed>0);
                entity.Damage(1000000,attacker,pure:true);yield return null;
                if(art.deathBehavior==1){
                    Verify(definition.id+" death hides original body immediately",body.All(r=>!r.enabled));Verify(definition.id+" original detached death effect spawned",visual.DeathEffect!=null&&art.deathEffect!=null);
                    if(visual.DeathEffect!=null){Layer(visual.DeathEffect);yield return new WaitForSeconds(.08f);Verify(definition.id+" original death emitters contain live particles",visual.DeathEffect.GetComponentsInChildren<ParticleSystem>(true).Sum(p=>p.particleCount)>0);var death=Capture(camera,"advanced-entity-"+definition.id+"-death-fx");Inspect(death,definition.id+" death FX");Destroy(death);}
                }else if(art.deathBehavior==2){
                    Verify(definition.id+" source dissolve delay preserves model",visual.Dissolve==0&&body.Any(r=>r.enabled));yield return new WaitForSeconds(art.deathDelay+art.deathDuration*.5f);
                    Verify(definition.id+" source dissolve advances after delay",visual.Dissolve>.3f&&visual.Dissolve<.85f,"value="+visual.Dissolve);var middle=Capture(camera,"advanced-entity-"+definition.id+"-dissolve");Destroy(middle);
                    yield return new WaitForSeconds(art.deathDuration*.65f);yield return null;
                    Verify(definition.id+" dissolve reaches exact endpoint",visual.Dissolve==1);var ended=Capture(camera,"advanced-entity-"+definition.id+"-dissolved");Verify(definition.id+" completed dissolve removes actual body pixels",Difference(alive,ended)>500);Destroy(ended);
                }
                entity.ResetEntity();entity.Relocate(new Vector3(9000,2,0),Quaternion.identity);yield return null;yield return null;
                Verify(definition.id+" reset restores body visibility and dissolve",entity.IsAlive&&visual.Dissolve==0&&body.Any(r=>r.enabled)&&visual.DeathEffect==null);
                var block=new MaterialPropertyBlock();foreach(var r in body){r.GetPropertyBlock(block);Verify(definition.id+" reset shader block clears dissolve",block.GetFloat("_DissolveStrength")==0);}
                var reset=Capture(camera,"advanced-entity-"+definition.id+"-reset");Inspect(reset,definition.id+" reset");Destroy(reset);Destroy(alive);go.SetActive(false);Destroy(go);yield return null;
            }
            // Exercise the real ForestEnemy death callback, including the Boss
            // whose 1.5 + 2 second dissolve previously exceeded the 3s lifetime.
            var bossDefinition=assets.forest.monsters.First(m=>m.kind==ForestMonsterKind.BossDemon);var bossObject=Instantiate(bossDefinition.prefab);bossObject.SetActive(false);var bossEnemy=bossObject.GetComponent<ForestEnemy>();bossEnemy.definition=bossDefinition;bossEnemy.target=null;bossObject.GetComponent<PrototypeEnemy>().enabled=false;bossObject.SetActive(true);yield return null;
            var bossEntity=bossObject.GetComponent<CombatEntity>();bossEntity.ResetEntity();bossEntity.Damage(1000000,attacker,pure:true);yield return new WaitForSeconds(3.2f);
            Verify("real boss death callback retains model through original dissolve",bossObject!=null&&bossEntity.GetComponent<OriginalEntityRendering>().Dissolve<1);
            yield return new WaitForSeconds(.7f);Verify("real boss death callback cleans up after dissolve completes",bossObject==null);
            Destroy(sourceObject);Destroy(cameraObject);Time.timeScale=1;
            var hostile=new GameObject("HeroDeathVerificationSource").AddComponent<CombatEntity>();hostile.faction=1;run.round.player.invulnerableUntil=0;run.round.player.Damage(1000000,hostile,pure:true);
            Verify("real player lethal damage enters death flow",!run.round.player.IsAlive);run.flow.Begin();yield return null;yield return null;
            Verify("restart restores actual player and shader dissolve",run.round.player.IsAlive&&run.round.player.GetComponent<OriginalEntityRendering>().Dissolve==0&&Body(run.round.player).Any(r=>r.enabled));Destroy(hostile.gameObject);
            Verify("advanced rendering verification remains muted",AudioListener.volume==0);Finish();
        }
    }
}
