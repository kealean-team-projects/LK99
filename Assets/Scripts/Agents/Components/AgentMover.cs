using UnityEngine;

namespace Agents.Components {
    public sealed class AgentMover : MonoBehaviour, IAgentMover {
        [SerializeField] private Vector2 boxSize;
        [SerializeField] private Vector2 boxPos;
        [SerializeField] private LayerMask whatIsGround;

        private readonly Collider2D[] _groundHits = new Collider2D[1];
        private ContactFilter2D _groundFilter;
        private Rigidbody2D _rb;

        private void Awake() {
            _rb = GetComponentInParent<Rigidbody2D>();
            ConfigureGroundFilter();
        }

        public void SetMove(float velocityX) {
            if (_rb == null) return;
            _rb.linearVelocityX = velocityX;
        }

        public bool TryJump(float jumpForce) {
            if (_rb == null || !IsGrounded()) return false;
            _rb.AddForceY(jumpForce, ForceMode2D.Impulse);
            return true;
        }

        private bool IsGrounded() {
            return Physics2D.OverlapBox(_rb.position + boxPos, boxSize, 0f, _groundFilter, _groundHits) > 0;
        }

        private void ConfigureGroundFilter() {
            _groundFilter = new ContactFilter2D {
                useTriggers = false
            };
            _groundFilter.SetLayerMask(whatIsGround);
        }

#if UNITY_EDITOR
        private void OnValidate() {
            ConfigureGroundFilter();
        }

        private void OnDrawGizmos() {
            if (_rb == null) return;
            Gizmos.DrawWireCube(_rb.position + boxPos, boxSize);
        }
#endif
    }
}
