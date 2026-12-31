using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MZX.Native.Validation
{
    // Enabled only for explicit hidden acceptance runs; normal game startup is untouched.
    public sealed partial class NativeFullGameSmokeProbe : MonoBehaviour
    {
        [Serializable] class Snapshot { public float seconds; public string[] scenes; public int activeObjects; public string[] buttons; public string screenshot; public string uiState; public string[] cameras; public bool batchMode; }
        [Serializable] class Report { public string started,finished; public bool completed,animationGuidChecked,animationGuidPassed,animationLinkIdPassed,introSkipped,titleObserved; public Snapshot[] snapshots; public string[] errors; }
        readonly List<Snapshot> snapshots=new List<Snapshot>();
        readonly List<string> errors=new List<string>();
        string output,started;
        bool animationGuidChecked,animationGuidPassed,animationLinkIdPassed,introSkipped,titleObserved;
        AssetBundle renderDiagnosticBundle;
        void LateUpdate() { AudioListener.volume=0; AudioListener.pause=true; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void StartExplicitProbe()
        {
            var args=Environment.GetCommandLineArgs();
            var index=Array.IndexOf(args,"--mzx-native-smoke-report");
            if(index<0||index+1>=args.Length)return;
            AudioListener.volume=0;
            Application.runInBackground=true;
            var host=new GameObject("MZX Explicit Native Smoke Probe");
            DontDestroyOnLoad(host);
            var probe=host.AddComponent<NativeFullGameSmokeProbe>();
            probe.output=Path.GetFullPath(args[index+1]);probe.started=DateTime.UtcNow.ToString("o");
            Application.logMessageReceived+=probe.RecordLog;
            var renderIndex=Array.IndexOf(args,"--mzx-native-render-patch");
            if(renderIndex>=0&&renderIndex+1<args.Length){
                probe.renderDiagnosticBundle=AssetBundle.LoadFromFile(Path.GetFullPath(args[renderIndex+1]));
                if(probe.renderDiagnosticBundle==null)throw new InvalidOperationException("Explicit render diagnostic bundle did not load.");
                Debug.Log("[MZX render diagnostic] bundle assets: "+string.Join(", ",probe.renderDiagnosticBundle.GetAllAssetNames()));
                foreach(var shader in probe.renderDiagnosticBundle.LoadAllAssets<Shader>()){
                    shader.hideFlags|=HideFlags.DontUnloadUnusedAsset;
                    Debug.Log("[MZX render diagnostic] retained shader: "+shader.name+"; lookup="+(Shader.Find(shader.name)!=null));
                }
            }
            probe.StartCoroutine(probe.Observe());
        }
        void RecordLog(string message,string stack,LogType type)
        {
            if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){
                var value=message+"\n"+stack;
                if(!errors.Contains(value)&&errors.Count<100){errors.Add(value);Save(false);}
            }
        }
        static string HierarchyPath(Transform transform)
        {
            string path=transform.name;
            while(transform.parent!=null){transform=transform.parent;path=transform.name+"/"+path;}
            return path;
        }
        void Capture()
        {
            AudioListener.volume=0;
            var active=Resources.FindObjectsOfTypeAll<GameObject>().Where(g=>g.scene.IsValid()&&g.activeInHierarchy).ToArray();
            var buttons=new List<string>();
            foreach(var go in active)
                foreach(var component in go.GetComponents<Component>())
                    if(component!=null&&component.GetType().FullName=="UnityEngine.UI.Button")buttons.Add(HierarchyPath(go.transform));
            var scenes=new List<string>();
            for(int i=0;i<SceneManager.sceneCount;i++)scenes.Add(SceneManager.GetSceneAt(i).name);
            var screenshot=Path.Combine(Path.GetDirectoryName(output),Path.GetFileNameWithoutExtension(output)+"-frame-"+snapshots.Count+".png");
            ScreenCapture.CaptureScreenshot(screenshot);
            var uiType=Type.GetType("UIManager, Dew.Core");
            var ui=uiType==null?null:Resources.FindObjectsOfTypeAll(uiType).OfType<Component>().FirstOrDefault(c=>c.gameObject.scene.IsValid());
            var uiState=ui==null?"unavailable":Convert.ToString(uiType.GetProperty("state").GetValue(ui));
            var cameras=Camera.allCameras.Select(c=>HierarchyPath(c.transform)+" enabled="+c.enabled+" depth="+c.depth+" mask="+c.cullingMask+" target="+(c.targetTexture==null?"screen":c.targetTexture.name)).ToArray();
            snapshots.Add(new Snapshot{seconds=Time.realtimeSinceStartup,scenes=scenes.ToArray(),activeObjects=active.Length,buttons=buttons.ToArray(),screenshot=screenshot,uiState=uiState,cameras=cameras,batchMode=Application.isBatchMode});
            CaptureTextDiagnostics();
            Save(false);
        }
        IEnumerator Observe()
        {
            Save(false);
            foreach(var seconds in new[]{2f,8f,15f,20f,20f,20f}){
                yield return new WaitForSecondsRealtime(seconds);Capture();
                if(!animationGuidChecked&&Time.realtimeSinceStartup>=8f)CheckAnimationGuid();
                if(!introSkipped&&snapshots.Last().scenes.Contains("Intro"))SkipIntroForAcceptance();
            }
            if(!titleObserved)errors.Add("Acceptance did not reach the original Title scene within the observation window.");
            Save(true);
            Application.logMessageReceived-=RecordLog;
            Application.Quit(errors.Count==0&&animationGuidPassed&&animationLinkIdPassed&&titleObserved?0:1);
        }
        void SkipIntroForAcceptance()
        {
            try {
                var type=Type.GetType("Intro_VideoIntroController, MZX.OriginalApp",true);
                var controller=Resources.FindObjectsOfTypeAll(type).OfType<Component>().FirstOrDefault(c=>c.gameObject.scene.IsValid()&&c.gameObject.activeInHierarchy);
                if(controller==null)return;
                type.GetMethod("Skip").Invoke(controller,null);introSkipped=true;
            }catch(Exception error){errors.Add("Explicit acceptance intro skip: "+(error.InnerException??error));introSkipped=true;}
        }
        void CheckAnimationGuid()
        {
            animationGuidChecked=true;object handle=null;
            try{
                const string expected="9da4523dddcebfb458827cded68d4454";
                var loader=Type.GetType("MZX.Native.NativeAssetLoader, MZX.Native.Resources",true);
                var method=loader.GetMethods().Single(m=>m.Name=="LoadAssetAsync"&&m.IsGenericMethodDefinition).MakeGenericMethod(typeof(AnimationClip));
                handle=method.Invoke(null,new object[]{expected});
                var clip=(AnimationClip)handle.GetType().GetMethod("WaitForCompletion").Invoke(handle,null);
                if(clip==null)throw new InvalidOperationException("Native animation asset failed to load from the rebuilt bundle.");
                var resources=Type.GetType("DewResources, Dew.Core",true);
                var arguments=new object[]{clip,null};
                var resolved=(bool)resources.GetMethod("TryGetGuidOfAsset").Invoke(null,arguments);
                animationGuidPassed=resolved&&Convert.ToString(arguments[1])==expected;
                if(!animationGuidPassed)throw new InvalidOperationException("Loaded native animation did not resolve back to its original resource GUID.");
                var linkId=resources.GetMethod("GetLinkId").Invoke(null,new object[]{clip});
                animationLinkIdPassed=Convert.ToString(linkId)==expected;
                if(!animationLinkIdPassed)throw new InvalidOperationException("Loaded native animation GUID link did not resolve through original GUID-only serialization.");
            }catch(Exception error){errors.Add("Animation GUID roundtrip: "+(error.InnerException??error));}
            finally{
                if(handle!=null){
                    try{
                        var addressables=Type.GetType("UnityEngine.AddressableAssets.Addressables, Unity.Addressables",true);
                        var release=addressables.GetMethods().Single(m=>m.Name=="Release"&&m.IsGenericMethodDefinition&&m.GetParameters().Length==1&&m.GetParameters()[0].ParameterType.IsGenericType);
                        release.MakeGenericMethod(typeof(AnimationClip)).Invoke(null,new[]{handle});
                    }catch(Exception error){errors.Add("Animation handle release: "+(error.InnerException??error));}
                }
            }
            Save(false);
        }
        void Save(bool complete)
        {
            if(string.IsNullOrEmpty(output))return;
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            titleObserved|=snapshots.Any(s=>s.scenes.Contains("Title"));
            var json=JsonUtility.ToJson(new Report{started=started,finished=complete?DateTime.UtcNow.ToString("o"):"",completed=complete,animationGuidChecked=animationGuidChecked,animationGuidPassed=animationGuidPassed,animationLinkIdPassed=animationLinkIdPassed,introSkipped=introSkipped,titleObserved=titleObserved,snapshots=snapshots.ToArray(),errors=errors.ToArray()},true);
            var pending=output+".tmp";File.WriteAllText(pending,json);
            if(File.Exists(output))File.Replace(pending,output,null);else File.Move(pending,output);
        }
    }
}

