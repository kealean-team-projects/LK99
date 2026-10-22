using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour {
    [SerializeField] private int sceneNum; // 틀리면 조됨ㅇㅇ
    
    private void OnTriggerEnter2D(Collider2D other) {
        SceneManager.UnloadSceneAsync(1);
        SceneManager.UnloadSceneAsync(sceneNum - 1);
        SceneManager.LoadSceneAsync(1);
        SceneManager.LoadSceneAsync(sceneNum);
    }
}