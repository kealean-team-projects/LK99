namespace FSM {
    public abstract class State {
        protected State(StateMachine stateMachine) {
            StateMachine = stateMachine;
        }

        protected StateMachine StateMachine { get; }

        public virtual void Enter() { }

        public virtual void Tick() { }

        public virtual void Exit() { }
    }
}