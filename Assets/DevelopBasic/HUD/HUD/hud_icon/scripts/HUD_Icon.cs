using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Simple_HUD
{
    public class HUD_Icon : MonoBehaviour, IHUD
    {
        public class HUD_Icon_Param : HUD_Param
        {
            internal Sprite iconSprite;
            internal GameObject parent;
            internal bool lockToRoot = true;
        }
        [SerializeField] private Image imgIcon;

        private bool lockToRoot = false;
        private CanvasGroup canvasGroup;
        private Transform parentRoot;

        public void Init(Sprite iconSprite, GameObject parent, bool lockToRoot = true)
        {
            if(iconSprite != null)
                imgIcon.sprite = iconSprite;
                
            canvasGroup.alpha = 0;
            this.parentRoot = parent.transform;
            this.lockToRoot = lockToRoot;
        }
        void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }
        void Update()
        {
            if(parentRoot != null && lockToRoot)
            {
                transform.localPosition = HUDManager.Instance.WorldToHUDPoint(parentRoot.position);
            }
        }
        public void FadeInIcon(float duration)
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(1, duration);
        }
        public void FadeOutIcon(float duration)
        {
            canvasGroup.DOKill();
            canvasGroup.DOFade(0, duration);
        }
    }
}