using System;
using UnityEngine;
using CoroutineUtil;
using System.Collections;

using Random = UnityEngine.Random;

namespace WhisperPrototype
{
    using Book;
    using DialogueDemo;

    public class WhisperVocal : MonoBehaviour
    {
        [SerializeField] private VocalConfig_SO vocalConfig;
        [SerializeField] private AudioSource vocalSource;
        [SerializeField] private bool isPredictable;
        [SerializeField] private float readInsert;
        [SerializeField] private Vector2Int noteRange;
        [SerializeField, Range(0, 1)] private float volumeScale;

        private CoroutineExcuter noteVocaler;

        void Awake()
        {
            noteVocaler = new CoroutineExcuter(this);
        }
        void Start()
        {
            BookEvent.E_OnBookRecordDone += VocalNoteHandler;
        }
        void OnDestroy()
        {
            BookEvent.E_OnBookRecordDone -= VocalNoteHandler;
        }

        void VocalNoteHandler(int[] notes)
        {
            noteVocaler.Abort();
            noteVocaler.Excute(coroutinePlayDialogue(notes, vocalConfig, null));
        }

        IEnumerator coroutinePlayDialogue(int[] notes, VocalConfig_SO config, Action callBack)
        {
            int noteFront = 0;

            AudioClip[] clips = config.dialogueClips;
            Vector2 pitchRange = config.pitchRange;
            int noteStack = 0;
            char lastNote = ' ';

            for(int i=0; i<notes.Length; i++)
            {
                //Letter check
                var note = notes[i].ToString()[0];

                if(note!='0')
                {
                    if(noteFront % config.playStep == 0)
                    {
                        //Vocal Logic
                        if(config.stopAudioSource)
                            vocalSource.Stop();
                        
                        AudioClip clip = null;
                        float pitch = 1;

                        //Mirroring letters to pitch and beep
                        if(isPredictable)
                        {
                            int hashCode = note.GetHashCode();
                            if(note == lastNote)
                            {
                                noteStack ++;
                                clip = clips[(hashCode + noteStack*1263) % clips.Length];
                            }
                            else
                            {
                                noteStack = 0;
                                clip = clips[hashCode % clips.Length];
                            }

                            pitch = Mathf.Lerp(pitchRange.x, pitchRange.y, (notes[i] - noteRange.x+0f)/(0f+noteRange.y-noteRange.x));
                        }
                        else
                        {
                            pitch = pitchRange.GetRndValueWithinRange();
                            clip = clips[Random.Range(0, clips.Length)];
                        }
                        vocalSource.pitch = pitch;
                        vocalSource.PlayOneShot(clip, volumeScale);
                    }
                }
                noteFront ++;
                lastNote = note;
                yield return new WaitForSeconds(readInsert);
            }
            callBack?.Invoke();
        }
    }
}