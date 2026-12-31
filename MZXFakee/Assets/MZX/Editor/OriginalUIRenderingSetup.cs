using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using MZXFake.Rendering;
namespace MZXFake.Editor {
 public static class OriginalUIRenderingSetup {
  private static readonly string[] flags={"GLOW","DISTORT","ALPHAROUND","OVERLAY","OVERLAYMULT","FADE","TEXTURESCROLL","ZOOMUV","SHINE","HSV","CLIPPING","GRADIENT2COL","GRADIENT","BLUR","ALPHACUTOFF","CONTRAST","ROUNDWAVEUV","OFFSETUV","GREYSCALE","POSTERIZE","OUTBASE","OUTBASE8DIR","OUTTEX","OUTDIST","ONLYINNEROUTLINE","POSTERIZEOUTLINE"};
  public static string Configure() {
   var materials=AssetDatabase.FindAssets("t:Material",new[]{"Assets/OriginalUI","Assets/OriginalGameplayUI","Assets/OriginalArt"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).Where(m=>m!=null&&m.HasProperty("_MZXUITestTime")).ToArray();
   var counts=new Dictionary<string,int>();
   foreach(var m in materials){
    string path=AssetDatabase.GetAssetPath(m);string yaml=File.ReadAllText(path);var keywords=new HashSet<string>(Regex.Matches(yaml,@"(?m)^\s*- ([A-Z][A-Z0-9_]+)\s*$").Cast<Match>().Select(x=>x.Groups[1].Value));
    foreach(var f in flags)if(m.HasProperty("_MZXUI_"+f)){bool active=keywords.Contains(f+"_ON");m.SetFloat("_MZXUI_"+f,active?1:0);if(active)counts[f]=counts.TryGetValue(f,out var n)?n+1:1;}
    m.SetFloat("_MZXUITestTime",-1);EditorUtility.SetDirty(m);
   }
   string target="Assets/MZX/Resources/MZXUIRenderingVerification.asset";
   var assets=AssetDatabase.LoadAssetAtPath<OriginalUIVerificationAssets>(target);if(assets==null){assets=ScriptableObject.CreateInstance<OriginalUIVerificationAssets>();AssetDatabase.CreateAsset(assets,target);}
   assets.materials=materials;
   assets.sprite=AssetDatabase.FindAssets("t:Sprite",new[]{"Assets/OriginalUI"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Sprite>).FirstOrDefault(s=>s!=null&&s.rect.width>32&&s.rect.height>32);
   var images=UnityEngine.Object.FindObjectsOfType<Image>(true);
   assets.sprites=materials.Select(m=>images.FirstOrDefault(i=>i.material==m&&i.sprite!=null)?.sprite??assets.sprite).ToArray();
   EditorUtility.SetDirty(assets);AssetDatabase.SaveAssets();
   File.WriteAllText("Research/ui-rendering-restoration.json","{\"materials\":"+materials.Length+",\"enabledFeatures\":{"+string.Join(",",counts.Select(k=>"\""+k.Key+"\":"+k.Value))+"}}");
   return "Original UI parameters connected: "+materials.Length+" materials, "+counts.Count+" feature types";
  }
  public static string ConnectCombatEnvironment(){
   var current=EditorSceneManager.GetActiveScene();string path="Assets/MZX/Scenes/CombatPrototype.unity";
   var scene=current.path==path?current:EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
   try {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MZX/Generated/Rooms/Room_Forest_Combat_0.prefab");
    var names=new HashSet<string>(prefab.transform.Cast<Transform>().Select(t=>t.name));
    foreach(var root in scene.GetRootGameObjects())if(names.Contains(root.name)||root.name=="OriginalCombatEnvironment")UnityEngine.Object.DestroyImmediate(root);
    var environment=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);environment.name="OriginalCombatEnvironment";
    EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    return "Combat scene connected to restored forest environment, original sun/moon, Volumes and particle streams";
   }finally{if(scene!=current)EditorSceneManager.CloseScene(scene,true);}
  }
 }
}
