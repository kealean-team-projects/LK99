using Core;
using UnityEngine;
using UnityEngine.Serialization;

public sealed class Goal : MonoBehaviour {
    [FormerlySerializedAs("sceneNum")] [SerializeField]
    private int nextStageSceneIndex;

    private bool _isTriggered;

    private ISceneLoader _sceneLoader;

    private void Awake() {
        _sceneLoader = UnitySceneLoader.Default;
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (_isTriggered || !PlayerTags.IsPlayer(other)) return;
        _isTriggered = true;
        _sceneLoader.LoadStage(nextStageSceneIndex);
    }
}