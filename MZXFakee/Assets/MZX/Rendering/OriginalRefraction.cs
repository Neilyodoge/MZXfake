using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MZXFake.Rendering
{
    [Serializable, VolumeComponentMenu("MZX/Original Refraction")]
    public sealed class OriginalRefraction : VolumeComponent, IPostProcessComponent
    {
        public TextureParameter normalMap=new TextureParameter(null);
        public FloatParameter amount=new FloatParameter(0);
        public bool IsActive()=>active && normalMap.value!=null && amount.value!=0;
        public bool IsTileCompatible()=>false;
    }
}
