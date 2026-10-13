using Agents;
using FSM;
using UnityEngine;

namespace Players.P1.State
{
    public class P1WalkState : FSM.State
    {
        public P1WalkState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine)
        {
        }

        public override void Enter()
        {
            base.Enter();
            Debug.Log("나는 현우를 향해 걷는다.");
        }

        public override void Tick()
        {
            base.Tick();
            if(_agent.Input == 0)
                _stateMachine.ChangeState((int)Player1State.Idle);
        }

        public override void Exit()
        {
            base.Exit();
        }
    }
}