using System.Collections;
using Cysharp.Threading.Tasks;
using Febucci.UI;
using TMPro;
using UnityEngine;

namespace WhisperPrototype.Book
{
    public class BookOfWhisper : MonoBehaviour
    {
        [SerializeField] private BookWhisperDisplayer bookWhisperDisplayer;
        [SerializeField] private BookWhisperRecorder bookWhisperRecorder;

        [Header("Book Open")]
        [SerializeField] private Animation animeBook;

        [Header("Whisper Description")]
        [SerializeField] private TextMeshPro text_desc;
        [SerializeField] private TextAnimator_TMP txt_desc_animator;
        [SerializeField] private TextMeshPro text_desc_gold;

        private const string ANIME_OPEN_KEY = "book_open";
        private const string ANIME_CLOSE_KEY = "book_close";

        public async UniTask OpenBook(WhisperData_SO newWhisper)
        {
            gameObject.SetActive(true);
            if(newWhisper != null)
            {
                var content = newWhisper.GetPronounce();
                content = content.Replace(" ", "...");
                content = content.Replace('.', ' ');
                text_desc.text = content;
                text_desc_gold.text = content;

                bookWhisperDisplayer.CleanUp();
                bookWhisperDisplayer.PrepareForNewWhisper(newWhisper);
            }
            else
            {
                bookWhisperDisplayer.CleanUp();
                text_desc.text = string.Empty;
                text_desc_gold.text = string.Empty;
            }

            animeBook.Play(ANIME_OPEN_KEY);
            await UniTask.WaitForSeconds(animeBook[ANIME_OPEN_KEY].length);
            if(newWhisper!=null)
                StartCoroutine(coroutineTextDisplay());
        }
        public async UniTask CloseBook()
        {
            animeBook.Play(ANIME_CLOSE_KEY);
            await UniTask.WaitForSeconds(animeBook[ANIME_CLOSE_KEY].length);
            gameObject.SetActive(false);
            bookWhisperDisplayer.CleanUp();
        }
        public void StartBookRecording()
        {
            bookWhisperRecorder.StartRecording();
        }
        public void StopBookRecording()
        {
            int[] notes = bookWhisperRecorder.StopRecording();
            if(notes!=null)
            {
                bookWhisperDisplayer.DisplayWhisperPainting(notes);
            }
        }
        IEnumerator coroutineTextDisplay()
        {
            txt_desc_animator.maxVisibleCharacters = 0;
            yield return new WaitForSeconds(.5f);
            for(int i=0; i<text_desc.text.Length; i++)
            {
                txt_desc_animator.maxVisibleCharacters ++;
                yield return new WaitForSeconds(0.05f);
            }
        }
    }
}
