using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{

    [SerializeField] private GameObject setting;
    public void GameStart() {
        SceneManager.LoadSceneAsync(1);
    }

    public void Setting()
    {
        setting.SetActive(true);
    }

    public void ExitGame() {
        Application.Quit();
    }
}