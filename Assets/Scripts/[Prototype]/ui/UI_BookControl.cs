using UnityEngine;
using UnityEngine.UI;

namespace WhisperPrototype.UI
{
    using Book;
    
    public class UI_BookControl : MonoBehaviour
    {
        [Header("Book Control")]
        [SerializeField] private BookOfWhisper book;
        [SerializeField] private Button btnBookOpen;
        [SerializeField] private Button btnBookClose;
        [SerializeField] private CanvasGroup groupBookOpen;
        private CanvasGroup canvasGroup;
        private WhisperData_SO pendingWhisper;

        void Start()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            btnBookOpen.onClick.AddListener(BtnOpenBook);
            btnBookClose.onClick.AddListener(BtnCloseBook);

            PlayerWhisperingEvent.E_OnPlayerHearingNewWhisper += HandleNewWhisper;
            PlayerWhisperingEvent.E_OnPlayerEndLeanredNewWhisper += HandleLearningWhisper;
        }
        void OnDestroy()
        {
            btnBookOpen.onClick.RemoveListener(BtnOpenBook);
            btnBookClose.onClick.RemoveListener(BtnCloseBook);

            PlayerWhisperingEvent.E_OnPlayerHearingNewWhisper -= HandleNewWhisper;
            PlayerWhisperingEvent.E_OnPlayerEndLeanredNewWhisper -= HandleLearningWhisper;
        }
        void HandleNewWhisper(WhisperData_SO whisper)
        {
            pendingWhisper = whisper;
        }
        void HandleLearningWhisper(WhisperData_SO whisper)
        {
            pendingWhisper = null;
            btnBookClose.gameObject.SetActive(false);
            btnBookOpen.gameObject.SetActive(true);
            canvasGroup.interactable = true;
        }
        async void BtnOpenBook()
        {
            canvasGroup.interactable = false;
            await book.OpenBook(pendingWhisper);
            pendingWhisper = null;
            groupBookOpen.gameObject.SetActive(false);
            btnBookClose.gameObject.SetActive(true);
            canvasGroup.interactable = true;
        }
        async void BtnCloseBook()
        {
            canvasGroup.interactable = false;
            await book.CloseBook();
            btnBookClose.gameObject.SetActive(false);
            groupBookOpen.gameObject.SetActive(true);
            canvasGroup.interactable = true;
        }
    }
}