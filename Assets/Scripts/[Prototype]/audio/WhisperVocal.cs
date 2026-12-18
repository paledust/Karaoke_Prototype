using System;
using UnityEngine;
using CoroutineUtil;
using System.Collections;

namespace WhisperPrototype
{
    using DialogueDemo;

    public class WhisperVocal : MonoBehaviour
    {
        [SerializeField] private VocalConfig_SO vocalConfig;
        [SerializeField] private AudioSource vocalSource;
        [SerializeField, Range(0, 1)] private float volumeScale;
        private CoroutineExcuter noteVocaler;

        void Awake()
        {
            noteVocaler = new CoroutineExcuter(this);
        }

        public void PlayNote(int[] pronounce, float duration)
        {
            noteVocaler.Abort();
            noteVocaler.Excute(coroutinePlayDialogue(pronounce, vocalConfig, duration));
        }

        IEnumerator coroutinePlayDialogue(int[] pronounce, VocalConfig_SO config, float duration)
        {
            int noteFront = 0;

            AudioClip[] clips = config.dialogueClips;
            Vector2 pitchRange = config.pitchRange;
            float readInsert = duration/(pronounce.Length-1f);

            for(int i=0; i<pronounce.Length; i++)
            {
                //Letter check
                var note = pronounce[i];

                if(note!=0)
                {
                    note -= 1;
                    if(noteFront % config.playStep == 0)
                    {
                        //Vocal Logic
                        if(config.stopAudioSource)
                            vocalSource.Stop();
                        
                        AudioClip clip = null;
                        float pitch = 1;

                        //Mirroring letters to bepp
                        clip = clips[note % clips.Length];
                        pitch = pitchRange.GetRndValueWithinRange();
                        vocalSource.pitch = pitch;
                        vocalSource.PlayOneShot(clip, volumeScale);
                    }
                }
                noteFront ++;
                yield return new WaitForSeconds(readInsert);
            }
        }
    }
}