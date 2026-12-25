using Simple_HUD;
using UnityEngine;

namespace WhisperPrototype
{
    public interface IListenable
    {
        public WhisperData_SO listenedWhisper{get;}
        void OnListenableInRange();
        void OnListenableOutOfRange();
        void OnListenableBeenListened();
        void OnListenableStopListened();
    }

    public class PlayerListenHandler : MonoBehaviour
    {
        [SerializeField] private Transform hud_root;
        private IListenable currentListenable = null;
        public void HandleListenableInRange(IListenable listenable)
        {
            currentListenable = listenable;
            listenable.OnListenableInRange();
            PlayerWhisperingEvent.Call_OnWhisperDetected(true);
        }
        public void HandleListenableOutOfRange(IListenable listenable)
        {
            currentListenable = null;
            listenable.OnListenableOutOfRange();
            PlayerWhisperingEvent.Call_OnWhisperDetected(false);
        }
        public void CheckCurrentListenable()
        {
            if(currentListenable!=null)
            {
                currentListenable.OnListenableInRange();
                PlayerWhisperingEvent.Call_OnWhisperDetected(true);
            }
        }
        public bool TryListenToWhisper()
        {
            if(currentListenable!=null)
            {
                currentListenable.OnListenableBeenListened();
                HUDManager.Instance.GetHUDComponent<HUD_Operation_Component>().Call_HUD_Operation(hud_root.position);
                return true;
            }
            return false;
        }
        public bool TryStopListen()
        {
            if(currentListenable!=null)
            {
                HUDManager.Instance.GetHUDComponent<HUD_Operation_Component>().Close_HUD_Operation();
                currentListenable.OnListenableStopListened();
                return true;
            }
            return false;
        }
        public IListenable GetCurrentlistenable() => currentListenable;
    }
}