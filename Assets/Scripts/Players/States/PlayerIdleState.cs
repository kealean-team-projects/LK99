using Agents;
using FSM;
using UnityEngine;

namespace Players.States {
    public sealed class PlayerIdleState : PlayerState {
        private const float MoveEpsilon = 0.0001f;

        public PlayerIdleState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine) { }

        public override void Tick() {
            if (Mathf.Abs(Agent.MoveInput) > MoveEpsilon) {
                StateMachine.ChangeState((int)PlayerStateType.Walk);
            }
        }
    }
}
