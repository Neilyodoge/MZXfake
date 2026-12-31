using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using MZXFake.World;

namespace MZXFake.Rendering
{
    public sealed class OriginalDynamicFocus : MonoBehaviour
    {
        private VolumeProfile instance;
        private DepthOfField depthOfField;
        private WorldRun run;
        private float fallback;
        private void Start()
        {
            var volume=GetComponent<Volume>();if(volume==null || volume.sharedProfile==null)return;
            instance=volume.profile;
            if(instance.TryGet(out depthOfField))fallback=depthOfField.focusDistance.value;
            run=FindObjectOfType<WorldRun>();
        }
        private void LateUpdate()
        {
            if(depthOfField==null || !depthOfField.focusDistance.overrideState)return;
            var camera=Camera.main;var target=run?.round?.player;
            depthOfField.focusDistance.value=camera!=null && target!=null?Vector3.Distance(camera.transform.position,target.transform.position+(target.GetComponent<CharacterController>()?.center??Vector3.up*.7f)):fallback;
        }
        private void OnDestroy()
        {
            if(instance==null)return;
            foreach(var component in instance.components)Destroy(component);
            Destroy(instance);
        }
    }
}
