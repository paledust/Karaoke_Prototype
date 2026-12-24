using Simple_HUD;
using UnityEngine;

namespace WhisperPrototype
{
    public class HUD_Operation : MonoBehaviour, IHUD
    {
        public void Init()
        {
            gameObject.SetActive(true);
        }
        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
