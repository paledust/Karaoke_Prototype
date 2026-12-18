using UnityEngine;

namespace WhisperPrototype
{
    public interface IListenable
    {
        public WhisperData_SO listenedWhisper{get;}
        void OnListenableInRange();
        void OnListenableOutOfRange();
        void OnListenableBeenListened();
    }

    public class PlayerListenHandler : MonoBehaviour
    {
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
        public WhisperData_SO GetCurrentListeningWhisper()
        {
            if(currentListenable!=null)
            {
                return currentListenable.listenedWhisper;
            }
            else
                return null;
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
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}