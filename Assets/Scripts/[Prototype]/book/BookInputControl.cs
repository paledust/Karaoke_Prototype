using UnityEngine;
using UnityEngine.InputSystem;

namespace WhisperPrototype.Book
{
    public class BookInputControl : MonoBehaviour
    {
        [SerializeField] private InputAction recordingKey;
        [SerializeField] private BookOfWhisper bookOfWhisper;

        private bool isRecording = false;
        void Awake()
        {
            recordingKey.performed += OnBookStartRecording;
            recordingKey.canceled += OnBookStopRecording;
        }
        void OnEnable()
        {
            recordingKey.Enable();
        }
        void OnDisable()
        {
            recordingKey.Disable();
        }
        void OnDestroy()
        {
            recordingKey.performed -= OnBookStartRecording;
            recordingKey.canceled -= OnBookStopRecording;
        }

        #region Input
        void OnBookStartRecording(InputAction.CallbackContext context)
        {
            if(isRecording)
                return;
            isRecording = true;
            bookOfWhisper.StartBookRecording();
        }
        void OnBookStopRecording(InputAction.CallbackContext context)
        {
            if(!isRecording)
                return;
            isRecording = false;
            bookOfWhisper.StopBookRecording();
        }
        #endregion
    }
}