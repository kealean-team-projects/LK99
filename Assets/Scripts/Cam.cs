using System;
using Unity.Cinemachine;
using UnityEngine;
using PrimeTween;

public class Cam : MonoBehaviour {
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private Transform p1;
    [SerializeField] private Transform p2;

    private void Update() {
        cinemachineCamera.Lens.OrthographicSize = Mathf.Clamp((p1.position - p2.position).magnitude * 2, 8, 100);
    }
}