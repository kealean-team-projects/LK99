using Agents;
using Input;
using UnityEngine;

namespace Players.P1
{
    public class Player1 : Agent
    {
        private IInputReceiverForP1 _inputReceiver;

        protected override void AfterAwake()
        {
            base.AfterAwake();
            _inputReceiver = gameObject.AddComponent<InputReceiverForP1>();
        }

        protected override void Update()
        {
            base.Update();
            Input = _inputReceiver.MoveDirP1;
        }
    }
}