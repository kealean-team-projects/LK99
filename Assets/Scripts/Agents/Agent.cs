using System;
using Agents.Components;
using FSM;
using UnityEngine;

namespace Agents
{
    public abstract class Agent : MonoBehaviour
    {
        [SerializeField] private float speed;

        protected IAgentMover Mover { get; private set; }
        public float Input { get; protected set; }

        private void Awake()
        {
            Mover = GetComponentInChildren<AgentMover>();
            AfterAwake();
        }

        protected virtual void Update()
        {
        }

        private void FixedUpdate()
        {
            Mover.SetMove(Input * speed);
        }

        protected virtual void OnDestroy()
        {
            
        }

        protected virtual void AfterAwake()
        {
        }
    }
}