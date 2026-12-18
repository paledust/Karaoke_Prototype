using UnityEngine;
using UnityEngine.UI;

namespace WhisperPrototype.UI
{
    using Book;
    
    public class UI_BookControl : MonoBehaviour
    {
        [Header("Book Control")]
        [SerializeField] private CanvasGroup groupBookOpen;

        void Awake()
        {
        }
        void OnDestroy()
        {
        }
        void HandleNewWhisper(WhisperData_SO whisper)
        {
        }
        void HandleLearningWhisper(WhisperData_SO whisper)
        {
        }
    }
}