using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace MZX.Native.EditorPort {
public static class NativeSceneSwitchCheck {
 const string Entry="Assets/MZXNative/Scenes/Splash.unity";
 public static void OpenEntry(){
  if (SceneManager.GetActiveScene().path!=Entry) {
   if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
   var scene=EditorSceneManager.OpenScene(Entry);
   if(!scene.isLoaded || SceneManager.GetActiveScene().path!=Entry)throw new Exception("Splash did not open");
  }
  Debug.Log("[SwitchCheck] Entry ready: "+SceneManager.GetActiveScene().path);
 }
 public static void Run(){
  if(!Application.isBatchMode) throw new InvalidOperationException("Batch only");
  int rounds=Array.IndexOf(Environment.GetCommandLineArgs(),"-mzxEntryOnly")>=0 ? 1 : 3;
  for(int i=0;i<rounds;i++){
   if(i>0){ Debug.Log("[SwitchCheck] enter lobby "+i);
   EditorSceneManager.OpenScene("Assets/MZXNative/Scenes/PlayLobby.unity"); }
   Debug.Log("[SwitchCheck] open splash "+i);
   var entry=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/MZXNative/Scenes/Splash.unity");
   if(!AssetDatabase.OpenAsset(entry)) throw new Exception("OpenAsset failed");
   if(SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().path!=AssetDatabase.GetAssetPath(entry)) throw new Exception("Wrong scene");
   EditorUtility.UnloadUnusedAssetsImmediate();
   Debug.Log("[SwitchCheck] switched and unloaded "+i);
  }
  Debug.Log("[SwitchCheck] PASS");
 }
}}




