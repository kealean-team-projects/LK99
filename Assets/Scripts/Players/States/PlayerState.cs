using Agents;
using FSM;

namespace Players.States {
    public abstract class PlayerState : State {
        protected Agent Agent { get; }

        protected PlayerState(Agent agent, StateMachine stateMachine) : base(stateMachine) {
            Agent = agent;
        }
    }
}
