using System.Collections;
using DG.Tweening;
using SimpleAudioSystem;
using UnityEngine;

namespace WhisperPrototype.Book
{
    public class BookWhisperDisplayer : MonoBehaviour
    {
        [SerializeField] private ParticleSystem vfxWhispering;
        [SerializeField] private SpriteRenderer whisperRenderer;
        [SerializeField] private PerRenderWhisper perRenderWhisper;
        [SerializeField] private GameObject hintTxt;

        [Header("Unlock Whisper Audio")]
        [SerializeField] private AudioData_SO sfxWhisperAppear;
        private WhisperData_SO checkingWhisper;

        public void CleanUp()
        {
            vfxWhispering.gameObject.SetActive(false);
            whisperRenderer.gameObject.SetActive(false);
            hintTxt.SetActive(false);
        }
        public void PrepareForNewWhisper(WhisperData_SO newWhisper)
        {
            vfxWhispering.gameObject.SetActive(true);
            whisperRenderer.gameObject.SetActive(true);
            hintTxt.SetActive(true);
            checkingWhisper = newWhisper;
            whisperRenderer.sprite = newWhisper.GetIcon();
            perRenderWhisper.dissolveStart = 0;
        }

        public void DisplayWhisperPainting(int[] notes)
        {
            perRenderWhisper.dissolveStart = 0;
            AudioManager.Instance.PlaySFX(sfxWhisperAppear.name, 1);
            DOTween.To(()=>perRenderWhisper.dissolveStart, x=>perRenderWhisper.dissolveStart = x, 1, 3f)
                    .SetEase(Ease.OutQuad)
                    .OnComplete(()=>StartCoroutine(coroutineFinishLearning(notes)));
        }
        IEnumerator coroutineFinishLearning(int[] notes)
        {
            WhisperingManager.Instance.UnlockWhisper(checkingWhisper, notes);
            yield return new WaitForSeconds(0.5f);
            yield return GetComponent<BookOfWhisper>().CloseBook();
            yield return new WaitForSeconds(0.5f);
            PlayerWhisperingEvent.Call_OnPlayerEndLeanredNewWhisper(checkingWhisper);
            checkingWhisper = null;
        }
    }
}