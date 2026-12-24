using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using SimpleSaveSystem;
using UnityEngine;
using UnityEngine.Networking;

namespace WhisperPrototype
{
    public class WhisperingManager : Singleton<WhisperingManager>, ISaveable
    {
        [SerializeField, ShowOnly] private string byteGuid = Guid.NewGuid().ToString();
        [SerializeField] private WhisperDataCollection_SO whisperWordsCollection;
        [SerializeField] private VoiceSpectrumData_SO whisperSpectrum;
        [SerializeField] private Vector2 volumeRange;
        [SerializeField] private bool includeDeviation;
        [SerializeField] private int octave;

        private List<Whisper> learnedWhisper;
        private Dictionary<string, AudioClip> dictWhisperClip;
        private Dictionary<string, Whisper> dictWhisper;

        public Guid guid => new Guid(byteGuid);

        protected override void Awake()
        {
            base.Awake();
            dictWhisperClip = new Dictionary<string, AudioClip>();
            dictWhisper = new Dictionary<string, Whisper>();
            learnedWhisper = new List<Whisper>();
        }

    #region Save
        public void RestoreState(SaveData state)
        {
            var tempWhispers = state.learnedWhispers;
            for(int i=0; i<tempWhispers.Count; i++)
            {
                var whisper = tempWhispers[i];
                var whisperKey = whisper.whisperKey;
                var data = whisperWordsCollection.GetDataByKey(whisper.whisperKey);
                Whisper newWhisper = null;
                StartCoroutine(coroutineLoadWhisperClip(data.GetKey(), clip =>
                {
                    dictWhisper.Add(whisperKey, newWhisper = new Whisper(whisperKey, whisper.whisperNotes, clip));
                    learnedWhisper.Add(newWhisper);
                }));
                PlayerWhisperingEvent.Call_OnPlayerLearnedNewWhisper(data);
            }
        }
        public void CaptureState(ref SaveData saveData)
        {
            var saveWhisper = saveData.learnedWhispers;
            if(saveWhisper==null)
                saveWhisper = new List<WhisperSaveData>();
            saveWhisper.Clear();
            foreach(var kv in dictWhisper)
            {
                saveWhisper.Add(new WhisperSaveData(kv.Key, kv.Value.whisperNotes));
            }
        }
        public void UnlockWhisper(WhisperData_SO whisperData, int[] notes)
        {
            // Instance.learnedWhisperData.Add(whisperData);
            PlayerWhisperingEvent.Call_OnPlayerLearnedNewWhisper(whisperData);

            var clip = RecordManager.Instance.m_pendingClip;

            //Save Clip to Dictionary
            Instance.dictWhisperClip[whisperData.GetKey()] = clip;
            whisperData.AssignClipToPlayerAudioData(clip);

            //Save Clip as .wav file
            clip = SaveWav.TrimSilence(clip, 0.1f);
            SaveWav.Save(GetPlayerWhisperClipPath(whisperData.GetKey()), clip);

            //Save to whisper
            var whisper = new Whisper(whisperData.GetKey(), notes, clip);
            dictWhisper.TryAdd(whisperData.GetKey(), whisper);
            learnedWhisper.Add(whisper);
        }
    #endregion
        public static Color GetSpectrumColor(int noteIndex)
        {
            int spectrumIndex = GetValidatePitchIndex(noteIndex);
            return Instance.whisperSpectrum.GetColorFromNoteIndex(Mathf.RoundToInt(spectrumIndex));
        }
        public static int GetValidatePitchIndex(int raw_noteIndex)
        {
            int noteIndex = raw_noteIndex;
            if(noteIndex < Instance.octave*12)
                noteIndex = 0;
            else if(noteIndex >= (Instance.octave+1)*12)
                noteIndex = 11;
            else noteIndex = noteIndex % 12;
            
            if(Instance.includeDeviation)
                return noteIndex;

            switch(noteIndex)
            {
                case 0:
                case 1:
                    return 0;
                case 2:
                case 3:
                    return 1;
                case 4:
                    return 2;
                case 5:
                case 6:
                    return 3;
                case 7:
                case 8:
                    return 4;
                case 9:
                case 10:
                    return 5;
                case 11:
                    return 6;

            }
            return noteIndex;
        }
        public static float GetNormalizedVolumeScale(float volume) => (volume - Instance.volumeRange.x)/(Instance.volumeRange.y-Instance.volumeRange.x);
        public static WhisperData_SO FindWhisper(string whisperKey) => Instance.whisperWordsCollection.GetDataByKey(whisperKey);
        public static Whisper GetLearnedWhisper(int index) => Instance.learnedWhisper[index];
        public static bool HasLearnedWhisper(WhisperData_SO whisperData)=>Instance.dictWhisper.ContainsKey(whisperData.GetKey());
        public static bool IsWhisperValidAt(int index)
        {
            Debug.LogWarning(Instance.learnedWhisper.Count);
            Debug.LogWarning(Instance.learnedWhisper[index]==null);
            bool isValid = Instance.learnedWhisper.Count>index && Instance.learnedWhisper[index]!=null;
            return isValid;
        } 

        IEnumerator coroutineLoadWhisperClip(string whisperKey, Action<AudioClip> callback)
        {
            var request = SaveWav.Load(GetPlayerWhisperClipPath(whisperKey));
            yield return request.SendWebRequest();

            if(request.result == UnityWebRequest.Result.ConnectionError)
                Debug.LogError("WhisperManager: Audio Request Error:" + request.error);
            else if(request.isDone && request.error == null)
            {
                Debug.LogWarning("Load Clip");
                var clip = DownloadHandlerAudioClip.GetContent(request);
                dictWhisperClip[whisperKey] = clip;
                whisperWordsCollection.GetDataByKey(whisperKey).AssignClipToPlayerAudioData(clip);
                callback?.Invoke(clip);
            }
            else
            {
                Debug.LogWarning("Clip Loading Failed");
            }
        }
        static string GetPlayerWhisperClipPath(string whisperKey)
        {
            Debug.LogWarning(whisperKey);
            string fileName = $"sfx_{whisperKey}_player.wav";
        #if UNITY_EDITOR
            return Path.Combine(Application.dataPath + "/AddressableLocal/whisper_clip/", fileName);
        #else
            return Path.Combine(Application.persistentDataPath, fileName);
        #endif
        }
    }
}
