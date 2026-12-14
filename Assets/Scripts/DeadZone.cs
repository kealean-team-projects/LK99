using Core;
using UnityEngine;

public sealed class DeadZone : MonoBehaviour {
    [SerializeField] private Transform spawnPoint;

    private void OnTriggerEnter2D(Collider2D other) {
        if (spawnPoint == null || !PlayerTags.IsPlayer(other)) return;
        other.transform.position = spawnPoint.position;
    }
}
