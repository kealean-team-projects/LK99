using Agents;
using FSM;
using Input;
using Players.P2_Insik.State;

namespace Players.P2_Insik
{
    public enum P2StateType 
    { 
        Idle = 0,
        Walk = 1,
        Hit = 2,
        Jmup = 3
    }

    public class P2 : Agent
    {
        private IInputReceiverForP2 _receiverForP2;

        private StateMachine _stateMachine;

        protected override void AfterAwake()
        {
            base.AfterAwake();
            _stateMachine = new StateMachine();
            _receiverForP2 = gameObject.AddComponent<InputReceiverForP2>();

            _stateMachine.AddState((int)P2StateType.Idle, new IdleState(this, _stateMachine));
            _stateMachine.AddState((int)P2StateType.Walk, new P2WalkState(this, _stateMachine));
            _stateMachine.Initialize((int)P2StateType.Idle);
        }

        protected override void Update()
        {
            base.Update();
            Input = _receiverForP2.MoveDirP2;
            _stateMachine.CurState.Tick();
        }
    }
}