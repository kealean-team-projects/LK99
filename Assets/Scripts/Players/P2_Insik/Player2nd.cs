using Agents;
using FSM;
using Input;
using Players.P2_Insik.State;

namespace Players.P2_Insik
{
    public enum Player2ndStateType 
    { 
        Idle = 0,
        Walk = 1,
        Hit = 2,
        Jmup = 3
    }

    public class Player2Nd : Agent
    {
        private IInputReceiverForP2 receiverForP2;

        private StateMachine _stateMacine;

        protected override void AfterAwake()
        {
            base.AfterAwake();
            _stateMacine = new StateMachine();
            receiverForP2 = gameObject.AddComponent<InputReceiverForP2>();

            _stateMacine.AddState((int)Player2ndStateType.Idle, new IdleState(this, _stateMacine));
            _stateMacine.AddState((int)Player2ndStateType.Walk, new P2WalkState(this, _stateMacine));
            _stateMacine.Initialize((int)Player2ndStateType.Idle);
        }

        protected override void Update()
        {
            base.Update();
            Input = receiverForP2.MoveDirP2;
            _stateMacine.CurState.Tick();
        }
    }
}