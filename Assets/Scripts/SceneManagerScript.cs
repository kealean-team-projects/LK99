using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerScript : MonoBehaviour
{
    [SerializeField] private string SceneName;
    public void GameStart()
    {
        SceneManager.LoadScene($"{SceneName}");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
