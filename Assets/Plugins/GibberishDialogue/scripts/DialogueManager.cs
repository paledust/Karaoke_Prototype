using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DialogueDemo
{
    using Random = UnityEngine.Random;

    public class DialogueManager : MonoBehaviour
    {
        [SerializeField] private float readInsert = 0.2f;

        [Header("Speaker")]
        [SerializeField] private AudioSource dialogueAudio;
        [SerializeField] private VocalConfig_SO defaultConfig;
        [SerializeField] private VocalConfig_SO[] vocalConfigs;
        [SerializeField] public bool makePredicatable;

        [Header("Display")]
        [SerializeField] private TextMeshPro dialogueDisplay;
        [SerializeField] private Color[] speakerColors;

        [Header("Dialogue")]
        [SerializeField] private TextAsset dialogueText;
        [SerializeField] private InputAction nextDialogueAction;

        private Dictionary<string, Color> dictSpeakerTextColor;
        private Dictionary<string, VocalConfig_SO> dictSpeakerConfig;
        private Dialogue[] dialogues;
        private int dialogueTrack = 0;
        private int registerSpeaker = 0;
        private bool isPlaying = false;

        void Awake()
        {
            dialogues = DialogueParser.ParseDialogue(dialogueText);
            dialogueDisplay.text = "...";
            dictSpeakerTextColor = new Dictionary<string, Color>();

            //Config Init
            dictSpeakerConfig = new Dictionary<string, VocalConfig_SO>();
            foreach(var config in vocalConfigs)
                dictSpeakerConfig.Add(config.GetVocalID(), config);

            registerSpeaker = 0;
        }
        void Start()
        {
            nextDialogueAction.performed += NextDialogueHandler;
            nextDialogueAction.Enable();
        }
        void OnDestroy()
        {
            nextDialogueAction.performed -= NextDialogueHandler;
            nextDialogueAction.Disable();
        }

        void NextDialogueHandler(InputAction.CallbackContext context)
        {
            if(dialogues!=null && !isPlaying)
            {
                //Play Dialogue
                isPlaying = true;
                var dialogue = dialogues[dialogueTrack];
                dialogueDisplay.text = dialogue.content;

                //Set Color
                if(!dictSpeakerTextColor.ContainsKey(dialogue.speakerID))
                {
                    dictSpeakerTextColor.Add(dialogue.speakerID, speakerColors[registerSpeaker]);
                    registerSpeaker = (registerSpeaker+1)%speakerColors.Length;
                }
                dialogueDisplay.color = dictSpeakerTextColor[dialogue.speakerID];

                //Choose Config
                var config = defaultConfig;
                if(dictSpeakerConfig.ContainsKey(dialogue.speakerID))
                    config = dictSpeakerConfig[dialogue.speakerID];
                //Play Vocal with text
                StartCoroutine(coroutinePlayDialogue(dialogues[dialogueTrack], config, () =>
                {
                    dialogueTrack ++;
                    if(dialogueTrack>=dialogues.Length)
                    {
                        dialogueDisplay.text = string.Empty;
                        dialogueTrack = 0;
                    }
                    isPlaying = false;
                }));
            }
        }
        IEnumerator coroutinePlayDialogue(Dialogue dialogue, VocalConfig_SO config, Action callBack)
        {
            string content = dialogue.content;
            dialogueDisplay.maxVisibleCharacters = 0;

            AudioClip[] clips = config.dialogueClips;
            Vector2 pitchRange = config.pitchRange;

            for(int i=0; i<content.Length; i++)
            {
                //Letter check
                if(char.IsLetterOrDigit(content[i]))
                {
                    if(dialogueDisplay.maxVisibleCharacters % config.playStep == 0)
                    {
                        //Vocal Logic
                        if(config.stopAudioSource)
                            dialogueAudio.Stop();
                        
                        AudioClip clip = null;
                        float pitch = 1;

                        //Mirroring letters to pitch and beep
                        if(makePredicatable)
                        {
                            int hashCode = content[i].GetHashCode();
                            clip = clips[hashCode % clips.Length];

                            int minPitchInt = (int)(pitchRange.x * 100);
                            int maxPitchInt = (int)(pitchRange.y * 100);
                            int pitchRangeInt = maxPitchInt - minPitchInt;
                            if(pitchRangeInt != 0)
                            {
                                int predictablePitchInt = (hashCode % pitchRangeInt) + minPitchInt;
                                pitch = predictablePitchInt / 100f;
                            }
                            else
                            {
                                pitch = pitchRange.x;
                            }
                        }
                        else
                        {
                            pitch = pitchRange.GetRndValueWithinRange();
                            clip = clips[Random.Range(0, clips.Length)];
                        }
                        dialogueAudio.pitch = pitch;
                        dialogueAudio.PlayOneShot(clip);
                    }
                }
                dialogueDisplay.maxVisibleCharacters ++;
                yield return new WaitForSeconds(readInsert);
            }
            callBack?.Invoke();
        }
    }
}