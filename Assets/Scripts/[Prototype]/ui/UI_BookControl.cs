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
            PlayerWhisperingEvent.E_OnHearNewWhisperKey += HandleNewWhisper;
        }
        void OnDestroy()
        {
            PlayerWhisperingEvent.E_OnHearNewWhisperKey -= HandleNewWhisper;
        }
        void HandleNewWhisper()
        {
            groupBookHint.DOFade(1, 0.5f);
            bookAnimation.Stop();
            bookAnimation.Play();
        }
    }
}