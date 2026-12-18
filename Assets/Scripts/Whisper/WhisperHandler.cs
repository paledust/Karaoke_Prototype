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
            if(WhisperingManager.HasLearnedWhisper(data))
            {
                var effect = data.GetWhisperEffect();
                effect.InitializeWhisper(this, castRoot.position, castRadius);

                return true;
            }
            return false;
        }
    }
}