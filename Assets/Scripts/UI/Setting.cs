using UnityEngine;
using UnityEngine.InputSystem;

namespace Akjange {
    public sealed class Setting : MonoBehaviour {
        private void Update() {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) {
                gameObject.SetActive(false);
            }
        }
    }
}
