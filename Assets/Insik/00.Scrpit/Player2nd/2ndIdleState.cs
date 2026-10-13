using Agents;
using FSM;


public class _2ndIdleState : State
{
    public _2ndIdleState(Agent agent, StateMachine stateMachine) : base(agent, stateMachine)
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

