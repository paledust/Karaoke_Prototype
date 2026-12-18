using DG.Tweening;
using SimpleAudioSystem;
using UnityEngine;

namespace WhisperPrototype.Statue
{
    public class Statue : MonoBehaviour
    {
        [SerializeField] private AudioSource statueAudio;
        [SerializeField] private WhisperData_SO whisper;
        [SerializeField] private ParticleSystem vfxWhispering;
        
        public void PlayWhisper()
        {
            vfxWhispering.Play();
            AudioManager.Instance.PlaySFX(statueAudio, whisper.GetClipKey(), 1);
        }
        public void AdjustVolume(float targetVolume, float duration)
        {
            statueAudio.DOKill();
            if(duration<=0)
            {
                statueAudio.volume = targetVolume;
                return;
            }
            statueAudio.DOFade(targetVolume, duration);
        }
    }
}