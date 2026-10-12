using Agents;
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
        
        protected override void AfterAwake()
        {
            base.AfterAwake();
            _inputReceiver = gameObject.AddComponent<InputReceiverForP1>();
            StateMachine.AddState((int)Player1State.Idle, new IdleState(this, StateMachine));
            StateMachine.AddState((int)Player1State.Walk, new WalkState(this, StateMachine));
            StateMachine.Initialize((int)Player1State.Idle);
        }

        protected override void Update()
        {
            base.Update();
            Input = _inputReceiver.MoveDirP1;
            StateMachine.CurState.Tick();
        }

    }
}