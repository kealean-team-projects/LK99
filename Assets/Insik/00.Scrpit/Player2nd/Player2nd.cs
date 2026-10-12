using FSM;
using Input;
using Agents;

public enum Player2ndStateType 
{ 
    Idle = 0,
    Walk = 1,
    Hit = 2,
    Jmup = 3
}

public class Player2nd : Agent
{
    private IInputReceiverForP2 receiverForP2;

    private StateMachine m_stateMacine;

    protected override void AfterAwake()
    {
        base.AfterAwake();
        receiverForP2 = gameObject.AddComponent<InputReceiverForP2>();
        m_stateMacine = new StateMachine();
       // m_stateMacine.AddState((int)Player2ndStateType.Idle, new ())
    }

    protected override void Update()
    {
        base.Update();
    }
}
