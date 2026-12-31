using UnityEngine;
using UnityEngine.Rendering;
namespace MZXFake.Rendering
{
    public sealed class OriginalHysteriaEnvelope : MonoBehaviour
    {
        public bool loop,animateIntensity,animateRange;
        public float delay,startTime,sustainTime,decayTime,intensityMultiplier=1,rangeMultiplier=1,targetStrength=1;
        private Light lightSource;private Volume volume;private float age,linear,intensity,range;
        private void Awake(){lightSource=GetComponent<Light>();volume=GetComponent<Volume>();if(lightSource!=null){intensity=lightSource.intensity;range=lightSource.range;}Set(0);}
        private void Update()
        {
            age+=Time.deltaTime;
            bool emitting=age>delay && (loop || age<=delay+startTime+sustainTime);
            if(age>delay)linear=Mathf.MoveTowards(linear,emitting?1:0,Time.deltaTime/Mathf.Max(.0001f,emitting?startTime:decayTime));
            Set((1-Mathf.Cos(Mathf.PI*linear))*.5f);
        }
        private void Set(float value)
        {if(lightSource!=null){lightSource.enabled=value>0;if(animateIntensity)lightSource.intensity=value*intensity*intensityMultiplier;if(animateRange)lightSource.range=value*range*rangeMultiplier;}if(volume!=null){volume.enabled=value>0;volume.weight=value*targetStrength;}}
        private void OnDisable()=>Set(0);
    }
}
