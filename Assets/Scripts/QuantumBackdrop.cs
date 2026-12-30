using UnityEngine;

[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(1000)]
public sealed class QuantumBackdrop : MonoBehaviour
{
    [SerializeField] private Sprite skyline;
    private Camera view;
    private Transform layer;

    private void Awake()
    {
        view = GetComponent<Camera>();
        var renderer = new GameObject("Quantum skyline").AddComponent<SpriteRenderer>();
        renderer.sprite = skyline;
        renderer.sortingOrder = -1000;
        layer = renderer.transform;
        layer.SetParent(transform, false);
        layer.localPosition = Vector3.forward * 20f;
        LateUpdate();
    }

    private void LateUpdate()
    {
        float height = view.orthographicSize * 2f;
        Vector2 size = skyline.bounds.size;
        float scale = Mathf.Max(height / size.y, height * view.aspect / size.x);
        layer.localScale = new Vector3(scale, scale, 1f);
    }
}
