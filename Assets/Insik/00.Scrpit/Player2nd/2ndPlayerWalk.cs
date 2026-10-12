using Agents;
using FSM;

public class _2ndPlayerWalkState : Player2ndState
{
    public _2ndPlayerWalkState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void StateUpdate()
    {
        base.StateUpdate();
        if(m_agent.Input == 0)
        {
            m_stateMachine.ChangeState((int)Player2ndStateType.Idle);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

