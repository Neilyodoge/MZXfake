using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace MZXFake.Gameplay
{
    [Serializable] public sealed class ForestCombatArea
    {
        public Transform anchor,spawnOverride;
        public string sourcePath,rule;
        public Vector2[] polygon;
        // Original RoomSection._points, _triAreas and serialized area, without retriangulation.
        public Vector2[] spawnPoints;
        public float[] spawnTriangleAreas;
        public float spawnTotalArea;
        public bool HasOriginalSpawnGeometry=>spawnPoints!=null && spawnPoints.Length>=3 && spawnTriangleAreas!=null && spawnTriangleAreas.Length==spawnPoints.Length && spawnTotalArea>0;
        public Vector3 SampleOriginalPosition(MZXFake.World.DewRandom random)
        {
            if(!HasOriginalSpawnGeometry)throw new InvalidOperationException("Missing original spawn geometry: "+sourcePath);
            Vector2 center=Vector2.zero;foreach(var p in spawnPoints)center+=p;center/=spawnPoints.Length;
            float weight=random.Range(0f,spawnTotalArea);int index=spawnPoints.Length-1;
            for(int i=0;i<spawnPoints.Length;i++){if(weight<spawnTriangleAreas[i]){index=i;break;}weight-=spawnTriangleAreas[i];}
            float r1=Mathf.Sqrt(random.Range(0f,1f)),r2=random.Range(0f,1f);
            var local=(1-r1)*center+r1*(1-r2)*spawnPoints[index]+r2*r1*spawnPoints[(index+1)%spawnPoints.Length];
            return anchor.TransformPoint(new Vector3(local.x,0,local.y));
        }
        public Vector3[] nodes;
        public Vector2 addedDelay;
        public int combat;
        [NonSerialized] public bool selected,activated,cleared;
        public bool Contains(Vector3 point)
        {
            var local=anchor.InverseTransformPoint(point);bool inside=false;
            for(int i=0,j=polygon.Length-1;i<polygon.Length;j=i++)
            {
                var a=polygon[i];var b=polygon[j];
                if((a.y>local.z)!=(b.y>local.z) && local.x<(b.x-a.x)*(local.z-a.y)/(b.y-a.y)+a.x)inside=!inside;
            }
            return inside;
        }
        public Vector3 Center
        {get{Vector2 c=Vector2.zero;foreach(var p in polygon)c+=p;c/=Mathf.Max(1,polygon.Length);return anchor.TransformPoint(new Vector3(c.x,0,c.y));}}
    }
    [Serializable] public sealed class ForestBarrier
    {
        public Transform anchor;
        public GameObject openEffect,closedEffect;
        public void SetClosed(bool closed)
        {
            if(openEffect!=null)openEffect.SetActive(!closed);
            if(closedEffect!=null)closedEffect.SetActive(closed);
            if(closedEffect!=null)foreach(var collider in closedEffect.GetComponentsInChildren<Collider>(true))collider.enabled=closed;
        }
    }
    public sealed class ForestRoomGameplay : MonoBehaviour
    {
        public ForestCombatArea[] areas;
        public ForestBarrier[] barriers;
        public Collider[] spawnGround;
        private HashSet<Collider> groundSet;
        public bool IsSpawnGround(Collider collider)
        {if(groundSet==null)groundSet=new HashSet<Collider>(spawnGround??Array.Empty<Collider>());return groundSet.Contains(collider);}
        public int inserted;
        public NavMeshData bakedNavigation;
        private NavMeshData data;
        private NavMeshDataInstance mesh;
        public bool NavigationReady {get;private set;}
        public void Initialize(uint seed,bool cleared)
        {
            var rng=new MZXFake.World.DewRandom(seed);var candidates=new List<ForestCombatArea>();
            foreach(var area in areas)
            {area.selected=area.combat==1;area.activated=false;area.cleared=cleared;if(area.combat==0)candidates.Add(area);}
            for(int n=0;n<inserted && candidates.Count>0;n++)
            {int i=rng.Range(0,candidates.Count);candidates[i].selected=true;candidates.RemoveAt(i);}
            foreach(var barrier in barriers)barrier.SetClosed(false);
            BuildNavigation();
        }
        public void CloseBarriers(bool closed){foreach(var b in barriers)b.SetClosed(closed);}
        public void BuildNavigation()
        {
            if(bakedNavigation!=null){mesh=NavMesh.AddNavMeshData(bakedNavigation);NavigationReady=mesh.valid;return;}
            var sources=new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(transform,~0,NavMeshCollectGeometry.PhysicsColliders,0,new List<NavMeshBuildMarkup>(),sources);
            if(sources.Count==0)return;
            var bounds=new Bounds(transform.position,Vector3.one);
            foreach(var collider in GetComponentsInChildren<Collider>())if(!collider.isTrigger)bounds.Encapsulate(collider.bounds);
            bounds.Expand(new Vector3(4,6,4));
            var settings=NavMesh.GetSettingsByIndex(0);settings.agentRadius=.4f;settings.agentHeight=1.6f;settings.agentClimb=.45f;settings.agentSlope=45;
            settings.overrideVoxelSize=true;settings.voxelSize=.15f;
            data=NavMeshBuilder.BuildNavMeshData(settings,sources,bounds,Vector3.zero,Quaternion.identity);
            if(data!=null){mesh=NavMesh.AddNavMeshData(data);NavigationReady=mesh.valid;}
        }
        private void OnDisable(){if(mesh.valid)mesh.Remove();NavigationReady=false;}
        private void OnDestroy(){if(data!=null)Destroy(data);}
    }
}
