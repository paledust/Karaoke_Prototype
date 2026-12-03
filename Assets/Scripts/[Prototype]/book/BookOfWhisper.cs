using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WhisperPrototype.Book
{
    public class BookOfWhisper : MonoBehaviour
    {
        [SerializeField] private PlayerInputControl playerInput;
        [SerializeField] private BookWhisperDisplayer bookWhisperDisplayer;
        [SerializeField] private BookWhisperRecorder bookWhisperRecorder;

        [Header("Book Open")]
        [SerializeField] private Animation animeBook;
        private const string ANIME_OPEN_KEY = "book_open";
        private const string ANIME_CLOSE_KEY = "book_close";

        public async UniTask OpenBook(WhisperWordData_SO newWhisper)
        {
            gameObject.SetActive(true);
            animeBook.Play(ANIME_OPEN_KEY);

            bool isLearningWhisper = newWhisper!=null;
            bookWhisperDisplayer.CleanUp();
            if(isLearningWhisper)
                bookWhisperDisplayer.PrepareForNewWhisper(newWhisper);
            
            playerInput.LockMovement();
            await UniTask.WaitForSeconds(animeBook[ANIME_OPEN_KEY].length);
        }
        public async UniTask CloseBook()
        {
            animeBook.Play(ANIME_CLOSE_KEY);
            await UniTask.WaitForSeconds(animeBook[ANIME_CLOSE_KEY].length);
            gameObject.SetActive(false);
            bookWhisperDisplayer.CleanUp();
            playerInput.UnlockMovement();
        }
        public void StartBookRecording()
        {
            bookWhisperDisplayer.StartWhisperingHandler();
            bookWhisperRecorder.StartRecording();
        }
        public void StopBookRecording()
        {
            bookWhisperDisplayer.StopWhisperingHandler();
            BookEvent.Call_OnBookRecordDone(bookWhisperRecorder.StopRecording());

        }
    }
}
