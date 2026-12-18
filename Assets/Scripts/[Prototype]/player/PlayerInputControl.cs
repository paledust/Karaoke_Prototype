using UnityEngine;
using UnityEngine.InputSystem;
using AudioAnalysis;
using SimpleAudioSystem;
using System.Collections;
using WhisperPrototype.Book;
using Cysharp.Threading.Tasks;

namespace WhisperPrototype
{
    public class PlayerInputControl : MonoBehaviour
    {
        [SerializeField] private InputAction recordingKey;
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
        private bool isRecording;
        private bool isListening;
        private bool recordingCooling;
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
        private const string tiredStartName = "tired_start";
        private const string tiredName = "tired";
        private const string tiredEndName = "sit_end";
    #endregion

        void Awake()
        {
            canMove = true;
            isRecording = false;
        }
        void OnEnable()
        {
            listenKey.performed += SwitchListening;
            recordingKey.performed += StartRecording;
            recordingKey.canceled += StopRecording;
            movingKey.performed += Moving;
            movingKey.canceled += Stopping;
            SwitchInput(true);
        }
        void OnDisable()
        {
            listenKey.performed -= SwitchListening;
            recordingKey.performed -= StartRecording;
            recordingKey.canceled -= StopRecording;
            movingKey.performed  -= Moving;
            movingKey.canceled -= Stopping;
            SwitchInput(false);
        }
        void Update()
        {
            transform.position += speed * Vector3.right * Time.deltaTime * moveSpeed;

            if(isRecording)
            {
                recordingTimer += Time.deltaTime;
                if(recordingTimer >= maxRecordingSec)
                {
                    StopRecording(default);
                }
            }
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
                recordingKey.Enable();
                movingKey.Enable();
            }
            else
            {
                listenKey.Disable();
                recordingKey.Disable();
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
                await UniTask.WaitForSeconds(.75f);
                playerListenHandler.CheckCurrentListenable();
                SwitchInput(true);
            }
        }
        void StartRecording(InputAction.CallbackContext context)
        {
            speed = 0;
            if(isRecording || recordingCooling)
                return;
            isRecording = true;
            //Record with Audio Source
            noteRecorder.BeginRecording(analyzer);
            //Change Animation
            spineAnimator.PlayOneShotAnimation(chantStartName, 0, chantName);

            PlayerWhisperingEvent.Call_OnPlayerStartWhispering(analyzer);
            AudioManager.Instance.PlaySFX(sfxBreathIn.name, 0.5f);

            LockMovement();
        }
        void StopRecording(InputAction.CallbackContext context)
        {
            if(!isRecording)
                return;
            isRecording = false;
            noteRecorder.EndRecording();
            //Change Animation
            spineAnimator.PlayOneShotAnimation(chantEndName, 0, idleName);

            PlayerWhisperingEvent.Call_OnPlayerStopWhispering();
            AudioManager.Instance.PlaySFX(sfxBreathOut.name, 0.5f);

            StartCoroutine(coroutineRecordingCoolDown(recordingTimer >= maxRecordingSec));
        }
        #endregion
        
        #endregion

        IEnumerator coroutineRecordingCoolDown(bool isTired)
        {
            recordingCooling = true;
            if(isTired)
                spineAnimator.PlayOneShotAnimation(tiredStartName, 0, tiredName);

            yield return new WaitForSeconds(isTired?recordingBreakCoolDown:recordingCoolDown);
            recordingTimer = 0;
            if(isTired)
                spineAnimator.PlayOneShotAnimation(tiredEndName, 0, idleName);

            recordingCooling = false;
            UnlockMovement();
        }   
    }
}
