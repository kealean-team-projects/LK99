namespace Agents.Components {
    public interface IAgentMover {
        void SetMove(float velocityX);
        bool TryJump(float jumpForce);
    }
}
