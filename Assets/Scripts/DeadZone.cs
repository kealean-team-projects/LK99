using System;
using UnityEngine;

public class DeadZone : MonoBehaviour {
    [SerializeField] private Transform spawnPoint;
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player2")|| other.CompareTag("Player")) {
            other.gameObject.transform.position = spawnPoint.position;
        }
    }
}