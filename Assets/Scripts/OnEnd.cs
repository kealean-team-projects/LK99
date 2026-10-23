using UnityEngine;
using UnityEngine.SceneManagement;

public class OnEnd : MonoBehaviour {
    private void OnTriggerEnter2D(Collider2D other) {
        SceneManager.LoadSceneAsync(6);
    }
}