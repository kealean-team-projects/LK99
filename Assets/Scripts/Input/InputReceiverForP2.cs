using System;
using Scripts.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public class InputReceiverForP2 : MonoBehaviour, Controls.IPlayer1Actions, IInputReceiverForP2
    {
        private Controls _controls;

        private void Awake()
        {
            _controls = new Controls();
            _controls.Enable();
            _controls.Player1.SetCallbacks(this);
        }

        private void OnDestroy()
        {
            _controls.Disable();
            _controls.Dispose();
            _controls = null;
        }
        public event Action OnJumpKeyPressed;
        public event Action OnInteractKeyPressed;

        public float MoveDirP2 { get; private set; }

        public void OnMove(InputAction.CallbackContext context)
        {
            MoveDirP2 = context.ReadValue<float>();
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnInteractKeyPressed?.Invoke();
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if(context.performed)
                OnJumpKeyPressed?.Invoke();
        }
    }
}