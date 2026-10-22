using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour {
    private void OnTriggerEnter2D(Collider2D other) {
        SceneManager.LoadSceneAsync(2);
    }
}