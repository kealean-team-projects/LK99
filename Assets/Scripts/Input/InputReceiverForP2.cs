using Scripts.Input;

namespace Input {
    public sealed class InputReceiverForP2 : InputReceiverBase, Controls.IPlayer1Actions {
        protected override void BindActions(Controls controls) {
            controls.Player1.SetCallbacks(this);
            controls.Player1.Enable();
        }

        protected override void UnbindActions(Controls controls) {
            controls.Player1.SetCallbacks(null);
            controls.Player1.Disable();
        }
    }
}
