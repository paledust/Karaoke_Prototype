using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[VolumeComponentMenu("Post-processing Custom/URP_Fullscreen")]
[VolumeRequiresRendererFeatures(typeof(URP_FullscreenRendererFeature))]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
[DisplayInfo(name = "URP_Fullscreen")]
public sealed class URP_FullscreenVolumeComponent : VolumeComponent, IPostProcessComponent
{
    [Tooltip("Enter the description for the property that is shown when hovered")]
    public ClampedFloatParameter intensity = new ClampedFloatParameter(1f, 0f, 1f);

#region Glow Control
	public static HashSet<WhisperMaskObjectCmd> glowmaskObjects{get; private set;} = new HashSet<WhisperMaskObjectCmd>();
	public static void RegisterMask(WhisperMaskObjectCmd glowMask)=>glowmaskObjects.Add(glowMask);
	public static void UnregisterMask(WhisperMaskObjectCmd glowMask)=>glowmaskObjects.Remove(glowMask);
#endregion
    // Optional: Implement the IsActive() method of the IPostProcessComponent interface, and get the intensity value.
    public bool IsActive() => intensity.GetValue<float>() > 0.0f;
}
