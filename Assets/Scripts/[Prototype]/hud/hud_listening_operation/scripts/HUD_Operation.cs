using DG.Tweening;
using Simple_HUD;
using UnityEngine;

namespace WhisperPrototype
{
    public class HUD_Operation : MonoBehaviour, IHUD
    {
        [SerializeField] private CanvasGroup canvasGroup;
        void Awake()
        {
            canvasGroup.alpha = 0;
        }
        public void Init()
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(1, 0.5f);
        }
        public void Hide()
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(0, 0.5f);
        }
    }
}
