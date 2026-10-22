using System;
using Unity.Cinemachine;
using UnityEngine;
using PrimeTween;

public class Cam : MonoBehaviour {
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private Transform p1;
    [SerializeField] private Transform p2;

    private float lastTime;

    private void Update() {
        if (Time.time >= lastTime + 0.016f) {
            lastTime = Time.time;
            CamTweener();
        }
    }

    private void CamTweener() {
        float startSize = cinemachineCamera.Lens.OrthographicSize;
        float targetSize = Mathf.Clamp((p1.position - p2.position).magnitude, 8, 50);
        Tween.Custom(startSize, targetSize, 0.016f, ease: Ease.OutCirc, onValueChange: val => {
            var lens = cinemachineCamera.Lens;
            lens.OrthographicSize = val;
            cinemachineCamera.Lens = lens;
        });
    }
}