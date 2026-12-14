using Agents;
using FSM;
using UnityEngine;

namespace Players.States {
    public sealed class PlayerWalkState : PlayerState {
        private const float MoveEpsilon = 0.0001f;

        public PlayerWalkState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine) { }

        public override void Tick() {
            if (Mathf.Abs(Agent.MoveInput) <= MoveEpsilon) {
                StateMachine.ChangeState((int)PlayerStateType.Idle);
            }
        }
    }
}
