using System;
using Scripts.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input {
    public abstract class InputReceiverBase : MonoBehaviour, IInputReceiver {
        private Controls _controls;

        public float MoveDirection { get; private set; }
        public event Action OnJumpPressed;
        public event Action OnInteractPressed;

        private void Awake() {
            _controls = new Controls();
            BindActions(_controls);
        }

        private void OnDestroy() {
            if (_controls == null) return;
            UnbindActions(_controls);
            _controls.Dispose();
            _controls = null;
        }

        protected abstract void BindActions(Controls controls);
        protected abstract void UnbindActions(Controls controls);

        public void OnMove(InputAction.CallbackContext context) {
            MoveDirection = context.ReadValue<float>();
        }

        public void OnInteract(InputAction.CallbackContext context) {
            if (context.performed) {
                OnInteractPressed?.Invoke();
            }
        }

        public void OnJump(InputAction.CallbackContext context) {
            if (context.performed) {
                OnJumpPressed?.Invoke();
            }
        }
    }
}
