using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace WhisperPrototype.UI
{
    
    public class UI_BookControl : MonoBehaviour
    {
        [SerializeField] private Animation bookAnimation;
        private CanvasGroup groupBookHint;
        void Awake()
        {
            groupBookHint = GetComponent<CanvasGroup>();
            bookAnimation.Stop();
            groupBookHint.alpha = 0;
        }
        void Start()
        {
        }
        void OnDestroy()
        {
        }
        void HandleNewWhisper(WhisperData_SO whisper)
        {
            groupBookHint.DOFade(1, 0.5f);
            bookAnimation.Stop();
            bookAnimation.Play();
        }
        void HandleLearningWhisper(WhisperData_SO whisper)
        {
            groupBookHint.DOFade(0, 0.5f);
            bookAnimation.Stop();
        }
    }
}