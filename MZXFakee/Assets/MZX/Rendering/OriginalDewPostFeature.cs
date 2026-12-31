using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MZXFake.Rendering
{
    public sealed class OriginalDewPostFeature : ScriptableRendererFeature
    {
        public Shader shader;
        private Pass pass, finishing;
        public override void Create()
        {
            pass?.Dispose();
            pass = new Pass(shader) { renderPassEvent = RenderPassEvent.BeforeRenderingTransparents };
            finishing?.Dispose();finishing=new Pass(shader,true){renderPassEvent=RenderPassEvent.AfterRenderingPostProcessing};
        }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
        {
            if (pass == null || data.cameraData.isPreviewCamera || !data.cameraData.postProcessEnabled || data.cameraData.renderType == CameraRenderType.Overlay) return;
            pass.ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal);
            renderer.EnqueuePass(pass);
            renderer.EnqueuePass(finishing);
        }
        public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData data)
        {
            pass?.SetTarget(renderer.cameraColorTargetHandle);
            finishing?.SetTarget(renderer.cameraColorTargetHandle);
        }
        protected override void Dispose(bool disposing) { pass?.Dispose();finishing?.Dispose(); pass = finishing = null; }
        private sealed class Pass : ScriptableRenderPass
        {
            private Material material;
            private RTHandle source, temporary;
            private readonly bool finish;
            public Pass(Shader shader,bool finish=false) {this.finish=finish; if (shader != null) material = CoreUtils.CreateEngineMaterial(shader); }
            public void SetTarget(RTHandle handle) { source = handle; }
            public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData data)
            {
                var descriptor = data.cameraData.cameraTargetDescriptor;
                descriptor.depthBufferBits = 0; descriptor.msaaSamples = 1;
                RenderingUtils.ReAllocateIfNeeded(ref temporary, descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_MZXPostColor");
            }
            public override void Execute(ScriptableRenderContext context, ref RenderingData data)
            {
                if (material == null || source == null || temporary == null) return;
                var component = VolumeManager.instance.stack.GetComponent<OriginalDewPostProcessing>();
                var sharpen=VolumeManager.instance.stack.GetComponent<OriginalSharpen>();
                var refraction=VolumeManager.instance.stack.GetComponent<OriginalRefraction>();
                if(finish)
                {
                    if((sharpen==null || !sharpen.IsActive()) && (refraction==null || !refraction.IsActive()))return;
                    material.SetFloat("_Finishing",1);material.SetFloat("_SharpenAmount",sharpen!=null&&sharpen.IsActive()?sharpen.amount.value:0);material.SetFloat("_SharpenRadius",sharpen?.radius.value??1);material.SetFloat("_SharpenContrast",sharpen?.contrast.value??1);
                    material.SetFloat("_Refraction",refraction!=null&&refraction.IsActive()?refraction.amount.value:0);material.SetTexture("_RefractionNormal",refraction?.normalMap.value??Texture2D.normalTexture);
                }
                else
                {
                if (component == null || !component.IsActive()) return;
                material.SetFloat("_Finishing",0);
                material.SetFloat("_ThicknessMultiplier", component.sobelThickness.value);
                material.SetFloat("_OutlineMultiplier", component.sobelMultiplier.value);
                material.SetFloat("_CartoonOutline", component.cartoonOutline.value);
                material.SetFloat("_VFIntensity", component.vfIntensity.value);
                material.SetVector("_VFRange", component.vfRange.value);
                material.SetFloat("_VFIntensityBottom", component.vfIntensityBottom.value);
                material.SetVector("_VFRangeBottom", component.vfRangeBottom.value);
                material.SetColor("_VFColor", component.vfColor.value);
                material.SetTexture("_VFNoise", component.vfNoise.value != null ? component.vfNoise.value : Texture2D.whiteTexture);
                material.SetVector("_VFNoiseScale", component.vfNoiseScale.value);
                material.SetFloat("_VFNoiseWeight", component.vfNoiseWeight.value);
                material.SetVector("_VFNoiseScroll", component.vfNoiseScroll.value);
                material.SetInt("_VFSteps", Mathf.Clamp(component.vfSteps.value, 1, 32));
                }
                var cmd = CommandBufferPool.Get("MZX Original Fog and Outline");
                try
                {
                    Blitter.BlitCameraTexture(cmd, source, temporary, material, 0);
                    Blitter.BlitCameraTexture(cmd, temporary, source);
                    context.ExecuteCommandBuffer(cmd);
                }
                finally { CommandBufferPool.Release(cmd); }
            }
            public void Dispose() { temporary?.Release(); temporary = null; CoreUtils.Destroy(material); material = null; }
        }
    }
}
