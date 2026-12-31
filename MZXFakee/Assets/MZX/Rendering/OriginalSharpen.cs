using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MZXFake.Rendering
{
    [Serializable, VolumeComponentMenu("MZX/Original Sharpen")]
    public sealed class OriginalSharpen : VolumeComponent, IPostProcessComponent
    {
        public IntParameter mode=new IntParameter(0);
        public FloatParameter amount=new FloatParameter(0);
        public FloatParameter radius=new FloatParameter(1);
        public FloatParameter contrast=new FloatParameter(1);
        public bool IsActive()=>active && mode.value!=0 && amount.value>0;
        public bool IsTileCompatible()=>false;
    }
}
