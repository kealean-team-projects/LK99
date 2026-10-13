using Agents;
using FSM;

namespace Players.P2_Insik.State
{
    public class IdleState : FSM.State
    {
        public IdleState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine)
        {
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Tick()
        {
            base.Tick();
            if(_agent.Input != 0)
            {
                _stateMachine.ChangeState((int)Player2ndStateType.Walk);
            }
        }

        public override void Exit()
        {
            base.Exit();
        }
    }
}

