using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

namespace WhisperPrototype
{
    public class ListenControl : MonoBehaviour
    {
        [SerializeField] private Volume whisperModeVolume;
        [SerializeField] private ParticleSystem vfx_whisper_detected;

        void Awake()
        {
            PlayerWhisperingEvent.E_OnPlayerBeginListen += BeginListenHandler;
            PlayerWhisperingEvent.E_OnPlayerStopListen += StopListenHandler;
            PlayerWhisperingEvent.E_OnWhisperDetected += WhisperDetectedHandler;
        }
        void OnDestroy()
        {
            PlayerWhisperingEvent.E_OnPlayerBeginListen -= BeginListenHandler;
            PlayerWhisperingEvent.E_OnPlayerStopListen -= StopListenHandler;
            PlayerWhisperingEvent.E_OnWhisperDetected -= WhisperDetectedHandler;
        }
        void WhisperDetectedHandler(bool isDetected)
        {
            if(isDetected)
                vfx_whisper_detected.Play();
            else
                vfx_whisper_detected.Stop();
        }
        void BeginListenHandler()
        {
            FadeVolume(1, 0.5f);
        }
        void StopListenHandler()
        {
            FadeVolume(0, 0.5f);
        }
        Tween FadeVolume(float targetValue, float duration)
        {
            DOTween.Kill(this);
            return DOTween.To(()=>whisperModeVolume.weight, x=>whisperModeVolume.weight=x, targetValue, duration).SetId(this);
        }
    }
}