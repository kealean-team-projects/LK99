using System.Collections.Generic;

namespace FSM
{
    public class StateMachine
    {
        private readonly Dictionary<int, State> _states = new();

        public State CurState { get; private set; }

        public void AddState(int type, State state)
        {
            _states.Add(type, state);
        }

        public void Initialize(int type)
        {
            CurState = _states[type];
            CurState.Enter();
        }
        
        public void ChangeState(int type)
        {
            State newState = _states[type];
            if(newState == null)  return;
            CurState.Exit();
            CurState = newState;
            CurState.Enter();
        }
    }
}