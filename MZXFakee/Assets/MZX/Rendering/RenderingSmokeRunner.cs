using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using MZXFake.World;
using MZXFake.Combat;

namespace MZXFake.Rendering
{
    public sealed class RenderingSmokeRunner : MonoBehaviour
    {
        [Serializable] private sealed class Check { public string name, details; public bool passed; }
        [Serializable] private sealed class Report { public bool passed; public string utc,device;public Check[] checks;public string[] runtimeErrors; }
        private readonly List<Check> checks=new List<Check>();
        private readonly List<string> errors=new List<string>();
        private string output, directory;
        private float start;
        private bool finished;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        { if(Environment.GetCommandLineArgs().Contains("--mzx-render-test"))new GameObject("SilentRenderingVerification").AddComponent<RenderingSmokeRunner>(); }
        private void Awake()
        {
            var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"--mzx-report");output=i>=0?args[i+1]:Path.GetFullPath("Research/rendering-test-report.json");directory=Path.GetDirectoryName(output);Directory.CreateDirectory(directory);
            AudioListener.volume=0;Application.runInBackground=true;Application.targetFrameRate=120;start=Time.realtimeSinceStartup;
            Application.logMessageReceived+=Log;
        }
        private void Log(string text,string stack,LogType type)
        { if(type==LogType.Error || type==LogType.Exception || type==LogType.Assert)errors.Add(text+" | "+stack); }
        private void Verify(string name,bool passed,string details="")
        { checks.Add(new Check{name=name,passed=passed,details=details});Save(output+".progress.json"); }
        private void Save(string path)
        { File.WriteAllText(path,JsonUtility.ToJson(new Report{utc=DateTime.UtcNow.ToString("o"),device=SystemInfo.graphicsDeviceName,passed=checks.All(c=>c.passed)&&errors.Count==0,checks=checks.ToArray(),runtimeErrors=errors.ToArray()},true)); }
        private void Finish()
        { if(finished)return;finished=true;Save(output);Application.logMessageReceived-=Log;Time.timeScale=1;Application.Quit(checks.All(c=>c.passed)&&errors.Count==0?0:1); }
        private void Update()
        { if(!finished && Time.realtimeSinceStartup-start>150){Verify("render verification completed within watchdog",false);Finish();} }
        private Texture2D Capture(Camera camera,string filename,int width=1280,int height=720)
        {
            var target=new RenderTexture(width,height,24,RenderTextureFormat.ARGBHalf);target.Create();
            var active=RenderTexture.active;var prior=camera.targetTexture;Texture2D pixels=null;
            try
            {
                camera.targetTexture=target;RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest{destination=target});
                RenderTexture.active=target;pixels=new Texture2D(width,height,TextureFormat.RGBA32,false);pixels.ReadPixels(new Rect(0,0,width,height),0,0);pixels.Apply();
                if(filename!=null)File.WriteAllBytes(Path.Combine(directory,filename+".png"),pixels.EncodeToPNG());
                return pixels;
            }
            catch(Exception e){if(pixels!=null)Destroy(pixels);Verify("offscreen render "+filename,false,e.ToString());return null;}
            finally{camera.targetTexture=prior;RenderTexture.active=active;target.Release();Destroy(target);}
        }
        private void Inspect(Texture2D image,string name)
        {
            if(image==null)return;
            var colors=image.GetPixels32();int pink=colors.Count(c=>c.r>248&&c.b>248&&c.g<5);
            float min=1,max=0;foreach(var c in colors){float l=(c.r+c.g+c.b)/(3f*255);min=Mathf.Min(l,min);max=Mathf.Max(l,max);}
            Verify(name+" GPU image has no error-material coverage",pink<colors.Length*.015f,"pink="+pink+" pixels="+colors.Length);
            Verify(name+" GPU image has scene detail",max-min>(name.Contains("Room_Forest_")?.07f:.002f),"range="+(max-min));
            if(name.Contains("Room_Forest_"))Verify(name+" forest is not covered by clipped white",colors.Count(c=>c.r>248&&c.g>248&&c.b>248)<colors.Length*.45f);
        }
        private IEnumerator Start()
        {
            yield return null;yield return null;
            var run=FindObjectOfType<WorldRun>();Verify("world rendering test booted",run!=null);
            if(run==null){Finish();yield break;}
            run.flow.Begin();run.ShowMap(false);Time.timeScale=1;run.round.player.GetComponent<CombatInput>().enabled=false;run.round.player.invulnerableUntil=999999;
            var camera=Camera.main;var pipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Verify("HDR scene, depth and opaque texture enabled",pipeline!=null&&pipeline.supportsHDR&&pipeline.supportsCameraDepthTexture&&pipeline.supportsCameraOpaqueTexture);
            Verify("camera post processing and depth enabled",camera.allowHDR&&camera.GetUniversalAdditionalCameraData().renderPostProcessing&&camera.GetUniversalAdditionalCameraData().requiresDepthTexture);
            var assets=Resources.Load<OriginalRenderingVerificationAssets>("MZXRenderingVerification");Verify("original material verification catalogue loaded",assets!=null&&assets.materials.Length>=40);
            if(assets==null){Finish();yield break;}
            foreach(var original in assets.materials)Verify(original.name+" shader supported on player GPU",original.shader!=null&&original.shader.isSupported,original.shader?.name??"missing");
            foreach(var room in run.catalog.rooms)
            {
                var component=room.environment.GetComponent<OriginalRoomRendering>();
                Verify(room.id+" original environment data bound",component!=null&&component.day!=null&&component.night!=null&&component.suns.Length>0&&component.suns.All(s=>s.root!=null&&s.lights.All(l=>l.light!=null&&l.volume!=null)));
                Verify(room.id+" original day/night material sources bound",component!=null&&component.materials.Length==3&&component.materials.All(m=>m.day!=null&&m.night!=null));
            }
            foreach(var enemy in FindObjectsOfType<MZXFake.Gameplay.ForestEnemy>())enemy.enabled=false;
            var current=run.CurrentEnvironment;if(current!=null)current.SetActive(false);
            var canvases=FindObjectsOfType<Canvas>();foreach(var canvas in canvases)canvas.enabled=false;
            foreach(var room in run.catalog.rooms.Where(r=>r.id=="Room_Forest_Start_0"||r.id=="Room_Forest_Combat_0"||r.id=="Room_Forest_Shop_0"||r.id=="Room_Forest_Boss_0"))
            {
                var environment=Instantiate(room.environment);var rendering=environment.GetComponent<OriginalRoomRendering>();
                run.round.player.Relocate(room.heroSpawn,room.heroRotation);camera.GetComponent<PrototypeCamera>().offset=new Vector3(0,13,-9);camera.GetComponent<PrototypeCamera>().ResetFollow();
                yield return null;yield return null;
                Verify(room.id+" runtime material instances isolated",rendering.materials.All(m=>m.instance!=null&&m.instance!=m.day&&m.instance!=m.night));
                rendering.SetDay(true,true);yield return null;
                var day=Capture(camera,"render-"+room.id+"-day");Inspect(day,room.id+" day");
                rendering.SetDay(false,true);yield return null;
                var night=Capture(camera,"render-"+room.id+"-night");Inspect(night,room.id+" night");
                if(day!=null&&night!=null)
                {
                    var a=day.GetPixels32();var b=night.GetPixels32();long difference=0;for(int p=0;p<a.Length;p+=8)difference+=Math.Abs(a[p].r-b[p].r)+Math.Abs(a[p].g-b[p].g)+Math.Abs(a[p].b-b[p].b);
                    Verify(room.id+" day/night changes rendered lighting",difference>5000,"difference="+difference);
                }
                if(day!=null)Destroy(day);if(night!=null)Destroy(night);
                environment.SetActive(false);Destroy(environment);yield return null;
            }
            var testCameraObject=new GameObject("OffscreenEffectCamera");var testCamera=testCameraObject.AddComponent<Camera>();testCamera.enabled=false;testCamera.orthographic=true;testCamera.orthographicSize=2.4f;testCamera.transform.position=new Vector3(9000,2,-6);testCamera.clearFlags=CameraClearFlags.SolidColor;testCamera.backgroundColor=new Color(.04f,.05f,.08f);testCamera.cullingMask=1<<31;testCamera.farClipPlane=60;
            testCamera.GetUniversalAdditionalCameraData().volumeLayerMask=0;testCamera.GetUniversalAdditionalCameraData().renderPostProcessing=false;
            var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);quad.layer=31;quad.transform.position=new Vector3(9000,2,0);quad.transform.localScale=Vector3.one*4;var quadRenderer=quad.GetComponent<Renderer>();
            int index=0;
            foreach(var material in assets.materials.Where(m=>m.shader.name.Contains("Telegraph")||m.shader.name.Contains("Particle")||m.shader.name.Contains("Shader Graphs_")||m.shader.name.Contains("IntegradedEffect")||m.shader.name.Contains("UberFX")||m.HasProperty("_WaterClearness")))
            {
                quadRenderer.sharedMaterial=material;yield return null;
                var image=Capture(testCamera,index<12?"render-fx-material-"+index:null,320,180);
                if(image!=null){var colors=image.GetPixels32();if(material.shader.name.Contains("Telegraph"))Verify("original telegraph shader draws visible pixels on GPU",colors.Count(c=>c.r+c.g+c.b>30)>10);Verify(material.name+" real GPU material draws without error shader",colors.Count(c=>c.r>248&&c.b>248&&c.g<5)<colors.Length*.05f,material.shader.name);Destroy(image);}index++;
            }
            quad.SetActive(false);Destroy(quad);index=0;
            var originalSky=assets.materials.FirstOrDefault(m=>m.shader.name=="Quibli/Skybox");
            Verify("original gradient sky texture bound",originalSky!=null&&originalSky.GetTexture("_Gradient")!=null);
            if(originalSky!=null){
                var sky=new Material(originalSky);RenderSettings.skybox=sky;testCamera.clearFlags=CameraClearFlags.Skybox;
                var normalSky=Capture(testCamera,"render-original-sky",640,360);sky.SetFloat("_Intensity",0);var darkSky=Capture(testCamera,null,640,360);
                if(normalSky!=null&&darkSky!=null){
                    var first=normalSky.GetPixels32();var second=darkSky.GetPixels32();long delta=0;
                    for(int p=0;p<first.Length;p+=8)delta+=Math.Abs(first[p].r-second[p].r)+Math.Abs(first[p].g-second[p].g)+Math.Abs(first[p].b-second[p].b);
                    Verify("original sky intensity changes actual skybox pixels",delta>5000,"difference="+delta);Inspect(normalSky,"original sky");
                }
                if(normalSky!=null)Destroy(normalSky);if(darkSky!=null)Destroy(darkSky);Destroy(sky);testCamera.clearFlags=CameraClearFlags.SolidColor;
            }
            testCamera.transform.position=new Vector3(9000,8,-7);testCamera.transform.rotation=Quaternion.LookRotation(new Vector3(9000,2,0)-testCamera.transform.position);
            foreach(var prefab in assets.effects)
            {
                var effect=Instantiate(prefab,new Vector3(9000,2,0),Quaternion.identity);effect.SetActive(true);
                foreach(var transform in effect.GetComponentsInChildren<Transform>(true))transform.gameObject.layer=31;
                foreach(var behaviour in effect.GetComponentsInChildren<MonoBehaviour>(true))if(!(behaviour is OriginalParticleStreams))behaviour.enabled=false;
                foreach(var particle in effect.GetComponentsInChildren<ParticleSystem>())
                {
                    particle.Simulate(.08f,false,true,true);
                    // Charge smoke emits by travelled distance; preview a 1.5 metre charge sample.
                    if(particle.emission.rateOverDistance.constantMax>0)particle.Emit(Mathf.CeilToInt(particle.emission.rateOverDistance.constantMax*1.5f));
                    particle.Pause(false);
                }
                Verify(prefab.name+" original emitters contain live particles",effect.GetComponentsInChildren<ParticleSystem>().Sum(p=>p.particleCount)>0);
                var image=Capture(testCamera,"render-original-effect-"+index,640,360);if(image!=null){Inspect(image,prefab.name);Destroy(image);}
                effect.SetActive(false);Destroy(effect);yield return null;index++;
            }
            Destroy(testCameraObject);foreach(var canvas in canvases)if(canvas!=null)canvas.enabled=true;if(current!=null)current.SetActive(true);
            Verify("silent verification remains muted",AudioListener.volume==0);Finish();
        }
    }
}
