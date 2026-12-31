using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using MZXFake.World;
using MZXFake.Combat;
using MZXFake.UI;

namespace MZXFake.Editor
{
    public static class OriginalSnowWorldSetup
    {
        [Serializable] private sealed class RoomSchema { public string id,scene;public string[] heroSpawnPaths;public float[] cameraAngles; }
        [Serializable] private sealed class Schema { public RoomSchema[] rooms; }
        private const string Art="Assets/OriginalArt/";
        public const string ScenePath="Assets/MZX/Scenes/WorldPrototype.unity";
        private const string CatalogPath="Assets/MZX/Generated/SnowRoomCatalog.asset";
        private static Schema Load()=>JsonUtility.FromJson<Schema>(File.ReadAllText("Research/snow-room-schema.json"));

        public static string PrepareRoom(int index)
        {
            var schema=Load().rooms[index];
            Directory.CreateDirectory("Assets/MZX/Generated/Rooms");
            var previous=SceneManager.GetActiveScene();
            var scene=EditorSceneManager.OpenScene(Art+schema.scene,OpenSceneMode.Additive);
            GameObject environment=null;
            try
            {
                SceneManager.SetActiveScene(previous);
                environment=new GameObject(schema.id+"_Environment");
                foreach(var original in scene.GetRootGameObjects())
                {
                    var copy=UnityEngine.Object.Instantiate(original);copy.name=original.name;
                    copy.transform.SetParent(environment.transform,true);
                    foreach(var t in copy.GetComponentsInChildren<Transform>(true))
                    {GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);t.gameObject.layer=0;}
                    foreach(var camera in copy.GetComponentsInChildren<Camera>(true))UnityEngine.Object.DestroyImmediate(camera);
                    foreach(var listener in copy.GetComponentsInChildren<AudioListener>(true))UnityEngine.Object.DestroyImmediate(listener);
                    foreach(var terrain in copy.GetComponentsInChildren<Terrain>(true))terrain.drawInstanced=false;
                    foreach(var r in copy.GetComponentsInChildren<Renderer>(true))
                        if(r.sharedMaterial!=null && r.sharedMaterial.shader!=null && r.sharedMaterial.shader.name.Contains("volumetric"))r.enabled=false;
                    if(copy.name.Contains("Map Fake Camera") || copy.name.Contains("Map_Rift_RoomExit"))copy.SetActive(false);
                }
                foreach(var r in environment.GetComponentsInChildren<UnityEngine.ParticleSystemRenderer>(true))if(r.sharedMaterial==null)r.enabled=false;
                if(schema.id=="Room_SnowMountain_Boss_0"){var bridge=environment.transform.Find("Bridge");var atlas=bridge.GetComponentsInChildren<UnityEngine.MeshRenderer>(true).First(r=>r.name=="Plaza_Stair_03" && r.sharedMaterial!=null).sharedMaterial;foreach(var r in bridge.GetComponentsInChildren<UnityEngine.MeshRenderer>(true))if(r.sharedMaterial==null && r.name.StartsWith("Plaza_Corner_01"))r.sharedMaterial=atlas;}
                var marker=environment.transform.Find(schema.heroSpawnPaths[0]);
                if(marker==null)throw new Exception("Original spawn marker missing: "+schema.id+"/"+schema.heroSpawnPaths[0]);
                var spawn=marker.position+Vector3.up*.08f;
                var rotation=marker.rotation;
                string path="Assets/MZX/Generated/Rooms/"+schema.id+".prefab";
                var prefab=PrefabUtility.SaveAsPrefabAsset(environment,path);
                var catalog=AssetDatabase.LoadAssetAtPath<OriginalRoomCatalog>(CatalogPath);
                if(catalog==null){catalog=ScriptableObject.CreateInstance<OriginalRoomCatalog>();catalog.rooms=new OriginalRoomArt[Load().rooms.Length];AssetDatabase.CreateAsset(catalog,CatalogPath);}
                catalog.rooms[index]=new OriginalRoomArt{id=schema.id,environment=prefab,heroSpawn=spawn,heroRotation=rotation,cameraAngles=schema.cameraAngles};
                EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
                return schema.id+"; original spawn="+spawn;
            }
            finally
            {
                if(environment!=null)UnityEngine.Object.DestroyImmediate(environment);
                EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(previous);
            }
        }

    }
}
