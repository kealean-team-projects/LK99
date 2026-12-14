using System;

namespace FSM {
    public sealed class StateMachine {
        private readonly State[] _states;

        public State CurrentState { get; private set; }

        public StateMachine(int stateCapacity) {
            _states = new State[stateCapacity];
        }

        public void AddState(int stateId, State state) {
            if ((uint)stateId >= (uint)_states.Length) {
                throw new ArgumentOutOfRangeException(nameof(stateId));
            }

            _states[stateId] = state;
        }

        public void Initialize(int stateId) {
            if ((uint)stateId >= (uint)_states.Length) return;

            var initialState = _states[stateId];
            if (initialState == null) return;

            CurrentState = initialState;
            CurrentState.Enter();
        }

        public void ChangeState(int stateId) {
            if ((uint)stateId >= (uint)_states.Length) return;

            var nextState = _states[stateId];
            if (nextState == null || ReferenceEquals(CurrentState, nextState)) return;

            CurrentState?.Exit();
            CurrentState = nextState;
            CurrentState.Enter();
        }

        public void Tick() {
            CurrentState?.Tick();
        }
    }
}
