using System.Collections.Generic;
using UnityEngine;

namespace MZXFake.Rendering
{
    public sealed class OriginalParticleStreams : MonoBehaviour
    {
        public bool nativeFlipbookOnly;
        public string[] nativeAdditionalShaderFamilies;

        private void Awake()
        {
            var streams=new List<ParticleSystemVertexStream>();
            var block=new MaterialPropertyBlock();
            foreach(var renderer in GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if(nativeFlipbookOnly){
                    var shaderName=renderer.sharedMaterial==null||renderer.sharedMaterial.shader==null?null:renderer.sharedMaterial.shader.name;
                    bool allowed=shaderName=="SineVFX/TopDownEffects/SG/DissolveParticleFlipBook";
                    if(nativeAdditionalShaderFamilies!=null)foreach(var family in nativeAdditionalShaderFamilies)if(family==shaderName)allowed=true;
                    if(!allowed)continue;
                }
                renderer.GetActiveVertexStreams(streams);renderer.GetPropertyBlock(block);
                block.SetFloat("_MZXHasUV2",streams.Contains(ParticleSystemVertexStream.UV2)?1:0);
                var particles=renderer.GetComponent<ParticleSystem>();
                bool vector=particles!=null&&particles.customData.enabled&&particles.customData.GetMode(ParticleSystemCustomData.Custom1)==ParticleSystemCustomDataMode.Vector;
                block.SetFloat("_MZXUseCustom1",vector&&streams.Exists(s=>s.ToString().StartsWith("Custom1"))?1:0);
                bool secondVector=particles!=null&&particles.customData.enabled&&particles.customData.GetMode(ParticleSystemCustomData.Custom2)==ParticleSystemCustomDataMode.Vector;
                block.SetFloat("_MZXUseCustom2",secondVector&&streams.Exists(s=>s.ToString().StartsWith("Custom2"))?1:0);
                renderer.SetPropertyBlock(block);streams.Clear();block.Clear();
            }
        }
    }
}
