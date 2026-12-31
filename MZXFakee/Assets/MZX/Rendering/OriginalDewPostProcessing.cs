using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MZXFake.Rendering
{
    [Serializable, VolumeComponentMenu("MZX/Original Dew Post Processing")]
    public sealed class OriginalDewPostProcessing : VolumeComponent, IPostProcessComponent
    {
        public FloatParameter sobelThickness = new FloatParameter(1);
        public FloatParameter sobelMultiplier = new FloatParameter(1);
        public FloatParameter highlightedBoost = new FloatParameter(100);
        public FloatParameter cartoonOutline = new FloatParameter(0);
        public ClampedFloatParameter vfIntensity = new ClampedFloatParameter(0, 0, 1);
        public NoInterpFloatRangeParameter vfRange = new NoInterpFloatRangeParameter(new Vector2(0, 10), -100, 100);
        public ClampedFloatParameter vfIntensityBottom = new ClampedFloatParameter(0, 0, 1);
        public NoInterpFloatRangeParameter vfRangeBottom = new NoInterpFloatRangeParameter(new Vector2(-100, -50), -100, 100);
        public NoInterpColorParameter vfColor = new NoInterpColorParameter(Color.black);
        public NoInterpTextureParameter vfNoise = new NoInterpTextureParameter(null);
        public NoInterpVector2Parameter vfNoiseScale = new NoInterpVector2Parameter(Vector2.one);
        public NoInterpFloatParameter vfNoiseWeight = new NoInterpFloatParameter(1);
        public NoInterpVector2Parameter vfNoiseScroll = new NoInterpVector2Parameter(Vector2.zero);
        public NoInterpIntParameter vfSteps = new NoInterpIntParameter(10);
        public bool IsActive() => active && (cartoonOutline.value > 0 || vfIntensity.value > 0 || vfIntensityBottom.value > 0);
        public bool IsTileCompatible() => false;
    }
}
