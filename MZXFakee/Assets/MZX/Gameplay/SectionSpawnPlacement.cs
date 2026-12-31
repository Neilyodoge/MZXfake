using System;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using MZXFake.World;

namespace MZXFake.Gameplay
{
    public static class SectionSpawnPlacement
    {
        // Sample the original saved triangle stream, never a bounding box or an invented grid.
        public static bool TryChoose(ForestRoomGameplay room,ForestCombatArea area,Vector3 player,DewRandom rng,float min,float max,float radius,Vector3[] occupied,bool useOverride,out Vector3 position,out Quaternion rotation)
        {
            position=default;rotation=Quaternion.identity;
            if(!NavMesh.SamplePosition(player,out var playerNav,2,NavMesh.AllAreas))return false;
            var pivot=playerNav.position;
            var grounds=Physics.RaycastAll(area.anchor.position+Vector3.up*50,Vector3.down,100,~0,QueryTriggerInteraction.Ignore)
                .Where(h=>room.IsSpawnGround(h.collider)).OrderBy(h=>h.distance);
            foreach(var ground in grounds)if(NavMesh.SamplePosition(ground.point,out var sectionNav,.75f,NavMesh.AllAreas))
            {
                var link=new NavMeshPath();
                if(NavMesh.CalculatePath(playerNav.position,sectionNav.position,NavMesh.AllAreas,link) && link.status==NavMeshPathStatus.PathComplete){pivot=sectionNav.position;break;}
            }
            if(useOverride && area.spawnOverride!=null)
            {
                if(!Filter(room,area,area.spawnOverride.position,pivot,radius,occupied,0,out position))return false;
                rotation=area.spawnOverride.rotation;return true;
            }
            if(!area.HasOriginalSpawnGeometry)return false;
            Vector3 fallback=default;bool hasFallback=false;
            // Prefer the source min..max band throughout. Unlike the original 10-try relaxation,
            // the minimum remains mandatory; if the band is unavailable, only the maximum relaxes.
            for(int attempt=0;attempt<256;attempt++)
            {
                var raw=area.SampleOriginalPosition(rng);
                float rawDistance=HorizontalDistance(raw,player);
                if(rawDistance<min || !area.Contains(raw))continue;
                if(!Filter(room,area,raw,pivot,radius,occupied,0,out var candidate))continue;
                // Source section pivot and player must share a reachable floor. This also rejects
                // lower navigation islands beneath raised walkways in recovered geometry.
                var playerPath=new NavMeshPath();
                if(!NavMesh.CalculatePath(playerNav.position,candidate,NavMesh.AllAreas,playerPath) || playerPath.status!=NavMeshPathStatus.PathComplete)continue;
                float distance=HorizontalDistance(candidate,player);
                if(distance<min)continue;
                if(rawDistance>=max || distance>=max){if(!hasFallback){fallback=candidate;hasFallback=true;}continue;}
                position=candidate;rotation=Facing(player,position);return true;
            }
            if(!hasFallback)return false;
            position=fallback;rotation=Facing(player,position);return true;
        }
        private static float HorizontalDistance(Vector3 a,Vector3 b)=>Vector2.Distance(new Vector2(a.x,a.z),new Vector2(b.x,b.z));
        private static Quaternion Facing(Vector3 player,Vector3 point)
        {var facing=player-point;facing.y=0;return facing.sqrMagnitude>.001f?Quaternion.LookRotation(facing):Quaternion.identity;}
        public static bool Filter(ForestRoomGameplay room,ForestCombatArea area,Vector3 raw,Vector3 pivot,float radius,Vector3[] occupied,float minimumDistance,out Vector3 position)
        {
            position=default;
            // Use a real room collider before sampling navigation; don't spawn in empty space.
            var hits=Physics.RaycastAll(raw+Vector3.up*50,Vector3.down,100,~0,QueryTriggerInteraction.Ignore)
                .Where(h=>room.IsSpawnGround(h.collider)&&h.normal.y>.65f).OrderBy(h=>h.distance);
            foreach(var ground in hits)
            {
                if(!NavMesh.SamplePosition(ground.point,out var hit,.75f,NavMesh.AllAreas)||Mathf.Abs(hit.position.y-ground.point.y)>.45f||!area.Contains(hit.position))continue;
                if(Vector2.Distance(new Vector2(pivot.x,pivot.z),new Vector2(hit.position.x,hit.position.z))<minimumDistance)continue;
                if(occupied.Any(p=>Vector3.Distance(p,hit.position)<Mathf.Max(1,radius*2)))continue;
                var path=new NavMeshPath();if(!NavMesh.CalculatePath(pivot,hit.position,NavMesh.AllAreas,path)||path.status!=NavMeshPathStatus.PathComplete)continue;
                if(NavMesh.FindClosestEdge(hit.position,out var edge,NavMesh.AllAreas)&&edge.distance<Mathf.Min(radius,.35f))continue;
                // Capsule clearance above the floor rejects walls/props and overhangs.
                var blockers=Physics.OverlapCapsule(hit.position+Vector3.up*(radius+.12f),hit.position+Vector3.up*Mathf.Max(radius+.13f,1.5f-radius),radius,~0,QueryTriggerInteraction.Ignore);
                if(blockers.Any(c=>c.transform.IsChildOf(room.transform)&&!(c is TerrainCollider)))continue;
                var raised=hit.position+Vector3.up*.08f;
                if(!NavMesh.SamplePosition(raised,out var raisedNav,.2f,NavMesh.AllAreas))continue;
                var raisedPath=new NavMeshPath();
                if(!NavMesh.CalculatePath(pivot,raised,NavMesh.AllAreas,raisedPath)||raisedPath.status!=NavMeshPathStatus.PathComplete)continue;
                position=raised;return true;
            }
            return false;
        }
    }
}
