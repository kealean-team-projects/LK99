using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Magnet : MonoBehaviour, IPlayer1Magnet {
    private Transform _player1Magnet;
    [SerializeField] private float distance;
    [SerializeField] private LayerMask whatIsPlayer;
    [SerializeField] private float pullstr = 5f;

    private bool _magnetOn;
    private Vector2 _magnetPos;
    private Rigidbody2D _player2Rb;

    private void Awake()
    {
        _player1Magnet = transform.root;
    }

    public void OnInputMagnet()
    {
        _magnetOn = !_magnetOn;
    }
    

    private void FixedUpdate()
    {
        if (!_magnetOn) return;

        var hit = Physics2D.OverlapCircle(transform.position, distance, whatIsPlayer);
        if (hit == null) return;
        if(_player2Rb == null)
            _player2Rb = hit.GetComponent<Rigidbody2D>();
        _magnetPos = (Vector2)_player1Magnet.position - (Vector2)hit.transform.position;

        _player2Rb.AddForce(_magnetPos.normalized * pullstr);
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distance);
    }
}
