using Agents;

namespace FSM {
    public abstract class State {
        protected Agent Agent { get; }
        protected StateMachine StateMachine { get; }

        protected State(Agent agent, StateMachine stateMachine) {
            Agent = agent;
            StateMachine = stateMachine;
        }

        public virtual void Enter() { }

        public virtual void Tick() { }

        public virtual void Exit() { }
    }
}
