using UnityEngine;

namespace Akjange {
    public class Player1Magnet : MonoBehaviour, IPlayer1Magnet {
        [SerializeField] private float distance;
        [SerializeField] private LayerMask whatIsPlayer;
        [SerializeField] private float pullstr = 5f;

        private bool _magnetOn;
        private Vector2 _magnetPos;
        private Transform _player1Magnet;
        private Rigidbody2D _player2Rb;

        private void Awake() {
            CanMag = true;
            _player1Magnet = transform.root;
        }

        private void FixedUpdate() {
            if (!CanMag) return;
            if (!_magnetOn) return;

            var hit = Physics2D.OverlapCircle(transform.position, distance, whatIsPlayer);
            if (hit == null) {
                _player2Rb = null;
                return;
            }

            if (_player2Rb == null)
                _player2Rb = hit.GetComponent<Rigidbody2D>();

            var dist = (_player2Rb.transform.position - transform.position).magnitude;

            _magnetPos = (Vector2)_player1Magnet.position - (Vector2)hit.transform.position;

            _player2Rb.AddForce(_magnetPos.normalized * (pullstr * 1 / dist));
        }

        private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, distance);
        }

        public bool CanMag { get; set; }

        public void OnInputMagnet() {
            _magnetOn = !_magnetOn;
            if (_magnetOn)
                SoundManager.instance.PlaySfx(Sfx.Magnet);
        }
    }
}