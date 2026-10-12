using Agents;
using FSM;


public class _2ndIdleState : Player2ndState
{
    public _2ndIdleState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void StateUpdate()
    {
        base.StateUpdate();
        if(m_agent.Input != 0)
        {
            m_stateMachine.ChangeState((int)Player2ndStateType.Walk);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

