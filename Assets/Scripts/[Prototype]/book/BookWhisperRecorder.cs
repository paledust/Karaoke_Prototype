using System.Collections.Generic;
using AudioAnalysis;
using Febucci.UI;
using TMPro;
using UnityEngine;

namespace WhisperPrototype.Book
{
    public class BookWhisperRecorder : MonoBehaviour
    {
        private enum NoteRecordingState
        {
            Pending = 0,
            Recording = 1,
        }
        [SerializeField] private AudioAnalyzer audioAnalyzer;
        [SerializeField] private float volumeGate;
        [SerializeField] private float sampleRate;
        [SerializeField] private float maxSilenceTolerence;
        [SerializeField, ShowOnly] private NoteRecordingState recordingState;

        [Header("Text Appear")]
        [SerializeField] private TextAnimator_TMP txtAnimator;
        [SerializeField] private TextMeshPro txt;

        private AudioSource recordingSource;
        private string device;
        private float recordTimer;
        private float silenceTimer;
        private List<int> listNotes;
        
        
        void Awake()
        {
            listNotes = new List<int>();
            recordingState = NoteRecordingState.Pending;
            recordingSource = audioAnalyzer.m_targetAudio;
        }
        void OnEnable()
        {
            txtAnimator.maxVisibleCharacters = 0;
            txt.enabled = false;
        }
        void Start()
        {
            txtAnimator.maxVisibleCharacters = 0;
            txt.enabled = false;
        }

        void Update()
        {
            switch(recordingState)
            {
                case NoteRecordingState.Pending:
                    if(audioAnalyzer.m_volumeLevel > volumeGate)
                    {
                        // Enter Note Recording
                        recordingState = NoteRecordingState.Recording;
                        recordTimer = 0;

                        return;
                    }
                    return;
                case NoteRecordingState.Recording:
                    recordTimer += Time.deltaTime;
                    if(!txt.enabled)
                        txt.enabled = true;
                    if(recordTimer >= 1f/sampleRate)
                    {
                        listNotes.Add(audioAnalyzer.m_smoothRawPitch);
                        txtAnimator.maxVisibleCharacters ++;
                        recordTimer = 0;
                    }

                    if(audioAnalyzer.m_volumeLevel < volumeGate)
                    {
                        silenceTimer += Time.deltaTime;
                        if(silenceTimer > maxSilenceTolerence)
                        {
                            recordingState = NoteRecordingState.Pending;
                            return;
                        }
                    }
                    else
                    {
                        silenceTimer = 0;
                    }

                    return;
            }
        }

        #region Recording
        public void StartRecording()
        {
            recordingSource.Stop();
            var recordingClip = RecordManager.Instance.BeginRecording(10);
            while (!(Microphone.GetPosition(device) > 0.02f)) {}
            recordingSource.clip = recordingClip;
            recordingSource.loop = true;
            recordingSource.Play();

            // Reset State
            if(recordingState != NoteRecordingState.Pending)
                recordingState = NoteRecordingState.Pending;

            txtAnimator.maxVisibleCharacters = 0;
        }
        public int[] StopRecording()
        {
            recordingSource.Stop();
            RecordManager.Instance.StopRecording();
            if(listNotes!=null || listNotes.Count>0)
            {
                var pendingNotes = listNotes.ToArray();
                listNotes.Clear();

                if(txtAnimator.maxVisibleCharacters >= txtAnimator.CharactersCount)
                {
                    return pendingNotes;
                }
                return null;
            }
            else
            {
                listNotes.Clear();
                return null;
            }
        }
        #endregion

        #region Debug
        public List<int> GetNotes()=>listNotes;
        #endregion
    }
}
