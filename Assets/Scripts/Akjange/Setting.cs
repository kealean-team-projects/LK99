using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Akjange {
    public class Setting : MonoBehaviour {
        private void Update() {
            if (Keyboard.current.escapeKey.wasPressedThisFrame) {
                gameObject.SetActive(false);
            }
        }
    }
}