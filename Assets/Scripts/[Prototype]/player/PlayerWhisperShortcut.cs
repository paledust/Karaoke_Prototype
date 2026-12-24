using System.Collections;
using SimpleAudioSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WhisperPrototype
{
    public class PlayerWhisperShortcut : MonoBehaviour
    {
        [SerializeField] private WhisperHandler whisperHandler;

        [Header("Animation")]
        [SerializeField] private Animator playerAnime;
        [SerializeField] private Renderer spineRenderer;
        [SerializeField] private Renderer actionRenderer;

        [Header("Vocal")]
        [SerializeField] private AudioSource vocalSource;

        [Header("VFX")]
        [SerializeField] private ParticleSystem m_voice;

        private const string ANIM_WHISPER_BOOL = "IsChanting";
        
        void Update()
        {
            if(Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                CastWhisperShortcut(0);
                return;
            }
            if(Keyboard.current.digit2Key.wasPressedThisFrame)
            {
                CastWhisperShortcut(1);
                return;
            }
            if(Keyboard.current.digit3Key.wasPressedThisFrame)
            {
                CastWhisperShortcut(2);
                return;
            }
        }
        void CastWhisperShortcut(int index)
        {
            if(WhisperingManager.IsWhisperValidAt(index))
            {
                var whisper = WhisperingManager.GetLearnedWhisper(index);
                StartCoroutine(coroutineCastWhisper(whisper));
                PlayerWhisperingEvent.Call_OnPlayerUseWhisperAtIndex(index);
                //@Prototype code
                AudioManager.Instance.PlaySFX(vocalSource, "sfxgroup_comfort_maie",1);
                AudioManager.Instance.PlayGodSFX(whisper.whisperClip, 1);
            }
        }
        IEnumerator coroutineCastWhisper(Whisper whisper)
        {
            playerAnime.SetBool(ANIM_WHISPER_BOOL, true);
            spineRenderer.enabled = false;
            actionRenderer.enabled = true;
            m_voice.Play();

            yield return new WaitForSeconds(whisper.whisperLength);

            playerAnime.SetBool(ANIM_WHISPER_BOOL, false);
            spineRenderer.enabled = true;
            actionRenderer.enabled = false;
            m_voice.Stop();

            whisperHandler.TryCastWhisper(whisper.whisperKey);
        }
    }
}
