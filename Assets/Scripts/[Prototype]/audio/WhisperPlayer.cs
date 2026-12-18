using System.Collections;
using CoroutineUtil;
using UnityEngine;

namespace WhisperPrototype
{
    public class WhisperPlayer : MonoBehaviour
    {
        [SerializeField] private WhisperVocal whisperVocal;
        [SerializeField] private Vector2 playingIntersect;
        [SerializeField] private Vector2 durationRange;
        private CoroutineExcuter player;
        private int[] whisperPronounce;

        public void StartPlaying(int[] notes)
        {
            whisperPronounce = notes;
            player = new CoroutineExcuter(this);
            player.Excute(coroutineVocal());
        }

        public void StopPlaying()
        {
            player.Abort();
        }
        
        IEnumerator coroutineVocal()
        {
            float delay = playingIntersect.GetRndValueWithinRange();
            yield return new WaitForSeconds(delay);
            float duration = durationRange.GetRndValueWithinRange();
            whisperVocal.PlayNote(whisperPronounce, durationRange.GetRndValueWithinRange());
            yield return new WaitForSeconds(duration);
            player.Excute(coroutineVocal());
        }
    }
}