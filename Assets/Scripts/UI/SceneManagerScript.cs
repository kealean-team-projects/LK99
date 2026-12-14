using Core;
using UnityEngine;
using UnityEngine.Serialization;

public sealed class SceneManagerScript : MonoBehaviour {
    [FormerlySerializedAs("setting")]
    [SerializeField] private GameObject settingPanel;

    private ISceneLoader _sceneLoader;

    private void Awake() {
        _sceneLoader = UnitySceneLoader.Default;
    }

    public void GameStart() {
        _sceneLoader.LoadStage(UnitySceneLoader.FirstStageSceneIndex);
        AudioServices.Current?.PlayBgm(Bgm.Bgm);
    }

    public void Setting() {
        if (settingPanel != null) {
            settingPanel.SetActive(true);
        }
    }

    public void ExitGame() {
        Application.Quit();
    }
}
