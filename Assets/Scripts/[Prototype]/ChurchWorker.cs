using UnityEngine;
using Simple_HUD;

namespace WhisperPrototype
{
    public class ChurchWorker : MonoBehaviour, IListenable
    {
        [Header("Whisper")]
        [SerializeField] private WhisperPlayer whisperPlayer;
        [SerializeField] private WhisperData_SO whisperData;

        [Header("HUD")]
        [SerializeField] private HUD_Icon iconPrefab;
        [SerializeField] private Transform root;

        WhisperData_SO IListenable.listenedWhisper => whisperData;

        private HUD_Icon listenIcon;

        void Start()
        {
            whisperPlayer.StartPlaying(WhisperParser.ParseWhisper(whisperData.GetPronounce()));
        }
        void OnTriggerEnter(Collider other)
        {
            if(other.CompareTag("Player"))
            {
                //Interaction Begin
                var playerListenHandler = other.GetComponent<PlayerListenHandler>();
                if(playerListenHandler!=null)
                    playerListenHandler.HandleListenableInRange(this);
            }
        }
        void OnTriggerExit(Collider other)
        {
            if(other.CompareTag("Player"))
            {
                //Interaction End
                var playerListenHandler = other.GetComponent<PlayerListenHandler>();
                if(playerListenHandler!=null)
                    playerListenHandler.HandleListenableOutOfRange(this);
            }
        }
        void IListenable.OnListenableBeenListened()
        {
            listenIcon.FadeOutIcon(.5f);
        }
        void IListenable.OnListenableInRange()
        {
            //Switch Icon
            if(listenIcon==null)
            {
                if(HUDManager.Instance.TryGetHUDComponent<HUD_IconComponent>(out var hud_component))
                {
                    listenIcon = hud_component.PopIconAtWorldPos(root.position, root.gameObject, iconPrefab);
                }
            }
            listenIcon.FadeInIcon(.5f);
        }
        void IListenable.OnListenableOutOfRange()
        {
            //Switch Icon
            if(listenIcon!=null)
            {
                listenIcon.FadeOutIcon(.5f);
            }
        }
    }
}
