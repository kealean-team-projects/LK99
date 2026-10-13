namespace Agents.Components
{
    public interface IAgentMover
    {
        void SetMove(float input);
        void SetJump(float jumpForce);
    }
}