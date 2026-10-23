using Agents;
using Akjange;
using FSM;
using Input;
using Players.P1.State;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Players.P1 {
    internal enum P1StateType {
        Idle = 0,
        Walk = 1,
        Hit = 2,
        Jmup = 3
    }

    public class P1 : Agent {
        [SerializeField] private float jumpForce;
        [SerializeField] private GameObject settings;
        [SerializeField] private ParticleSystem ps;
        private IInputReceiverForP1 _inputReceiver;
        private IPlayer1Magnet _player1Magnet;
        private StateMachine _stateMachine;
        private bool isMag;

        private bool onEsc;

        protected override void Update() {
            base.Update();
            Input = _inputReceiver.MoveDirP1;
            _stateMachine.CurState.Tick();
            if (Keyboard.current.escapeKey.wasPressedThisFrame) {
                onEsc = !onEsc;
                settings.SetActive(onEsc);
            }

            if (isMag) {
                ps.Play();
            }
            else {
                ps.Pause();
                ps.Clear();
            }
        }

        protected override void OnDestroy() {
            base.OnDestroy();
            _inputReceiver.OnJumpKeyPressed -= OnJump;
            _inputReceiver.OnInteractKeyPressed -= OnInteract;
        }

        private void OnCollisionEnter2D(Collision2D other) {
            if (!other.gameObject.CompareTag("Player2")) return;
            _player1Magnet.CanMag = false;
        }

        private void OnCollisionExit2D(Collision2D other) {
            if (!other.gameObject.CompareTag("Player2")) return;
            _player1Magnet.CanMag = true;
        }


        protected override void AfterAwake() {
            base.AfterAwake();
            _stateMachine = new StateMachine();
            _inputReceiver = gameObject.GetComponentInChildren<InputReceiverForP1>();
            _player1Magnet = gameObject.GetComponent<Player1Magnet>();
            _inputReceiver.OnJumpKeyPressed += OnJump;
            _inputReceiver.OnInteractKeyPressed += OnInteract;
            _stateMachine.AddState((int)P1StateType.Idle, new P1IdleState(this, _stateMachine));
            _stateMachine.AddState((int)P1StateType.Walk, new P1WalkState(this, _stateMachine));
            _stateMachine.Initialize((int)P1StateType.Idle);
        }

        private void OnInteract() {
            isMag = !isMag;
            _player1Magnet.OnInputMagnet();
        }

        private void OnJump() {
            Mover.SetJump(jumpForce);
        }
    }
}