using Unity.Cinemachine;
using UnityEngine;

public sealed class Cam : MonoBehaviour {
    private const float SizeEpsilon = 0.001f;

    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private Transform p1;
    [SerializeField] private Transform p2;
    [SerializeField] private float zoomMultiplier = 2f;
    [SerializeField] private float minOrthoSize = 8f;
    [SerializeField] private float maxOrthoSize = 100f;

    private float _minSqrDistance;
    private float _maxSqrDistance;
    private float _lastOrthoSize = -1f;

    private void Awake() {
        if (cinemachineCamera == null || p1 == null || p2 == null) {
            enabled = false;
            return;
        }

        CacheSqrDistanceBounds();
    }

    private void LateUpdate() {
        var sqrDist = (p1.position - p2.position).sqrMagnitude;
        float targetSize;

        if (sqrDist <= _minSqrDistance) {
            targetSize = minOrthoSize;
        }
        else if (sqrDist >= _maxSqrDistance) {
            targetSize = maxOrthoSize;
        }
        else {
            targetSize = Mathf.Sqrt(sqrDist) * zoomMultiplier;
        }

        if (Mathf.Abs(targetSize - _lastOrthoSize) <= SizeEpsilon) return;

        _lastOrthoSize = targetSize;
        cinemachineCamera.Lens.OrthographicSize = targetSize;
    }

    private void CacheSqrDistanceBounds() {
        var safeMultiplier = Mathf.Max(0.0001f, zoomMultiplier);
        var minDist = minOrthoSize / safeMultiplier;
        var maxDist = maxOrthoSize / safeMultiplier;
        _minSqrDistance = minDist * minDist;
        _maxSqrDistance = maxDist * maxDist;
    }

#if UNITY_EDITOR
    private void OnValidate() {
        CacheSqrDistanceBounds();
    }
#endif
}
