using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
namespace MZX.Native.EditorPort{
[InitializeOnLoad]public static class NativeTitlePlayCheck{
 const string Key="MZX.TitleQA.";
 static NativeTitlePlayCheck(){
  if(Environment.GetCommandLineArgs().Contains("-mzxTitleQA")) EditorApplication.update+=Tick;
 }
 public static void Run(){
  NativeSceneSwitchCheck.OpenEntry();
  if(GraphicsSettings.currentRenderPipeline==null)throw new Exception("No current SRP");
  Debug.Log("[TitleQA] starting pipeline="+GraphicsSettings.currentRenderPipeline.name);
  SessionState.SetInt(Key+"phase",1);SessionState.SetFloat(Key+"start",(float)EditorApplication.timeSinceStartup);
  EditorApplication.isPlaying=true;
 }
 static void Tick(){
  int phase=SessionState.GetInt(Key+"phase",0);if(phase==0)return;
  float now=(float)EditorApplication.timeSinceStartup;
  if(now-SessionState.GetFloat(Key+"start",now)>235){Debug.LogError("[TitleQA] timed out");EditorApplication.Exit(3);return;}
  if(EditorApplication.isPlaying&&SceneManager.GetActiveScene().name=="Title"&&phase==1){
   Debug.Log("[TitleQA] title active, pipeline="+GraphicsSettings.currentRenderPipeline?.name);
   SessionState.SetInt(Key+"phase",2);SessionState.SetFloat(Key+"title",now);
  }
  if(phase==2 && now-SessionState.GetFloat(Key+"title",now)>65){
   if(SceneManager.GetActiveScene().name!="Title"||GraphicsSettings.currentRenderPipeline==null){Debug.LogError("[TitleQA] lost title or SRP");EditorApplication.Exit(4);return;}
   Debug.Log("[TitleQA] title stable for 65s");SessionState.SetInt(Key+"phase",3);EditorApplication.isPlaying=false;
  }
  if(phase==3&&!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&!EditorApplication.isUpdating&&SessionState.GetInt("MZX.Native.LegacyResources.EditorPlay.phase",0)==0){
   Debug.Log("[TitleQA] stopped and restored");SessionState.SetInt(Key+"phase",0);EditorApplication.Exit(0);
  }
 }
}}
