using Agents;
using FSM;

public class _2ndPlayerWalkState : State
{
    public _2ndPlayerWalkState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Tick()
    {
        base.Tick();
        if(_agent.Input == 0)
        {
           _stateMachine.ChangeState((int)Player2ndStateType.Idle);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

