using Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Players.P1 {
    public sealed class P1 : PlayerAgent {
        [SerializeField] private GameObject settings;

        protected override void Update() {
            base.Update();

            if (settings != null && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) {
                settings.SetActive(!settings.activeSelf);
            }
        }

        private void OnCollisionEnter2D(Collision2D other) {
            if (Magnet == null || !other.gameObject.CompareTag(PlayerTags.Player2)) return;
            Magnet.CanActivate = false;
        }

        private void OnCollisionExit2D(Collision2D other) {
            if (Magnet == null || !other.gameObject.CompareTag(PlayerTags.Player2)) return;
            Magnet.CanActivate = true;
        }
    }
}
