using UnityEngine;

namespace Agents.Components {
    public class AgentMover : MonoBehaviour, IAgentMover {
        [SerializeField] private Vector2 boxSize;
        [SerializeField] private Vector2 boxPos;
        [SerializeField] private LayerMask whatIsGround;
        private bool _canJump;
        private Rigidbody2D _rb;

        private void Awake() {
            _rb = transform.root.GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate() {
            if (!_rb) return;
            var box = Physics2D.OverlapBox(_rb.position + boxPos, boxSize, 0, whatIsGround);
            if (!box) {
                _canJump = false;
                return;
            }

            _canJump = true;
        }

        private void OnDrawGizmos() {
            if (!_rb) return;
            Gizmos.DrawWireCube(_rb.position + boxPos, boxSize);
        }

        public void SetMove(float input) {
            _rb.linearVelocityX = input;
        }

        public void SetJump(float jumpForce) {
            if (_canJump)
            {
                _rb.AddForceY(jumpForce, ForceMode2D.Impulse);
                SoundManager.instance.PlaySfx(Sfx.Jump);
            }
        }
    }
}