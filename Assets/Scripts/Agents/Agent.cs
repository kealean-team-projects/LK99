using Agents.Components;
using FSM;
using UnityEngine;

namespace Agents
{
    public abstract class Agent : MonoBehaviour
    {
        [SerializeField] private float speed;

        private IAgentMover _mover;
        public float Input { get; protected set; }

        private void Awake()
        {
            _mover = GetComponentInChildren<AgentMover>();
            AfterAwake();
        }

        protected virtual void Update()
        {
        }

        private void FixedUpdate()
        {
            _mover.SetMove(Input * speed);
        }

        protected virtual void AfterAwake()
        {
        }
    }
}