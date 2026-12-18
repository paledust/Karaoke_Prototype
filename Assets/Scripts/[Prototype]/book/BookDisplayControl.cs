using UnityEngine;
using UnityEngine.InputSystem;

namespace WhisperPrototype.Book
{
    public class BookDisplayControl : MonoBehaviour
    {
        [SerializeField] private InputAction bookSwitchAction;
        [SerializeField] private PlayerListenHandler listenHandler;
        [SerializeField] private BookOfWhisper book;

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
                var currentListenable = listenHandler.GetCurrentlistenable();
                if(currentListenable!=null)
                    await book.OpenBook(currentListenable.listenedWhisper);
                else
                    await book.OpenBook(null);
                    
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