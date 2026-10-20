using System;

namespace Input
{
    public interface IInputReceiverForP2
    {
        float MoveDirP2 { get; }
        event Action OnJumpKeyPressed;
        event Action OnInteractKeyPressed;
    }
}