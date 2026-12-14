using System;
using UnityEngine;

namespace Akjange {
    public abstract class MagnetBase : MonoBehaviour, IMagnet {
        private const float MinSqrDistance = 0.0001f;

        [SerializeField] private float distance;
        [SerializeField] private LayerMask whatIsPlayer;

        private readonly Collider2D[] _hitBuffer = new Collider2D[1];
        private bool _canActivate = true;
        private Transform _rootTransform;
        private ContactFilter2D _targetFilter;

        protected abstract float ForceStrength { get; }
        protected abstract float DirectionSign { get; }

        private void Awake() {
            _rootTransform = transform.root;
            ConfigureTargetFilter();
            SyncEnabledState();
        }

        private void FixedUpdate() {
            Vector2 origin = _rootTransform.position;
            if (Physics2D.OverlapCircle(origin, distance, _targetFilter, _hitBuffer) == 0) return;

            var targetRb = _hitBuffer[0].attachedRigidbody;
            if (targetRb == null) return;

            var offset = targetRb.position - origin;
            var sqrDist = offset.sqrMagnitude;
            if (sqrDist <= MinSqrDistance) return;

            targetRb.AddForce(offset * (DirectionSign * ForceStrength / sqrDist));
        }

        public bool CanActivate {
            get => _canActivate;
            set {
                if (_canActivate == value) return;
                _canActivate = value;
                SyncEnabledState();
            }
        }

        public bool IsActive { get; private set; }

        public event Action<bool> OnActiveChanged;

        public void ToggleMagnet() {
            IsActive = !IsActive;
            SyncEnabledState();
            OnActiveChanged?.Invoke(IsActive);
        }

        private void ConfigureTargetFilter() {
            _targetFilter = new ContactFilter2D {
                useTriggers = false
            };
            _targetFilter.SetLayerMask(whatIsPlayer);
        }

        private void SyncEnabledState() {
            enabled = IsActive && _canActivate;
        }

#if UNITY_EDITOR
        private void OnValidate() {
            ConfigureTargetFilter();
        }

        private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, distance);
        }
#endif
    }
}