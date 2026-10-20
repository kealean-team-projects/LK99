using UnityEngine;

namespace Akjange {
    public class Player2Magnet : MonoBehaviour, IPlayer2Magnet {
        private Transform _player1Magnet;
        [SerializeField] private float distance;
        [SerializeField] private LayerMask whatIsPlayer;
        [SerializeField] private float pushStr = 5f;

        private bool _magnetOn;
        private Vector2 _pushDir;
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
            if (hit == null)
            {
                _player2Rb = null;
                return;
            }

            if (_player2Rb == null)
                _player2Rb = hit.GetComponent<Rigidbody2D>();

            float dist = (_player2Rb.transform.position - transform.position).magnitude;
        
            _pushDir = (Vector2)hit.transform.position - (Vector2)_player1Magnet.position;

            _player2Rb.AddForce(_pushDir.normalized * (pushStr * 1 / dist));
        }

        private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, distance);
        }
    }
}