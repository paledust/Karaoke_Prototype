using UnityEngine;

namespace DialogueDemo
{
    [CreateAssetMenu(fileName = "VocalConfig", menuName = "DialogueDemo/VocalConfig")]
    public class VocalConfig_SO : ScriptableObject
    {
        [SerializeField] private string vocalID;
        public AudioClip[] dialogueClips;
        [Min(1)] public int playStep;
        public Vector2 pitchRange;
        public bool stopAudioSource;
        public string GetVocalID() => vocalID;
    }
}
