using UnityEngine;
using Simple_HUD;
using DG.Tweening;
using System;
using TMPro;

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

        [Header("Voice Control")]
        [SerializeField] private AudioSource voiceSource;
        [SerializeField] private AudioLowPassFilter lowPassFilter;

        [Header("Text Display")]
        [SerializeField] private TextMeshPro txtDisplayer;

        WhisperData_SO IListenable.listenedWhisper => whisperData;

        private float startVolume;
        private float startLowPass;
        private HUD_Icon listenIcon;

        void Start()
        {
            whisperPlayer.StartPlaying(whisperData.GetPronounce());
            startLowPass = lowPassFilter.cutoffFrequency;
            startVolume = voiceSource.volume;
            txtDisplayer.enabled = false;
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
        void IListenable.OnListenableStopListened()
        {
            FadeVoice(false, 1);
            txtDisplayer.enabled = false;
        }
        void IListenable.OnListenableBeenListened()
        {
            listenIcon.FadeOutIcon(.5f);
            FadeVoice(true, 1);
            txtDisplayer.enabled = true;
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
        Tween FadeVoice(bool isClear, float duration)
        {
            this.DOKill();
            float targetVolume = isClear?.5f:startVolume;
            float targetCutoff = isClear?5000:startLowPass;
            voiceSource.DOFade(targetVolume, duration).SetId(this);
            return DOTween.To(()=>lowPassFilter.cutoffFrequency, x => lowPassFilter.cutoffFrequency = x, targetCutoff, 1).SetId(this);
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
