using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using MZXFake.Gameplay;
namespace MZXFake.Editor
{
    public static class OriginalSpawnGeometrySetup
    {
        [Serializable] private sealed class Section {public string path;public Vector2[] points;public float[] triangleAreas;public float totalArea;}
        [Serializable] private sealed class Room {public string id;public Section[] sections;}
        [Serializable] private sealed class Schema {public Room[] rooms;}
        private static Schema Read()=>JsonUtility.FromJson<Schema>(File.ReadAllText("Research/original-spawn-geometry.json"));
        public static void Apply(string id,ForestRoomGameplay runtime)
        {Apply(Read().rooms.Single(r=>r.id==id),runtime);}
        private static void Apply(Room room,ForestRoomGameplay runtime)
        {
            if(runtime==null || runtime.areas.Length!=room.sections.Length)throw new Exception(room.id+" original section count mismatch");
            foreach(var section in room.sections)
            {
                var area=runtime.areas.Single(a=>a.sourcePath==section.path);
                if(section.points.Length!=section.triangleAreas.Length || section.totalArea<=0 || Mathf.Abs(section.triangleAreas.Sum()-section.totalArea)>Mathf.Max(.05f,section.totalArea*.00002f))throw new Exception(room.id+" invalid source weights");
                area.spawnPoints=section.points;area.spawnTriangleAreas=section.triangleAreas;area.spawnTotalArea=section.totalArea;
                if(area.anchor==null || !area.HasOriginalSpawnGeometry)throw new Exception(room.id+" missing source anchor or geometry");
            }
        }
        public static string Configure()
        {
            var schema=Read();int sections=0,points=0,samples=0;
            // Validate every mapping before saving any prefab.
            foreach(var entry in schema.rooms)
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/MZX/Generated/Rooms/"+entry.id+".prefab");
                var runtime=prefab.GetComponent<ForestRoomGameplay>();
                if(runtime.areas.Length!=entry.sections.Length || entry.sections.Any(s=>runtime.areas.Count(a=>a.sourcePath==s.path)!=1))throw new Exception(entry.id+" mapping mismatch");
            }
            foreach(var entry in schema.rooms)
            {
                string path="Assets/MZX/Generated/Rooms/"+entry.id+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var runtime=root.GetComponent<ForestRoomGameplay>();Apply(entry,runtime);
                    foreach(var area in runtime.areas)
                    {
                        // Independent transcription of RoomSection/PointsToTriangleVertices/PolygonTools.
                        var source=entry.sections.Single(s=>s.path==area.sourcePath);
                        foreach(uint seed in new uint[]{0,1412,718,0xDEADBEEF})
                        {
                            var reference=new MZXFake.World.DewRandom(seed);var actual=new MZXFake.World.DewRandom(seed);
                            for(int sample=0;sample<32;sample++)
                            {
                                Vector2 avg=default;for(int i=0;i<source.points.Length;i++)avg+=source.points[i];avg/=source.points.Length;
                                float w=reference.Range(0f,source.totalArea);int chosen=source.points.Length-1;
                                for(int i=0;i<source.points.Length;i++){if(w<source.triangleAreas[i]){chosen=i;break;}w-=source.triangleAreas[i];}
                                var tri=new[]{avg,source.points[chosen],source.points[(chosen+1)%source.points.Length]};
                                float r1=Mathf.Sqrt(reference.Range(0f,1f)),r2=reference.Range(0f,1f);
                                var expected=(1-r1)*tri[0]+r1*(1-r2)*tri[1]+r2*r1*tri[2];
                                var measured=area.anchor.InverseTransformPoint(area.SampleOriginalPosition(actual));
                                if(Vector2.Distance(expected,new Vector2(measured.x,measured.z))>.0001f || reference.s0!=actual.s0 || reference.s1!=actual.s1 || reference.s2!=actual.s2 || reference.s3!=actual.s3)throw new Exception(entry.id+" source sampling mismatch");
                                samples++;
                            }
                        }
                        sections++;points+=area.spawnPoints.Length;
                    }
                    PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            AssetDatabase.SaveAssets();
            var summary="Restored "+schema.rooms.Length+" rooms / "+sections+" sections / "+points+" source points; "+samples+" reference coordinates and RNG states matched";
            File.WriteAllText("Research/OriginalSpawnGeometryImport.txt",summary);return summary;
        }
    }
}
