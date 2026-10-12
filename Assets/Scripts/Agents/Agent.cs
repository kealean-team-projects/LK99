using System;
using Agents.Components;
using UnityEngine;

namespace Agents
{
    public abstract class Agent : MonoBehaviour
    {
        [SerializeField] private float speed;
        
        private IAgentMover _mover;
        protected float Input { get; set; }
        
        private void Awake()
        {
            _mover = GetComponentInChildren<AgentMover>();
            AfterAwake();
        }

        protected virtual void AfterAwake() { }

        protected virtual void Update() { }

        private void FixedUpdate()
        {
            _mover.SetMove(Input *  speed);
        }
    }
}