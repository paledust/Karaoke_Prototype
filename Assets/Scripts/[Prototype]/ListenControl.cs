using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

namespace WhisperPrototype
{
    public class ListenControl : MonoBehaviour
    {
        [SerializeField] private Volume whisperModeVolume;
        [SerializeField] private Volume whisperUIVolume;
        [SerializeField] private ParticleSystem vfx_whisper_detected;
        private Sequence whisperSeq;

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
        Sequence FadeVolume(float targetValue, float duration)
        {
            if(whisperSeq == null)
            {
                whisperSeq = DOTween.Sequence();
            }
            whisperSeq.Kill();
            whisperSeq.Append(DOTween.To(()=>whisperModeVolume.weight, x=>whisperModeVolume.weight=x, targetValue, duration))
                      .Append(DOTween.To(()=>whisperUIVolume.weight, x=>whisperUIVolume.weight=x, targetValue, duration));
            return whisperSeq;
        }
    }
}