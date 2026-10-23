using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour {
    [SerializeField] private GameObject setting;

    public void GameStart() {
        SceneManager.LoadSceneAsync(1);
        SceneManager.LoadSceneAsync(2, LoadSceneMode.Additive);
        SoundManager.instance.PlayBgm(Bgm.Bgm);
    }

    public void Setting() {
        setting.SetActive(true);
    }

    public void ExitGame() {
        Application.Quit();
    }
}