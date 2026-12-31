using UnityEngine;
using UnityEngine.AI;
namespace MZXFake.Combat
{
    public sealed partial class LacertaCombat
    {
        private Vector3 lastSafeMotorPosition;
        private bool hasSafeMotorPosition;
        private static bool Finite(Vector3 p)=>!float.IsNaN(p.x)&&!float.IsInfinity(p.x)&&!float.IsNaN(p.y)&&!float.IsInfinity(p.y)&&!float.IsNaN(p.z)&&!float.IsInfinity(p.z);
        public void MotorTeleported(Vector3 position)
        {gravityVelocity=0;if(Finite(position)){lastSafeMotorPosition=position;hasSafeMotorPosition=true;}}
        private void MoveOnFloor(Vector3 step)
        {
            if(motor==null||!motor.enabled)return;
            if(progression?.flow?.run?.encounter?.Room?.NavigationReady==true && NavMesh.SamplePosition(transform.position,out var from,1,NavMesh.AllAreas))
            {
                if(!NavMesh.SamplePosition(transform.position+step,out var to,.6f,NavMesh.AllAreas))return;
                if(NavMesh.Raycast(from.position,to.position,out var edge,NavMesh.AllAreas))to.position=edge.position;
                step=to.position-transform.position;step.y=0;
            }
            motor.Move(step);
        }
        private void ValidateMotorPosition()
        {
            if(motor==null||!motor.enabled)return;
            var position=transform.position;
            if(!Finite(position)||(hasSafeMotorPosition&&position.y<lastSafeMotorPosition.y-15))
            {
                if(!hasSafeMotorPosition)return;
                motor.enabled=false;transform.position=lastSafeMotorPosition;motor.enabled=true;gravityVelocity=0;return;
            }
            if(motor.isGrounded){lastSafeMotorPosition=position;hasSafeMotorPosition=true;}
        }
    }
}
