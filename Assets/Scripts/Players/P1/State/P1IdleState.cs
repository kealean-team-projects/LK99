using Agents;
using FSM;

namespace Players.P1.State
{
    public class P1IdleState : FSM.State
    {
        public P1IdleState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine)
        {
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Exit()
        {
            base.Exit();
        }

        public override void Tick()
        {
            base.Tick();
            if(_agent.Input != 0)
                _stateMachine.ChangeState((int)Player1State.Walk);
        }
    }
}