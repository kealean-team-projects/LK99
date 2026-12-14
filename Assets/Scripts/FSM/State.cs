namespace FSM {
    public abstract class State {
        protected StateMachine StateMachine { get; }

        protected State(StateMachine stateMachine) {
            StateMachine = stateMachine;
        }

        public virtual void Enter() { }

        public virtual void Tick() { }

        public virtual void Exit() { }
    }
}
