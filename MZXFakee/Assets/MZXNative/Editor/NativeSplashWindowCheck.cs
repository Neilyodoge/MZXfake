using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
namespace MZX.Native.EditorPort {
 public static class NativeSplashWindowCheck {
  static bool Control => System.Environment.GetCommandLineArgs().Contains("-mzxControl");
  static string Target => Control ? "Assets/MZXNative/Diagnostics/SplashEntryControl.unity" : "Assets/MZXNative/Scenes/Splash.unity";
  static double start, next;
  static int draws, ticks;
  static void Builtin(Camera cam){draws++;}
  static void Draw(ScriptableRenderContext context, Camera[] cameras){draws++;}
  public static void Run(){
   if(Application.isBatchMode) throw new System.Exception("Requires a windowed Editor");
   if(Control){if(SceneManager.GetActiveScene().path!=Target)UnityEditor.SceneManagement.EditorSceneManager.OpenScene(Target);}else NativeSceneSwitchCheck.OpenEntry();
   start=EditorApplication.timeSinceStartup;
   Debug.Log("[SplashWindow] start api="+SystemInfo.graphicsDeviceType);
   Camera.onPostRender+=Builtin; RenderPipelineManager.endFrameRendering+=Draw;
   EditorApplication.update+=Update;
  }
  static void EditorSceneManagerSafeReopen(){
   if(!System.Environment.GetCommandLineArgs().Contains("-mzxReopen"))return;
   UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
   if(!AssetDatabase.OpenAsset(AssetDatabase.LoadAssetAtPath<SceneAsset>(Target)))throw new System.Exception("Splash reopen failed");
   EditorUtility.UnloadUnusedAssetsImmediate();
  }
  static void Update(){
   var now=EditorApplication.timeSinceStartup;
   if(now<next)return; next=now+.15;
   foreach(var w in Resources.FindObjectsOfTypeAll<EditorWindow>().Where(w=>w is SceneView || w.GetType().Name=="GameView"))w.Repaint();
   EditorApplication.QueuePlayerLoopUpdate(); ticks++;
   if(ticks==140 && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-mzxReopen")>=0){
    // Select a different empty scene first: opening an already active scene can be a no-op.
    if(SceneManager.GetActiveScene().isDirty)throw new System.InvalidOperationException("Dirty scene, cannot switch in automated check");
    EditorSceneManagerSafeReopen();
    Debug.Log("[SplashWindow] reopened via AssetDatabase.OpenAsset");
   }
   if(ticks%100==0)Debug.Log("[SplashWindow] seconds="+(int)(now-start)+" renders="+draws);
   if(now-start<120)return;
   bool ok=SystemInfo.graphicsDeviceType==GraphicsDeviceType.Direct3D11 && draws>=30 && SceneManager.GetActiveScene().path==Target;
   Debug.Log("[SplashWindow] completed ok="+ok+" renders="+draws+" ticks="+ticks);
   EditorApplication.update-=Update;
   Camera.onPostRender-=Builtin; RenderPipelineManager.endFrameRendering-=Draw;
   EditorApplication.Exit(ok?0:2);
  }
 }
}




