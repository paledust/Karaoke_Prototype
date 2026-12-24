using UnityEngine;
using UnityEngine.InputSystem;
using AudioAnalysis;
using SimpleAudioSystem;
using Cysharp.Threading.Tasks;

namespace WhisperPrototype
{
    public class PlayerInputControl : MonoBehaviour
    {
        [SerializeField] private InputAction listenKey;
        [SerializeField] private InputAction movingKey;

        [Header("Movement")]
        [SerializeField] private float moveSpeed;
        [SerializeField] private Transform characterRoot;

        [Header("Audio Analyze")]
        [SerializeField] private AudioAnalyzer analyzer;

        [Header("Recording Source")]
        [SerializeField] private float maxRecordingSec = 3;
        [SerializeField] private float recordingBreakCoolDown = 1.5f;
        [SerializeField] private float recordingCoolDown = 1;
        [SerializeField] private NoteRecorder noteRecorder;

        [Header("Animation")]
        [SerializeField] private SpineAnimator spineAnimator;

        [Header("Audio")]
        [SerializeField] private AudioData_SO sfxBreathIn;
        [SerializeField] private AudioData_SO sfxBreathOut;

        [Header("Listen Whisper")]
        [SerializeField] private PlayerListenHandler playerListenHandler;

        private bool canMove;
        private bool isListening;
        private float recordingTimer;
        private float speed;

        public float m_recordingProgress => recordingTimer/maxRecordingSec;

    #region Animation Key
        private const string idleName = "idle";
        private const string walkName = "walk";
        private const string walkStartName = "walk_start";
        private const string walkEndName = "walk_end";
        private const string chantName = "listen";
        private const string chantStartName = "listen_start";
        private const string chantEndName = "listen_end";
    #endregion

        void Awake()
        {
            canMove = true;
        }
        void OnEnable()
        {
            listenKey.performed += SwitchListening;
            movingKey.performed += Moving;
            movingKey.canceled += Stopping;
            SwitchInput(true);
        }
        void OnDisable()
        {
            listenKey.performed -= SwitchListening;
            movingKey.performed  -= Moving;
            movingKey.canceled -= Stopping;
            SwitchInput(false);
        }
        void Update()
        {
            transform.position += speed * Vector3.right * Time.deltaTime * moveSpeed;
        }

        #region Input

        #region Movement Event
        void LockMovement()
        {
            canMove = false;
            Stopping(default);
        }
        void UnlockMovement()
        {
            canMove = true;
        }
        void Moving(InputAction.CallbackContext context)
        {
            if(!canMove)
                return;
            speed = context.ReadValue<float>();
            if(speed < 0)
                characterRoot.localScale = new Vector3(-1, 1, 1);
            else
                characterRoot.localScale = Vector3.one;      
                
            spineAnimator.PlayOneShotAnimation(walkStartName, 0, walkName);   
        }
        void Stopping(InputAction.CallbackContext context)
        {
            speed = 0;
            if(spineAnimator.IsState(walkName)||spineAnimator.IsPlaying(walkStartName))
                spineAnimator.PlayOneShotAnimation(walkEndName, 0, idleName);
        }
        #endregion
        
        void SwitchInput(bool enable)
        {
            if(enable)
            {
                listenKey.Enable();
                movingKey.Enable();
            }
            else
            {
                listenKey.Disable();
                movingKey.Disable();
            }
        }

        #region Whisper Event
        async void SwitchListening(InputAction.CallbackContext context)
        {
            if(!isListening)
            {
                isListening = true;
                SwitchInput(false);
                spineAnimator.PlayOneShotAnimation(chantStartName, 0, chantName);
                if(playerListenHandler.TryListenToWhisper())
                {
                    PlayerWhisperingEvent.Call_OnPlayerBeginListen();
                    LockMovement();
                    await UniTask.WaitForSeconds(1);
                }
                else
                {
                    await UniTask.WaitForSeconds(1);
                    isListening = false;
                    spineAnimator.PlayOneShotAnimation(chantEndName, 0);                    
                }
                SwitchInput(true);
            }
            else
            {
                isListening = false;
                SwitchInput(false);
                PlayerWhisperingEvent.Call_OnPlayerStopListen();
                spineAnimator.PlayOneShotAnimation(chantEndName, 0);   
                UnlockMovement();
                playerListenHandler.TryStopListen();
                await UniTask.WaitForSeconds(.75f);
                playerListenHandler.CheckCurrentListenable();
                SwitchInput(true);
            }
        }
        #endregion
        
        #endregion
    }
}
