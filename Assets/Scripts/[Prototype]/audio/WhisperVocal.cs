using UnityEngine;
using CoroutineUtil;

namespace WhisperPrototype
{
    using System.Collections;
    using AudioAnalysis;
    using Book;
    using SimpleAudioSystem;

    public class WhisperVocal : MonoBehaviour
    {
        [SerializeField] private float speekSpeed;
        [SerializeField] private float noteDuration;
        [SerializeField] private AudioData_SO vocalData;
        [SerializeField] private AudioSource vocalSource;

        private CoroutineExcuter noteVocaler;
        private bool isVocaling;
        private float vocalTimer;
        void Awake()
        {
            noteVocaler = new CoroutineExcuter(this);
        }
        void Start()
        {
            BookEvent.E_OnBookRecordDone += VocalNoteHandler;
        }
        void Update()
        {
            if(isVocaling)
            {
                vocalTimer += Time.deltaTime * speekSpeed;
                if(vocalTimer>=1)
                {
                    vocalTimer = 0;
                    AudioManager.Instance.PlaySFX(vocalSource, vocalData.name, 1);
                }
            }
        }
        void OnDestroy()
        {
            BookEvent.E_OnBookRecordDone -= VocalNoteHandler;
        }

        void VocalNoteHandler(int[] notes)
        {
            noteVocaler.Abort();
            noteVocaler.Excute(coroutineNoteVocal(notes));
        }
        IEnumerator coroutineNoteVocal(int[] notes)
        {
            isVocaling = true;
            float REF_FREQ = AudioAnalyzer.RawNoteToFreq(41);
            foreach(var note in notes)
            {
                vocalSource.pitch = Mathf.Clamp(AudioAnalyzer.RawNoteToFreq(note)/REF_FREQ, 0.8f, 1.5f);
                yield return new WaitForSeconds(noteDuration);
            }
            isVocaling = false;
            yield return null;
        }
    }
}