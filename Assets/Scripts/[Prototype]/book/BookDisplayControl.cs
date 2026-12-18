using UnityEngine;
using UnityEngine.InputSystem;

namespace WhisperPrototype.Book
{
    public class BookDisplayControl : MonoBehaviour
    {
        [SerializeField] private InputAction bookSwitchAction;
        [SerializeField] private BookOfWhisper book;
        private bool isBookDisplayed;

        void Start()
        {
            bookSwitchAction.performed += OnBookSwitched;
            bookSwitchAction.Enable();
        }
        void OnDestroy()
        {
            bookSwitchAction.performed -= OnBookSwitched;
            bookSwitchAction.Disable();
        }
        async void OnBookSwitched(InputAction.CallbackContext context)
        {
            if(!book.gameObject.activeSelf)
            {
                bookSwitchAction.Disable();
                // await book.OpenBook();
                bookSwitchAction.Enable();
            }
            else
            {
                bookSwitchAction.Disable();
                await book.CloseBook();
                bookSwitchAction.Enable();
            }
        }
    }
}