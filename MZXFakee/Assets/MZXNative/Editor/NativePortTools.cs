using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEditor;

namespace MZX.Native.EditorPort
{
    public static class NativePortTools
    {
        [Serializable] public class AssetRecord { public string guid; public string bundle; public string asset; }
        [Serializable] public class AssetIndex { public AssetRecord[] assets; }
        [Serializable] public class PlanRecord { public string source; public string destination; public string originalGuid; public string guid; }
        [Serializable] public class AssetPlan { public PlanRecord[] assetRecords; }
        [Serializable] public class IndexReport { public int indexed; public int expected; public string[] unresolved; public string[] conflicts; }
        [Serializable] public class ImportReport { public string project,databaseType,pipelineType; public int shaderCount; public string[] invalidShaders,shaderErrors,pendingShaders; }
        static string Stage => Path.Combine(Directory.GetCurrentDirectory(), "Research/FullGamePort");
        static readonly List<UnityEngine.Object> DiagnosticRetainedAssets = new List<UnityEngine.Object>();
        static int DiagnosticAnimationCount;
        [Serializable] class DatabaseDiagnostic { public string stage,path,type,time; public int loadedAnimations; }
        static void RecordDatabaseDiagnostic(string stage,string path="",string type="")
        {
            File.WriteAllText(Path.Combine(Stage,"native-database-load-checkpoint.json"),JsonUtility.ToJson(
                new DatabaseDiagnostic{stage=stage,path=path,type=type,time=DateTime.UtcNow.ToString("o"),loadedAnimations=DiagnosticAnimationCount},true));
        }
        public static string LoadNextDiagnosticAnimations()
        {
            if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="NativePortEmpty")
                throw new InvalidOperationException("Run database isolation checks in NativePortEmpty first.");
            var report=JsonUtility.FromJson<AnimationClosure>(File.ReadAllText(Path.Combine(Stage,"native-database-dependency-closure.json")));
            var stop=Math.Min(DiagnosticAnimationCount+32,report.roots.Length);
            while(DiagnosticAnimationCount<stop){
                var path=report.roots[DiagnosticAnimationCount].path.Replace('\\','/');
                var prefix=Directory.GetCurrentDirectory().Replace('\\','/')+"/";
                if(path.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))path=path.Substring(prefix.Length);
                RecordDatabaseDiagnostic("loading-animation",path);
                var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if(clip==null)throw new InvalidOperationException("Animation failed to import: "+path);
                DiagnosticRetainedAssets.Add(clip);DiagnosticAnimationCount++;RecordDatabaseDiagnostic("animation-loaded",path,clip.GetType().FullName);
            }
            return "Retained "+DiagnosticAnimationCount+" / "+report.roots.Length+" original animation clips.";
        }
        [Serializable] class AnimationRoot { public string path; }
        [Serializable] class AnimationClosure { public AnimationRoot[] roots; }
        static NativeLegacyResourceExclusion.Transaction ExcludeLegacyResourcesForFullPlayer()
            => NativeLegacyResourceExclusion.Begin();
        static void RestoreLegacyResourceAssignments(NativeLegacyResourceExclusion.Transaction excluded)
            => NativeLegacyResourceExclusion.Restore(excluded);
        public static string RecoverLegacyResourcesAfterInterruptedBuild()
            => NativeLegacyResourceExclusion.RecoverInterrupted();
        public static string CollectDiagnosticUnusedAssets()
        {
            if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="NativePortEmpty")
                throw new InvalidOperationException("Run resource collection checks in NativePortEmpty first.");
            RecordDatabaseDiagnostic("collecting-unused-assets");
            EditorUtility.UnloadUnusedAssetsImmediate(true);
            RecordDatabaseDiagnostic("unused-assets-collected");return "Synchronous unused-asset collection completed.";
        }
        [Serializable] class OperationStatus { public string operation,state,message,started,finished; }
        public static string QueueOperation(string operation)
        {
            var method=typeof(NativePortTools).GetMethod(operation,BindingFlags.Public|BindingFlags.Static);
            if(method==null||method.GetParameters().Length!=0||operation==nameof(QueueOperation))throw new ArgumentException("Unknown native port operation: "+operation);
            var status=new OperationStatus{operation=operation,state="queued",started=DateTime.UtcNow.ToString("o")};
            var file=Path.Combine(Stage,"operation-"+operation+".json");File.WriteAllText(file,JsonUtility.ToJson(status,true));
            EditorApplication.CallbackFunction callback=null;
            callback=()=> {
                EditorApplication.update-=callback;
                status.state="running";File.WriteAllText(file,JsonUtility.ToJson(status,true));
                try {status.message=Convert.ToString(method.Invoke(null,null));status.state="completed";}
                catch(Exception error){status.message=(error.InnerException??error).ToString();status.state="failed";Debug.LogException(error.InnerException??error);}
                status.finished=DateTime.UtcNow.ToString("o");File.WriteAllText(file,JsonUtility.ToJson(status,true));
            };
            EditorApplication.update+=callback;
            return "Queued "+operation+". Read Research/FullGamePort/operation-"+operation+".json for completion.";
        }
        static object Get(object value,string name)
        {
            var type=value.GetType();
            var field=type.GetField(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance);
            if(field!=null)return field.GetValue(value);
            return type.GetProperty(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)?.GetValue(value);
        }
        public static string InspectDatabase()
        {
            if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="NativePortEmpty")
                throw new InvalidOperationException("Load the original database in NativePortEmpty to isolate the recorded native crash.");
            RecordDatabaseDiagnostic("loading-database","Assets/MZXNative/Resources/MainResources.asset");
            var db=AssetDatabase.LoadMainAssetAtPath("Assets/MZXNative/Resources/MainResources.asset");
            if(db==null)throw new InvalidOperationException("Original resource database has not imported.");
            DiagnosticRetainedAssets.Add(db);RecordDatabaseDiagnostic("database-loaded","Assets/MZXNative/Resources/MainResources.asset",db.GetType().FullName);
            return db.GetType().FullName+"\n"+string.Join("\n",db.GetType().GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Select(f=>f.Name+": "+f.FieldType.FullName+" = "+(f.GetValue(db) is ICollection c?c.Count.ToString():Convert.ToString(f.GetValue(db)))));
        }
        public static string InspectImportStatus()
        {
            var dbType=AssetDatabase.GetMainAssetTypeAtPath("Assets/MZXNative/Resources/MainResources.asset");
            var pipelineType=AssetDatabase.GetMainAssetTypeAtPath("Assets/MZXNative/MonoBehaviour/Ultra_PipelineAsset.asset");
            var invalid=new List<string>();var errors=new List<string>();var pending=new List<string>();
            var guids=AssetDatabase.FindAssets("t:Shader",new[]{"Assets/MZXNative"});
            foreach(var guid in guids){
                var path=AssetDatabase.GUIDToAssetPath(guid);var shader=AssetDatabase.LoadAssetAtPath<Shader>(path);
                if(shader==null){invalid.Add(path);continue;}
                if(ShaderUtil.ShaderHasError(shader))errors.Add(path);
                if(shader.name.StartsWith("MZX Native Pending/",StringComparison.Ordinal))pending.Add(path);
            }
            var report=new ImportReport{project=Application.dataPath,databaseType=dbType==null?"missing":dbType.FullName,
                pipelineType=pipelineType==null?"missing":pipelineType.FullName,shaderCount=guids.Length,
                invalidShaders=invalid.ToArray(),shaderErrors=errors.ToArray(),pendingShaders=pending.ToArray()};
            var json=JsonUtility.ToJson(report,true);File.WriteAllText(Path.Combine(Stage,"native-imported-rendering-status.json"),json);
            return "Database: "+report.databaseType+"; pipeline: "+report.pipelineType+"; shaders: "+guids.Length+
                "; errors: "+errors.Count+"; invalid: "+invalid.Count+"; pending: "+pending.Count+". See native-imported-rendering-status.json.";
        }
        public static string BuildIndex()
        {
            var db=AssetDatabase.LoadMainAssetAtPath("Assets/MZXNative/Resources/MainResources.asset");
            if(db==null)throw new InvalidOperationException("Original database is absent.");
            var prepared=JsonUtility.FromJson<AssetIndex>(File.ReadAllText(Path.Combine(Stage,"native-database-asset-index.json")));
            var preparedMap=prepared.assets.ToDictionary(r=>r.guid,r=>r);
            var required=((IEnumerable)Get(db,"allGuids")).Cast<object>().Select(Convert.ToString).ToArray();
            var absent=required.Where(g=>!preparedMap.ContainsKey(g)).ToList();
            foreach(var record in prepared.assets)
                if(!record.asset.StartsWith("Assets/MZXNative/")||AssetDatabase.GetMainAssetTypeAtPath(record.asset)==null)absent.Add(record.guid+": "+record.asset+" has not imported as a valid asset");
            var report=new IndexReport{indexed=prepared.assets.Length,expected=required.Length,unresolved=absent.ToArray(),conflicts=Array.Empty<string>()};
            File.WriteAllText(Path.Combine(Stage,"native-runtime-index-report.json"),JsonUtility.ToJson(report,true));
            if(absent.Count>0||required.Length!=prepared.assets.Length)throw new InvalidOperationException("Prepared original-catalog index does not match imported database: "+absent.Count+" unresolved.");
            var folder="Assets/StreamingAssets/MZXNative";Directory.CreateDirectory(folder);
            File.WriteAllText(folder+"/asset-index.json",JsonUtility.ToJson(prepared,true));
            return "Verified original catalog and imported database: "+required.Length+" resource GUIDs";
        }
        public static string BuildIndexFromNamesForDiagnosisOnly()
        {
            var db=AssetDatabase.LoadMainAssetAtPath("Assets/MZXNative/Resources/MainResources.asset");
            if(db==null)throw new InvalidOperationException("Original database is absent.");
            var direct=(IDictionary)Get(db,"objectToGuidFallback");
            var names=(IDictionary)Get(db,"guidToName");
            var byName=(IDictionary)Get(db,"nameToGuid");
            var all=(IEnumerable)Get(db,"allGuids");
            var paths=new Dictionary<string,string>();
            var conflicts=new List<string>();
            if(direct!=null)foreach(DictionaryEntry item in direct)
            {
                var obj=item.Key as UnityEngine.Object;
                if(obj==null)continue;
                var path=AssetDatabase.GetAssetPath(obj);
                var guid=Convert.ToString(item.Value);
                if(string.IsNullOrEmpty(path)||!path.StartsWith("Assets/MZXNative/"))continue;
                if(paths.TryGetValue(guid,out var old)&&old!=path)conflicts.Add(guid+": "+old+" / "+path);
                else paths[guid]=path;
            }
            var plan=JsonUtility.FromJson<AssetPlan>(File.ReadAllText(Path.Combine(Stage,"native-asset-remap-plan.json")));
            var candidates=plan.assetRecords.GroupBy(r=>Path.GetFileNameWithoutExtension(r.source)).ToDictionary(g=>g.Key,g=>g.ToArray());
            var unresolved=new List<string>();int expected=0;
            foreach(var value in all)
            {
                expected++;var guid=Convert.ToString(value);
                if(paths.ContainsKey(guid))continue;
                var name=names!=null&&names.Contains(guid)?Convert.ToString(names[guid]):null;
                if(string.IsNullOrEmpty(name)&&byName!=null)foreach(DictionaryEntry entry in byName)if(Convert.ToString(entry.Value)==guid){name=Convert.ToString(entry.Key);break;}
                if(string.IsNullOrEmpty(name)){unresolved.Add(guid+": no original name");continue;}
                if(!candidates.TryGetValue(name,out var group)){unresolved.Add(guid+": "+name+" has no recovered asset");continue;}
                // Resolve only a unique top-level object whose original name matches.
                var matches=group.Where(r=>!r.source.EndsWith(".unity")).Where(r=> {var o=AssetDatabase.LoadMainAssetAtPath(r.destination);return o!=null&&o.name==name;}).ToArray();
                if(matches.Length==1)paths[guid]=matches[0].destination;
                else unresolved.Add(guid+": "+name+" has "+matches.Length+" candidates: "+string.Join(",",matches.Select(r=>r.destination)));
            }
            var output=new AssetIndex{assets=paths.OrderBy(k=>k.Key).Select(k=>new AssetRecord{guid=k.Key,asset=k.Value,bundle="mzxcontent"}).ToArray()};
            var root="Assets/StreamingAssets/MZXNative";Directory.CreateDirectory(root);
            File.WriteAllText(Path.Combine(Stage,"native-runtime-index-report.json"),JsonUtility.ToJson(new IndexReport{indexed=output.assets.Length,expected=expected,unresolved=unresolved.ToArray(),conflicts=conflicts.ToArray()},true));
            if(unresolved.Count>0||conflicts.Count>0)throw new InvalidOperationException("Resource index incomplete: "+unresolved.Count+" unresolved, "+conflicts.Count+" conflicts. See native-runtime-index-report.json.");
            File.WriteAllText(root+"/asset-index.json",JsonUtility.ToJson(output,true));
            return "Indexed "+output.assets.Length+" original resource GUIDs";
        }
        public static string ConfigureLocalProfile()
        {
            var profile=AssetDatabase.LoadMainAssetAtPath("Assets/MZXNative/Resources/CurrentBuild.asset");
            if(profile==null)throw new InvalidOperationException("CurrentBuild is absent.");
            var data=new SerializedObject(profile);
            data.FindProperty("platform").intValue=0;
            data.FindProperty("savePrefix").stringValue="mzx_";
            data.FindProperty("disableAnalytics").boolValue=true;
            data.FindProperty("useSteamLobbyAndRelay").boolValue=false;
            data.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(profile);AssetDatabase.SaveAssets();
            return "Original DRMFREE profile, separate mzx_ save prefix, analytics disabled";
        }
        public static string RestoreNativeMaterials() => NativeRenderingSetup.RestoreMaterials();
        public static string RestoreNativeUI() => NativeRenderingSetup.RestoreUIFlags();
        public static string RepairDynamicFontAtlases() => NativeRenderingSetup.RepairDynamicFontAtlases();
        public static string ConfigureNativeEngine()
        {
            var source="Research/RecoveredWithScripts_Unity2022/ExportedProject/ProjectSettings/DynamicsManager.asset";
            var yaml=File.ReadAllText(source);var physics=AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/DynamicsManager.asset").First();var data=new SerializedObject(physics);
            var matrix=System.Text.RegularExpressions.Regex.Match(yaml,@"m_LayerCollisionMatrix: ([0-9a-f]+)").Groups[1].Value;
            for(int layer=0;layer<32;layer++){
                var mask=BitConverter.ToUInt32(Enumerable.Range(0,4).Select(i=>Convert.ToByte(matrix.Substring(layer*8+i*2,2),16)).ToArray(),0);
                for(int other=0;other<32;other++)Physics.IgnoreLayerCollision(layer,other,(mask&(1u<<other))==0);
            }
            Physics.gravity=new Vector3(0,-14.715f,0);
            data.Update();data.FindProperty("m_Gravity").vector3Value=Physics.gravity;
            var simulation=data.FindProperty("m_SimulationMode");if(simulation!=null)simulation.intValue=2;
            data.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(physics);
            var pipeline=AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.RenderPipelineAsset>("Assets/MZXNative/MonoBehaviour/Ultra_PipelineAsset.asset");
            if(pipeline==null)throw new InvalidOperationException("Original Ultra render pipeline has not imported.");
            UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline=pipeline;QualitySettings.renderPipeline=pipeline;
            PlayerSettings.companyName="MZXLocal";PlayerSettings.productName="MZXFakeeFull";PlayerSettings.runInBackground=true;
            AssetDatabase.SaveAssets();return "Native layers/collision matrix, gravity and Ultra pipeline configured; separate application save directory.";
        }
        public static string BuildContentBundles()
        {
            var root="Assets/StreamingAssets/MZXNative";
            var index=JsonUtility.FromJson<AssetIndex>(File.ReadAllText(root+"/asset-index.json"));
            var paths=index.assets.Select(a=>a.asset).Distinct().ToArray();
            var build=new AssetBundleBuild{assetBundleName="mzxcontent",assetNames=paths};
            var result=BuildPipeline.BuildAssetBundles(root,new[]{build},BuildAssetBundleOptions.ChunkBasedCompression|BuildAssetBundleOptions.StrictMode,BuildTarget.StandaloneWindows64);
            if(result==null)throw new InvalidOperationException("Unity 2022 content bundle build failed.");
            AssetDatabase.Refresh();return "Built "+paths.Length+" runtime roots into Unity 2022 bundles";
        }
        public static string BuildPlayer()
        {
            var plan=JsonUtility.FromJson<AssetPlan>(File.ReadAllText(Path.Combine(Stage,"native-asset-remap-plan.json")));
            var start=new[]{"Scenes/Splash.unity","Scenes/Intro.unity","Scenes/Title.unity","Scenes/Collectables.unity","Scenes/PlayLobby.unity","Scenes/PlayGame.unity"};
            var sceneMap=plan.assetRecords.Where(r=>r.source.EndsWith(".unity")).ToDictionary(r=>r.source,r=>r.destination);
            var scenes=start.Select(s=>sceneMap[s]).Concat(sceneMap.Where(p=>!start.Contains(p.Key)).Select(p=>p.Value)).ToArray();
            Directory.CreateDirectory("Builds/FullGame");
            var excluded=ExcludeLegacyResourcesForFullPlayer();
            UnityEditor.Build.Reporting.BuildReport report;
            try{report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=scenes,locationPathName="Builds/FullGame/MZXFakeeFull.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});}
            finally{RestoreLegacyResourceAssignments(excluded);}
            File.WriteAllText(Path.Combine(Stage,"native-player-build-result.txt"),report.summary.result+"\n"+report.summary.totalErrors+" errors\n"+report.summary.totalSize+" bytes\n"+report.summary.totalTime);
            if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded || report.summary.totalErrors>0)
                throw new InvalidOperationException("Full native player build "+report.summary.result+": "+report.summary.totalErrors+" errors. See native-player-build-result.txt and editor console.");
            return report.summary.result+": "+report.summary.totalErrors+" errors";
        }
    }
}
