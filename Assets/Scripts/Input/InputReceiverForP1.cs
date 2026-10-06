using System;
using Scripts.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public class InputReceiverForP1 : MonoBehaviour, Controls.IPlayerActions, IInputReceiverForP1
    {
        private Controls _controls;
        public float MoveDirP1 { get; private set; }

        private void Awake()
        {
            _controls = new Controls();
            _controls.Enable();
            _controls.Player.SetCallbacks(this);
        }

        private void OnDestroy()
        {
            _controls.Disable();
            _controls.Dispose();
            _controls = null;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MoveDirP1 = context.ReadValue<float>();
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            
        }
    }
}