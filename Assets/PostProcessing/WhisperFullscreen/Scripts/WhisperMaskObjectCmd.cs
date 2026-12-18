using UnityEngine;
using UnityEngine.Rendering;

public class WhisperMaskObjectCmd : MonoBehaviour
{
	public Renderer m_Renderer{get; protected set;}
	public virtual void OnDraw(RasterCommandBuffer cmd, Material drawMat, int subIndex=0){}
	void OnEnable()
	{
		m_Renderer = GetComponent<Renderer>();
		URP_FullscreenVolumeComponent.RegisterMask(this);
	}
    void OnDisable(){
		URP_FullscreenVolumeComponent.UnregisterMask(this);
    }
}