using Agents;
using FSM;

namespace Players.States {
    public abstract class PlayerState : State {
        protected PlayerState(Agent agent, StateMachine stateMachine) : base(stateMachine) {
            Agent = agent;
        }

        protected Agent Agent { get; }
    }
}