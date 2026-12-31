using UnityEngine;
namespace MZXFake.Rendering
{
    public sealed class OriginalHysteriaAttachment : MonoBehaviour
    {
        public int position,offset,rotation;
        private Transform target;private Vector3 localOffset;
        public void Bind(Transform owner){target=owner;localOffset=transform.localPosition;UpdatePose();}
        private void LateUpdate()=>UpdatePose();
        private void UpdatePose()
        {
            if(target==null)return;var motor=target.GetComponent<CharacterController>();var center=target.position+(motor!=null?motor.center:Vector3.up*.8f);
            var point=position==0?target.position:position==2?target.position+Vector3.up*(motor!=null?motor.height:1.6f):center;
            transform.position=point+(offset==1?localOffset:offset==2?target.rotation*localOffset:Vector3.zero);
            if(rotation==1)transform.rotation=Quaternion.identity;
        }
    }
}
