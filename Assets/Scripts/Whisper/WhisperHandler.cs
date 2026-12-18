using UnityEngine;

namespace WhisperPrototype
{
    public class WhisperHandler : MonoBehaviour
    {
        [SerializeField] private Transform castRoot;
        [SerializeField] private float castRadius;

        public bool TryCastWhisper(string whisperKey)
        {
            var data = WhisperingManager.FindWhisper(whisperKey);
            return TryCastWhisper(data);
        }
        public bool TryCastWhisper(WhisperData_SO whisper)
        {
            if(WhisperingManager.HasLearnedWhisper(whisper))
            {
                var effect = whisper.GetWhisperEffect();
                effect.InitializeWhisper(this, castRoot.position, castRadius);

                return true;
            }
            return false;
        }
        public void HearingWhisper(WhisperData_SO whisper)
        {
            if(!WhisperingManager.HasLearnedWhisper(whisper))
            {
                PlayerWhisperingEvent.Call_OnPlayerHearingNewWhisper(whisper);
            }
        }
    }
}