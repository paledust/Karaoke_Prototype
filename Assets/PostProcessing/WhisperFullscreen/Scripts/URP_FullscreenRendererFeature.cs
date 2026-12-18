using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public sealed class URP_FullscreenRendererFeature : ScriptableRendererFeature
{
    #region FEATURE_FIELDS

    [SerializeField] private Material m_Material;
    [SerializeField] private Shader maskShader;

    private CustomPostRenderPass m_FullScreenPass;
    private Material m_maskMaterial;

    #endregion

    #region FEATURE_METHODS

    public override void Create()
    {
        m_maskMaterial = CoreUtils.CreateEngineMaterial(maskShader);
        m_FullScreenPass = new CustomPostRenderPass(name, m_Material, m_maskMaterial);
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (m_Material == null || m_FullScreenPass == null)
            return;

        if (renderingData.cameraData.cameraType == CameraType.Preview || renderingData.cameraData.cameraType == CameraType.Reflection)
            return;

        URP_FullscreenVolumeComponent myVolume = VolumeManager.instance.stack?.GetComponent<URP_FullscreenVolumeComponent>();
        if (myVolume == null || !myVolume.IsActive())
            return;

        m_FullScreenPass.renderPassEvent = RenderPassEvent.AfterRenderingTransparents;
        m_FullScreenPass.ConfigureInput(ScriptableRenderPassInput.None);
        renderer.EnqueuePass(m_FullScreenPass);
    }

    protected override void Dispose(bool disposing)
    {
        // Free the resources the render pass uses.
        CoreUtils.Destroy(m_maskMaterial);
        m_FullScreenPass.Dispose();
        m_maskMaterial = null;
    }

    #endregion

    // Create the custom render pass.
    private class CustomPostRenderPass : ScriptableRenderPass
    {
        #region PASS_FIELDS
        private static readonly int maskTexID = Shader.PropertyToID("_MaskTex");
        private readonly Material m_Material;
        private readonly Material m_maskMat;

        private static readonly MaterialPropertyBlock s_SharedPropertyBlock = new MaterialPropertyBlock();
        private static readonly int kBlitTexturePropertyId = Shader.PropertyToID("_BlitTexture");
        private static readonly int kBlitScaleBiasPropertyId = Shader.PropertyToID("_BlitScaleBias");

        #endregion

	    public static HashSet<WhisperMaskObjectCmd> _glowmaskObjects;

        public CustomPostRenderPass(string passName, Material material, Material maskMaterial)
        {
            // Add a profiling sampler.
            profilingSampler = new ProfilingSampler(passName);
            m_maskMat  = maskMaterial;
            m_Material = material;
            requiresIntermediateTexture = true;
        }

        public void Dispose()
        {
        }

        private class MaskPassData
        {
            public Material mat;
            public TextureHandle target;
            public IEnumerable<WhisperMaskObjectCmd> maskObjects;
        }
        private class MainPassData
        {
            public Material material;
            public TextureHandle mask;
            public TextureHandle inputTexture;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var resourcesData = frameData.Get<UniversalResourceData>();
            var cameraData = frameData.Get<UniversalCameraData>();

            var maskDesc = renderGraph.GetTextureDesc(resourcesData.cameraColor);
            maskDesc.clearColor = Color.black;
            TextureHandle maskTex = renderGraph.CreateTexture(new TextureDesc(maskDesc));
            using (var builder = renderGraph.AddRasterRenderPass<MaskPassData>(passName, out var passData, profilingSampler))
            {
                passData.target = maskTex;
                passData.maskObjects = URP_FullscreenVolumeComponent.glowmaskObjects;
                passData.mat = m_maskMat;

                builder.SetRenderAttachment(maskTex, 0, AccessFlags.Write);
                builder.SetRenderFunc(static (MaskPassData data, RasterGraphContext context) =>
                {
                    foreach(var mask in data.maskObjects)
                    {
                        var renderer = mask.m_Renderer;
                        if(!renderer.isVisible)
                            continue;
                        for(int i=0; i<renderer.sharedMaterials.Length; i++)
                        {
                            mask.OnDraw(context.cmd, data.mat, i);
                            context.cmd.DrawRenderer(mask.m_Renderer, data.mat, i);
                        }
                    }
                });
            }

            using (var builder = renderGraph.AddRasterRenderPass<MainPassData>(passName, out var passData, profilingSampler))
            {
                passData.material = m_Material;
                passData.mask = maskTex;
                TextureHandle destination;

                var cameraColorDesc = renderGraph.GetTextureDesc(resourcesData.cameraColor);
                cameraColorDesc.name = "_CameraColorCustomPostProcessing";
                cameraColorDesc.clearBuffer = false;

                destination = renderGraph.CreateTexture(cameraColorDesc);
                passData.inputTexture = resourcesData.cameraColor;

                builder.UseTexture(passData.inputTexture, AccessFlags.Read);
                builder.UseTexture(maskTex, AccessFlags.Read);
                builder.SetRenderAttachment(destination, 0, AccessFlags.Write);
                builder.SetRenderFunc(static (MainPassData data, RasterGraphContext context) =>
                {
                    s_SharedPropertyBlock.Clear();
                    s_SharedPropertyBlock.SetTexture(kBlitTexturePropertyId, data.inputTexture);
                    s_SharedPropertyBlock.SetTexture(maskTexID, data.mask);
                    s_SharedPropertyBlock.SetVector(kBlitScaleBiasPropertyId, new Vector4(1, 1, 0, 0));

                    URP_FullscreenVolumeComponent myVolume = VolumeManager.instance.stack?.GetComponent<URP_FullscreenVolumeComponent>();
                    if (myVolume != null)
                        s_SharedPropertyBlock.SetFloat("_Intensity", myVolume.intensity.value);

                    context.cmd.DrawProcedural(Matrix4x4.identity, data.material, 0, MeshTopology.Triangles, 3, 1, s_SharedPropertyBlock);
                });

                resourcesData.cameraColor = destination;
            }
        }
    }
}
