using Agents.Components;
using UnityEngine;

namespace Agents {
    public abstract class Agent : MonoBehaviour {
        [SerializeField] private float speed;

        protected IAgentMover Mover { get; private set; }
        public float MoveInput { get; protected set; }

        private void Awake() {
            Mover = GetComponentInChildren<IAgentMover>();
            AfterAwake();
        }

        private void FixedUpdate() {
            Mover?.SetMove(MoveInput * speed);
        }

        protected virtual void AfterAwake() { }
    }
}
