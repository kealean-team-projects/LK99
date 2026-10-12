using UnityEngine;

namespace Agents.Components
{
    public class AgentMover : MonoBehaviour, IAgentMover
    {
        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = transform.root.GetComponent<Rigidbody2D>();
        }

        public void SetMove(float input)
        {
            _rb.linearVelocityX = input;
        }
    }
}