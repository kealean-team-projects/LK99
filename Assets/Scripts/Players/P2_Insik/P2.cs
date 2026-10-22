using Agents;
using Akjange;
using FSM;
using Input;
using Players.P2_Insik.State;
using UnityEngine;

namespace Players.P2_Insik {
    public enum P2StateType {
        Idle = 0,
        Walk = 1,
        Hit = 2,
        Jmup = 3
    }

    public class P2 : Agent {
        [SerializeField] private float jumpForce;
        private IPlayer2Magnet _player2Magnet;
        private IInputReceiverForP2 _receiverForP2;
        private StateMachine _stateMachine;
        [SerializeField] private ParticleSystem ps;
        
        private bool isMag;

        protected override void Update() {
            base.Update();
            Input = _receiverForP2.MoveDirP2;
            _stateMachine.CurState.Tick();
            
            if(isMag)
                ps.Play();
            else {
                ps.Pause();
                ps.Clear();
            }
        }

        protected override void OnDestroy() {
            base.OnDestroy();
            _receiverForP2.OnJumpKeyPressed -= OnJump;
            _receiverForP2.OnInteractKeyPressed -= OnInteract;
        }

        protected override void AfterAwake() {
            base.AfterAwake();
            _stateMachine = new StateMachine();
            _receiverForP2 = gameObject.GetComponentInChildren<InputReceiverForP2>();
            _player2Magnet = gameObject.GetComponent<Player2Magnet>();
            _receiverForP2.OnJumpKeyPressed += OnJump;
            _receiverForP2.OnInteractKeyPressed += OnInteract;
            _stateMachine.AddState((int)P2StateType.Idle, new IdleState(this, _stateMachine));
            _stateMachine.AddState((int)P2StateType.Walk, new P2WalkState(this, _stateMachine));
            _stateMachine.Initialize((int)P2StateType.Idle);
        }

        private void OnInteract() {
            isMag = !isMag;
            _player2Magnet.OnInputMagnet();
        }

        private void OnJump() {
            Mover.SetJump(jumpForce);
        }
    }
}