using Core;
using UnityEngine;

public sealed class OnEnd : MonoBehaviour {
    [SerializeField] private int endingSceneIndex = UnitySceneLoader.EndingSceneIndex;

    private ISceneLoader _sceneLoader;
    private bool _isTriggered;

    private void Awake() {
        _sceneLoader = UnitySceneLoader.Default;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (_isTriggered || !PlayerTags.IsPlayer(other)) return;
        _isTriggered = true;
        _sceneLoader.LoadScene(endingSceneIndex);
    }
}
