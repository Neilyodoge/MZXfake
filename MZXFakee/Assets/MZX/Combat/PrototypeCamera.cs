using UnityEngine;
namespace MZXFake.Combat
{
    public sealed class PrototypeCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset=new Vector3(0,13,-9);
        public float smoothTime=.05f;
        private Vector3 velocity;
        public void ResetFollow(){velocity=Vector3.zero;if(target!=null)transform.position=target.position+offset;transform.rotation=Quaternion.LookRotation(-offset.normalized);}
        private void LateUpdate()
        {
            if(target==null || Time.deltaTime<=0)return;
            transform.position=Vector3.SmoothDamp(transform.position,target.position+offset,ref velocity,smoothTime);
            transform.rotation=Quaternion.LookRotation(-offset.normalized);
        }
    }
}
