using System.Collections;
using CoroutineUtil;
using UnityEngine;
using SimpleAudioSystem;
using Febucci.UI;
using TMPro;

namespace WhisperPrototype
{
    public class WhisperPlayer : MonoBehaviour
    {
        [SerializeField] private Vector2 playingIntersect;
        [SerializeField] private AudioData_SO whisperSFX;

        [Header("Text Animate")]
        [SerializeField] private TextAnimator_TMP tmp_animator;
        private TextMeshPro tmp;
        private CoroutineExcuter player;
        private CoroutineExcuter textDisplayer;
        private AudioSource whisperAudio;

        void Awake()
        {
            whisperAudio = GetComponent<AudioSource>();
            tmp = tmp_animator.GetComponent<TextMeshPro>();
            tmp_animator.maxVisibleCharacters = 0;
        }

        public void StartPlaying(string whisperPronounces)
        {
            tmp_animator.SetText(whisperPronounces);
            tmp_animator.maxVisibleCharacters = 0;
            player = new CoroutineExcuter(this);
            textDisplayer = new CoroutineExcuter(this);
            player.Excute(coroutineVocal(WhisperParser.ParseWhisper(whisperPronounces)));
        }

        public void StopPlaying()
        {
            player.Abort();
            textDisplayer.Abort();
        }
        
        IEnumerator coroutineVocal(string[] codes)
        {
            float delay = playingIntersect.GetRndValueWithinRange();
            yield return new WaitForSeconds(delay);
            var clip = AudioManager.Instance.PlaySFX(whisperAudio, whisperSFX.name, 1);
            if(tmp.enabled)
                textDisplayer.Excute(coroutineTextDisplay(codes, clip.length));
            yield return new WaitForSeconds(clip.length);
            player.Excute(coroutineVocal(codes));
        }
        IEnumerator coroutineTextDisplay(string[] codes, float length)
        {
            float intersect = length/codes.Length;
            for(int i=0; i<codes.Length; i++)
            {
                tmp_animator.maxVisibleCharacters += codes[i].Length+1;
                yield return new WaitForSeconds(intersect);
            }
            yield return new WaitForSeconds(1);
            if(tmp.enabled)
                PlayerWhisperingEvent.Call_OnHearNewWhisperKey();
            tmp_animator.maxVisibleCharacters = 0;
        }
    }
}