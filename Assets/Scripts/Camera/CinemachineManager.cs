using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using WhisperPrototype;

namespace CameraTool
{
    public class CinemachineManager : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera playerCam;
        void Start()
        {
            PlayerWhisperingEvent.E_OnPlayerBeginListen += StartListenHandler;
            PlayerWhisperingEvent.E_OnPlayerStopListen  += StopListenHandler;
        }
        void OnDestroy()
        {
            PlayerWhisperingEvent.E_OnPlayerBeginListen -= StartListenHandler;
            PlayerWhisperingEvent.E_OnPlayerStopListen  -= StopListenHandler;
        }
        void StartListenHandler()
        {
            ZoomPlayerCamera(.2f);
        }
        void StopListenHandler()
        {
            ZoomPlayerCamera(-.2f);
        }
        void ZoomPlayerCamera(float zoomInDegree)
        {
            DOTween.To(()=> playerCam.Lens.OrthographicSize, x=>playerCam.Lens.OrthographicSize = x, playerCam.Lens.OrthographicSize-zoomInDegree, 0.5f);
        }
    }
}