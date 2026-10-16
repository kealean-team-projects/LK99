using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Magnet : MonoBehaviour
{
    [SerializeField] private Transform player1Magnet;
    [SerializeField] private GameObject player2Magnet;
    [SerializeField] private int distance;
    [SerializeField] private LayerMask whatIsPlayer;
    [SerializeField] private float pullstr = 5f;

    private bool MagnetOn;
    private Vector2 magnetPos;
    private Rigidbody2D player2Rb;

    private void Awake()
    {
        MagnetOn = false;

        if (player1Magnet != null)
        {
            player2Rb = player2Magnet.GetComponent<Rigidbody2D>();
        }
    }

    private void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            MagnetOn = !MagnetOn;
        }
    }
    

    private void FixedUpdate()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, distance,  whatIsPlayer);

        if (hit.collider != null && hit.collider.gameObject ==  player2Magnet)
        {
            Debug.DrawRay(player1Magnet.position, Vector2.right * distance, Color.red);
            magnetPos = (Vector2)player1Magnet.position - (Vector2)player2Magnet.transform.position;

            if (player2Rb != null && MagnetOn == true)
            {
                player2Rb.AddForce(magnetPos.normalized * pullstr);
            }
            
            
        }
    }
}
