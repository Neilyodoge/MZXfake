using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MZXFake.Rendering
{
    public sealed class UIRenderingSmokeRunner : MonoBehaviour
    {
        [Serializable] private sealed class Check { public string name, details; public bool passed; }
        [Serializable] private sealed class Report { public bool passed; public string utc, device; public Check[] checks; public string[] runtimeErrors; }
        private readonly List<Check> checks = new List<Check>();
        private readonly List<string> errors = new List<string>();
        private string output, directory;
        private OriginalUIVerificationAssets assets;
        private Camera view;
        private Canvas canvas;
        private RawImage graphic;
        private RenderTexture target;
        private float start;
        private bool finished;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Environment.GetCommandLineArgs().Contains("--mzx-ui-render-test"))
                new GameObject("SilentUIRenderingVerification").AddComponent<UIRenderingSmokeRunner>();
        }
        private void Awake()
        {
            var args = Environment.GetCommandLineArgs(); int i = Array.IndexOf(args,"--mzx-report");
            output = i >= 0 ? args[i+1] : Path.GetFullPath("Research/ui-rendering-test-report.json");
            directory = Path.GetDirectoryName(output); Directory.CreateDirectory(directory);
            AudioListener.volume = 0; Application.runInBackground = true; Application.targetFrameRate = 120;
            start = Time.realtimeSinceStartup; Application.logMessageReceived += Log;
        }
        private void Log(string text, string stack, LogType type)
        { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(text+" | "+stack); }
        private void Verify(string name, bool passed, string details = "")
        { checks.Add(new Check {name=name,passed=passed,details=details}); Save(output+".progress.json"); }
        private void Save(string path)
        { File.WriteAllText(path,JsonUtility.ToJson(new Report {passed=checks.All(c=>c.passed)&&errors.Count==0,utc=DateTime.UtcNow.ToString("o"),device=SystemInfo.graphicsDeviceName,checks=checks.ToArray(),runtimeErrors=errors.ToArray()},true)); }
        private void Finish()
        {
            if(finished)return;finished=true;Save(output);Application.logMessageReceived-=Log;
            target?.Release();Application.Quit(checks.All(c=>c.passed)&&errors.Count==0?0:1);
        }
        private void Update()
        { if(!finished&&Time.realtimeSinceStartup-start>150){Verify("UI verification finished before watchdog",false);Finish();} }
        private Texture2D Capture(string name = null)
        {
            Canvas.ForceUpdateCanvases();
            RenderPipeline.SubmitRenderRequest(view,new UniversalRenderPipeline.SingleCameraRequest {destination=target});
            var previous=RenderTexture.active;RenderTexture.active=target;
            var image=new Texture2D(target.width,target.height,TextureFormat.RGBAFloat,false,true);
            image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();RenderTexture.active=previous;
            if(name!=null){var png=new Texture2D(target.width,target.height,TextureFormat.RGBA32,false);png.SetPixels(image.GetPixels());png.Apply();File.WriteAllBytes(Path.Combine(directory,name+".png"),png.EncodeToPNG());Destroy(png);}
            return image;
        }
        private static float Difference(Texture2D a,Texture2D b)
        {
            var first=a.GetPixels();var second=b.GetPixels();double sum=0;
            for(int i=0;i<first.Length;i++)sum+=Math.Abs(first[i].r-second[i].r)+Math.Abs(first[i].g-second[i].g)+Math.Abs(first[i].b-second[i].b);
            return (float)(sum/first.Length);
        }
        private IEnumerator Start()
        {
            yield return null;yield return null;
            assets=Resources.Load<OriginalUIVerificationAssets>("MZXUIRenderingVerification");
            Verify("original UI rendering catalogue available",assets!=null&&assets.materials.Length>20&&assets.sprite!=null);
            if(assets==null||assets.sprite==null){Finish();yield break;}
            var hud=FindObjectOfType<MZXFake.UI.OriginalCombatHud>();
            hud.round.worldRun.flow.Begin();hud.round.worldRun.ShowMap(false);yield return null;yield return null;
            var boundTicks=hud.GetComponentsInChildren<OriginalHealthTicks>(true).Where(t=>t.isActiveAndEnabled&&t.Entity==hud.player).ToArray();
            Verify("original HUD health ticks bound to actual player",boundTicks.Length>0&&boundTicks.All(t=>t.MaterialInstance!=null));
            if(boundTicks.Length>0)
            {
                float prior=hud.player.maxHealth;hud.player.maxHealth=750;yield return null;yield return null;
                Verify("actual player maximum health updates HUD tick spacing",boundTicks.All(t=>Mathf.Abs(t.MaterialInstance.GetFloat("_MaxValue")-750)<.01f));
                Verify("health tick materials isolated between widgets",boundTicks.Select(t=>t.MaterialInstance).Distinct().Count()==boundTicks.Length);
                hud.player.maxHealth=prior;yield return null;
            }
            foreach(var existing in FindObjectsOfType<Canvas>())existing.enabled=false;
            target=new RenderTexture(640,360,24,RenderTextureFormat.ARGBHalf);target.Create();
            view=new GameObject("OffscreenUICamera").AddComponent<Camera>();view.enabled=false;view.cullingMask=1<<31;
            view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=new Color(.02f,.03f,.045f,0);view.targetTexture=target;
            view.GetUniversalAdditionalCameraData().renderPostProcessing=false;view.GetUniversalAdditionalCameraData().volumeLayerMask=0;
            canvas=new GameObject("OffscreenUICanvas",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();canvas.gameObject.layer=31;
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=view;canvas.planeDistance=1;
            graphic=new GameObject("OriginalMaterialPreview",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();graphic.gameObject.layer=31;
            graphic.rectTransform.SetParent(canvas.transform,false);graphic.rectTransform.sizeDelta=new Vector2(480,220);
            graphic.raycastTarget=false;graphic.gameObject.AddComponent<OriginalUIAtlasBounds>();
            int index=0;
            foreach(var original in assets.materials)
            {
                var sample=new Material(original);graphic.material=sample;
                UseOriginalGraphic(original);
                sample.SetFloat("_MZXUITestTime",0);
                yield return null;
                using(var image=new ImageHandle(Capture(index<12?"render-ui-material-"+index:null)))
                {
                    var pixels=image.value.GetPixels();
                    Verify(original.name+" UI shader works on player GPU",original.shader.isSupported&&pixels.Count(c=>c.r>.95f&&c.b>.95f&&c.g<.005f)<pixels.Length*.01f,original.shader.name);
                    Verify(original.name+" UI output remains finite",pixels.All(c=>!float.IsNaN(c.r)&&!float.IsInfinity(c.r)&&!float.IsNaN(c.a)));
                }
                Destroy(sample);index++;
            }
            foreach(var original in assets.materials.Where(m=>m.shader.name=="UI/Effect"||m.HasProperty("_MZXUI_DISTORT")&&m.GetFloat("_MZXUI_DISTORT")>.5f).Take(12))
            {
                var sample=new Material(original);graphic.material=sample;UseOriginalGraphic(original);
                sample.SetFloat("_MZXUITestTime",0);yield return null;var first=Capture();
                sample.SetFloat("_MZXUITestTime",3.13f);yield return null;var second=Capture();
                float difference=Difference(first,second);
                Verify(original.name+" original UI animation changes pixels",difference>.00001f,"mean RGB difference="+difference);
                Destroy(first);Destroy(second);Destroy(sample);
            }
            var ticks=assets.materials.FirstOrDefault(m=>m.shader.name=="UI/TickedBar");
            if(ticks!=null)
            {
                var sample=new Material(ticks);graphic.material=sample;UseOriginalGraphic(ticks);
                sample.SetFloat("_MaxValue",1500);yield return null;var first=Capture("render-ui-health-ticks");
                sample.SetFloat("_MaxValue",250);yield return null;var second=Capture();
                Verify("original health tick spacing follows maximum health",Difference(first,second)>.00001f);
                Destroy(first);Destroy(second);Destroy(sample);
            }
            // Exercise the stencil path with an actual Mask; this canvas exists only in the verifier.
            var maskObject=new GameObject("OriginalStencilMask",typeof(RectTransform),typeof(Image),typeof(Mask));maskObject.layer=31;
            maskObject.transform.SetParent(canvas.transform,false);maskObject.GetComponent<RectTransform>().sizeDelta=new Vector2(140,100);
            maskObject.GetComponent<Image>().sprite=assets.sprite;maskObject.GetComponent<Mask>().showMaskGraphic=false;
            var material=assets.materials.First(m=>m.HasProperty("_MZXUI_GLOW"));var masked=new Material(material);
            foreach(var property in new[]{"GLOW","DISTORT","FADE","ALPHAROUND","ALPHACUTOFF","CLIPPING","OVERLAY","OVERLAYMULT","ZOOMUV"})masked.SetFloat("_MZXUI_"+property,0);
            masked.SetFloat("_Alpha",1);graphic.material=masked;graphic.texture=assets.sprite.texture;graphic.rectTransform.SetParent(maskObject.transform,false);graphic.rectTransform.sizeDelta=new Vector2(480,220);
            yield return null;
            using(var image=new ImageHandle(Capture("render-ui-stencil-mask")))
            {
                var pixels=image.value.GetPixels();int outside=0,inside=0;
                for(int y=0;y<360;y++)for(int x=0;x<640;x++){var c=pixels[y*640+x];if(Math.Abs(x-320)>75||Math.Abs(y-180)>55){if(c.a>.02f)outside++;}else if(c.a>.02f)inside++;}
                Verify("original UI stencil prevents drawing outside mask",outside==0,"outside="+outside);
                Verify("original UI stencil retains content inside mask",inside>0,"inside="+inside);
            }
            Destroy(masked);Finish();
        }
        private void UseOriginalGraphic(Material original)
        {
            int index=Array.IndexOf(assets.materials,original);
            var sprite=assets.sprites!=null&&index>=0&&index<assets.sprites.Length?assets.sprites[index]:assets.sprite;
            var texture=original.GetTexture("_MainTex");
            graphic.texture=texture!=null?texture:sprite.texture;
            if(texture==null){var uv=UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);graphic.uvRect=new Rect(uv.x,uv.y,uv.z-uv.x,uv.w-uv.y);}
            else graphic.uvRect=new Rect(0,0,1,1);
            graphic.SetMaterialDirty();
        }
        private sealed class ImageHandle : IDisposable
        {
            public readonly Texture2D value; public ImageHandle(Texture2D value){this.value=value;}
            public void Dispose(){UnityEngine.Object.Destroy(value);}
        }
    }
}
