using Simple_HUD;
using UnityEngine;

namespace WhisperPrototype
{
    public class HUD_Operation_Component : MonoBehaviour, IHUDComponent
    {
        [SerializeField] private HUD_Operation operationPrefab;
        private HUD_Operation currentOperation;
        void IHUDComponent.CleanUp()
        {
            Destroy(currentOperation);
            currentOperation = null;
        }
        void IHUDComponent.Init()
        {
        }
        public void Call_HUD_Operation(Vector3 worldPos)
        {
            Vector2 scrPos = HUDManager.Instance.WorldToHUDPoint(worldPos);
            if(currentOperation==null)
                currentOperation = HUDManager.Instance.PopHUDElement<HUD_Operation>(scrPos, operationPrefab.gameObject);
            currentOperation.Init();
        }
        public void Close_HUD_Operation()
        {
            if(currentOperation!=null)
                currentOperation.Hide();
        }
    }
}
