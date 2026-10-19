using System;

namespace Input
{
    public interface IInputReceiverForP1
    {
        float MoveDirP1 { get; }
        event Action OnJumpKeyPressed;
        event Action OnInteractKeyPressed;
    }
}