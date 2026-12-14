using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public sealed class End : MonoBehaviour {
    [FormerlySerializedAs("Text")]
    [SerializeField] private GameObject promptText;
    [SerializeField] private float delaySeconds = 2f;

    private float _remainingDelay;
    private bool _canQuit;

    private void Awake() {
        _remainingDelay = delaySeconds;
    }

    private void Update() {
        if (!_canQuit) {
            _remainingDelay -= Time.deltaTime;
            if (_remainingDelay > 0f) return;

            _canQuit = true;
            if (promptText != null) {
                promptText.SetActive(true);
            }

            return;
        }

        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) {
            Application.Quit();
        }
    }
}
