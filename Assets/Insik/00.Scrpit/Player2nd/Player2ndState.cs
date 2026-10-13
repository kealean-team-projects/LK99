using Agents;
using FSM;


public abstract class Player2ndState
{
    protected Agent m_agent;
    protected StateMachine m_stateMachine;

    public Player2ndState(Agent agent, StateMachine stateMachine)
    {
        m_agent = agent;
        m_stateMachine = stateMachine;
    }

    public virtual void Enter()
    {

    }

    public virtual void StateUpdate()
    {

    }

    public virtual void Exit()
    {

    }
}