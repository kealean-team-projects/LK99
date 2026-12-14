using Scripts.Input;

namespace Input {
    public sealed class InputReceiverForP1 : InputReceiverBase, Controls.IPlayerActions {
        protected override void BindActions(Controls controls) {
            controls.Player.SetCallbacks(this);
            controls.Player.Enable();
        }

        protected override void UnbindActions(Controls controls) {
            controls.Player.SetCallbacks(null);
            controls.Player.Disable();
        }
    }
}
