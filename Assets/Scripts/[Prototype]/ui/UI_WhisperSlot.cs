using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace WhisperPrototype.UI
{
    public class UI_WhisperSlot : MonoBehaviour
    {
        [SerializeField] private Image iconWhisper;
        public bool isAssigned {get; private set;} = false;

        public void AssignWhisper(WhisperData_SO whisper)
        {
            isAssigned = true;
            iconWhisper.color = new Color(1,1,1,0);
            iconWhisper.gameObject.SetActive(true);
            iconWhisper.sprite = whisper.GetSymbol();
            iconWhisper.DOKill();
            iconWhisper.DOFade(1, 2f);
        }
        public void TriggerWhisper()
        {
            iconWhisper.transform.localScale = Vector3.one;
            iconWhisper.transform.DOKill();
            iconWhisper.transform.DOPunchScale(Vector3.one * 0.5f, 2f, 1);
        }
    }
}
