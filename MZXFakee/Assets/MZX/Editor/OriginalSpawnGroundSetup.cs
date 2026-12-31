using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using MZXFake.Gameplay;
namespace MZXFake.Editor
{
    public static class OriginalSpawnGroundSetup
    {
        [Serializable] private sealed class Entry {public string id;public string[] paths;public int sourceColliderCount;}
        [Serializable] private sealed class Schema {public Entry[] rooms;}
        private static string PathOf(Transform t,Transform root)
        {return t==root?"":t.parent==root?t.name:PathOf(t.parent,root)+"/"+t.name;}
        public static string Configure()
        {
            var schema=JsonUtility.FromJson<Schema>(File.ReadAllText("Research/original-spawn-ground.json"));int total=0;
            foreach(var entry in schema.rooms)
            {
                string path="Assets/MZX/Generated/Rooms/"+entry.id+".prefab";
                var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var paths=new HashSet<string>(entry.paths);var room=root.GetComponent<ForestRoomGameplay>();
                    room.spawnGround=root.GetComponentsInChildren<Collider>(true).Where(c=>paths.Contains(PathOf(c.transform,root.transform))).ToArray();
                    if(room.spawnGround.Length!=entry.sourceColliderCount)throw new Exception(entry.id+" ground mapping mismatch "+room.spawnGround.Length+"/"+entry.sourceColliderCount);
                    total+=room.spawnGround.Length;PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            AssetDatabase.SaveAssets();return "Mapped "+total+" original Ground colliders across "+schema.rooms.Length+" rooms";
        }
    }
}
