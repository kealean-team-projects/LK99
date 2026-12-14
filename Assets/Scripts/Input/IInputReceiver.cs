using System;

namespace Input {
    public interface IInputReceiver {
        float MoveDirection { get; }
        event Action OnJumpPressed;
        event Action OnInteractPressed;
    }
}
