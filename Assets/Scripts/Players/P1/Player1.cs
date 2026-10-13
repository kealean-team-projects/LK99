using Agents;
using FSM;
using Input;
using Players.P1.State;

namespace Players.P1
{
    enum Player1State
    {
        Idle = 0,
        Walk = 1,
        Hit = 2,
        Jmup = 3
    }
    public class Player1 : Agent
    {
        private IInputReceiverForP1 _inputReceiver;

        private StateMachine _stateMachine;
        
        protected override void AfterAwake()
        {
            base.AfterAwake();
            _stateMachine = new StateMachine();
            _inputReceiver = gameObject.AddComponent<InputReceiverForP1>();
            _stateMachine.AddState((int)Player1State.Idle, new P1IdleState(this, _stateMachine));
            _stateMachine.AddState((int)Player1State.Walk, new P1WalkState(this, _stateMachine));
            _stateMachine.Initialize((int)Player1State.Idle);
        }

        protected override void Update()
        {
            base.Update();
            Input = _inputReceiver.MoveDirP1;
            _stateMachine.CurState.Tick();
        }

    }
}