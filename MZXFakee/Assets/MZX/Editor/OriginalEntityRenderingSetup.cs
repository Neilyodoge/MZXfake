using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using MZXFake.Combat;
using MZXFake.Rendering;

namespace MZXFake.Editor
{
    public static class OriginalEntityRenderingSetup
    {
        [Serializable] private sealed class EntityRow {public string id,source,effectPath;public int behavior;public float delay,duration,speed;public bool gold;}
        [Serializable] private sealed class Schema {public EntityRow[] entities;}
        public static string Apply()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Requires edit mode");
            var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/entity-death-schema.json"));int count=0;
            foreach(var guid in AssetDatabase.FindAssets("t:CombatArtSet",new[]{"Assets/MZX"})){
                string path=AssetDatabase.GUIDToAssetPath(guid);var art=AssetDatabase.LoadAssetAtPath<CombatArtSet>(path);
                var row=schema.entities.FirstOrDefault(r=>art.sourceAssetPath==r.source||Path.GetFileNameWithoutExtension(path)==r.id+"Art"||r.id=="Hero_Lacerta"&&art.model!=null&&art.model.name.Contains("Lacerta"));
                if(row==null)continue;
                art.deathBehavior=row.behavior;art.deathDelay=row.delay;art.deathDuration=row.duration;art.deathSpeed=row.speed;art.goldDissolve=row.gold;
                if(!string.IsNullOrEmpty(row.effectPath)){
                    var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/OriginalArt/"+row.source);
                    string relative=row.effectPath.Substring(row.effectPath.IndexOf('/')+1);var original=source.transform.Find(relative);
                    if(original==null)throw new Exception("Missing original death effect "+row.effectPath);
                    var copy=UnityEngine.Object.Instantiate(original.gameObject);copy.name=row.id+"DeathEffect";copy.transform.SetParent(null,false);copy.transform.localPosition=Vector3.zero;copy.transform.localRotation=Quaternion.identity;
                    foreach(var tr in copy.GetComponentsInChildren<Transform>(true)){
                        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(tr.gameObject);tr.gameObject.layer=0;
                        foreach(var c in tr.GetComponents<Collider>())UnityEngine.Object.DestroyImmediate(c);
                        foreach(var c in tr.GetComponents<Rigidbody>())UnityEngine.Object.DestroyImmediate(c);
                    }
                    foreach(var ps in copy.GetComponentsInChildren<ParticleSystem>(true)){
                        ps.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.playOnAwake=false;main.loop=false;
                    }
                    foreach(var audio in copy.GetComponentsInChildren<AudioSource>(true))audio.playOnAwake=false;
                    copy.AddComponent<OriginalParticleStreams>();copy.SetActive(true);
                    art.deathEffect=PrefabUtility.SaveAsPrefabAsset(copy,"Assets/MZX/Generated/Gameplay/"+copy.name+".prefab");UnityEngine.Object.DestroyImmediate(copy);
                }
                EditorUtility.SetDirty(art);count++;
            }
            AssetDatabase.SaveAssets();return "Original death behaviors, speeds and death FX bound to "+count+" art sets";
        }
        public static string PrepareVerification()
        {
            Directory.CreateDirectory("Assets/MZX/Resources");string path="Assets/MZX/Resources/MZXAdvancedRenderingVerification.asset";
            var data=AssetDatabase.LoadAssetAtPath<AdvancedRenderingVerificationAssets>(path);
            if(data==null){data=ScriptableObject.CreateInstance<AdvancedRenderingVerificationAssets>();AssetDatabase.CreateAsset(data,path);}
            var materials=AssetDatabase.FindAssets("t:Material",new[]{"Assets/OriginalArt"}).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).Where(m=>m!=null&&m.shader!=null).ToArray();
            data.galaxies=materials.Where(m=>m.shader.name.Contains("GalaxyMaterials")).ToArray();
            data.entities=materials.Where(m=>m.shader.name.StartsWith("MZX Restored/Dew_Dew Entity")).GroupBy(m=>m.shader.name).Select(g=>g.First()).ToArray();
            data.forest=AssetDatabase.LoadAssetAtPath<MZXFake.Gameplay.ForestGameplayCatalog>("Assets/MZX/Generated/Gameplay/ForestGameplayCatalog.asset");
            data.depthProbe=AssetDatabase.LoadAssetAtPath<Shader>("Assets/MZX/Rendering/Shaders/VerificationDepthProbe.shader");
            EditorUtility.SetDirty(data);AssetDatabase.SaveAssets();return "Advanced GPU validation bound: galaxies="+data.galaxies.Length+", entity shaders="+data.entities.Length;
        }
    }
}
