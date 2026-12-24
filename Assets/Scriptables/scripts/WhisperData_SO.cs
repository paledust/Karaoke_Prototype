using SimpleAudioSystem;
using UnityEngine;

namespace WhisperPrototype
{
    public class Whisper
    {
        public string whisperKey;
        public int[] whisperNotes;
        public AudioClip whisperClip;
        public float whisperLength => whisperClip.length;
        public Whisper(string key, int[] notes, AudioClip clip)
        {
            whisperKey = key;
            whisperNotes = new int[notes.Length];
            notes.CopyTo(whisperNotes, 0);
            whisperClip = clip;
        }
    }
    
    [CreateAssetMenu(fileName = "WhisperData_SO", menuName = "Whisper_Word/WhisperData_SO")]
    public class WhisperData_SO : ScriptableObject
    {
        [SerializeField] private string key;
        [SerializeField, TextArea] private string whisperPronounce;
        [SerializeField] private Sprite icon;
        [SerializeField] private Sprite symbol;
        [SerializeField] private AudioDataClip_SO whisperClipPlayer;
        [SerializeField] private AudioData_SO whisperClipMaie;
        [SerializeField] private WhisperEffectData_SO whisperEffectData;
        
        public WhisperEffect GetWhisperEffect()=>whisperEffectData.GetWhisperEffect();
        public void AssignClipToPlayerAudioData(AudioClip clip) => whisperClipPlayer.AssignClip(clip);
        public string GetKey()=>key;
        public string GetMaieClip()=>whisperClipMaie.name;
        public string GetPronounce()=>whisperPronounce;
        public Sprite GetIcon()=>icon;
        public Sprite GetSymbol()=>symbol;
    }
}