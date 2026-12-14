using Agents;
using Akjange;
using Core;
using FSM;
using Input;
using Players.States;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Players {
    public abstract class PlayerAgent : Agent {
        [SerializeField] private float jumpForce;

        [FormerlySerializedAs("ps")] [SerializeField]
        private ParticleSystem magnetParticles;

        private IInputReceiver _inputReceiver;
        private StateMachine _stateMachine;
        private Gamepad _gamepad;

        protected IMagnet Magnet { get; private set; }

        protected virtual void Update() {
            if (_inputReceiver != null) MoveInput = _inputReceiver.MoveDirection;

            _stateMachine.Tick();
            
            if(_gamepad == null) return; 
            if(Magnet.IsActive)
                _gamepad.SetMotorSpeeds(.7f, .5f);
            if(!Magnet.IsActive)
                _gamepad.ResetHaptics();
        }

        protected virtual void OnDestroy() {
            if (_inputReceiver != null) {
                _inputReceiver.OnJumpPressed -= HandleJumpPressed;
                _inputReceiver.OnInteractPressed -= HandleInteractPressed;
            }

            if (Magnet != null) Magnet.OnActiveChanged -= HandleMagnetActiveChanged;
        }

        protected override void AfterAwake() {
            _gamepad = Gamepad.current;
            _inputReceiver = GetComponentInChildren<IInputReceiver>();
            Magnet = GetComponent<IMagnet>();

            if (_inputReceiver != null) {
                _inputReceiver.OnJumpPressed += HandleJumpPressed;
                _inputReceiver.OnInteractPressed += HandleInteractPressed;
            }

            if (Magnet != null) {
                Magnet.OnActiveChanged += HandleMagnetActiveChanged;
                SyncMagnetParticles(Magnet.IsActive);
            }
            else {
                SyncMagnetParticles(false);
            }

            _stateMachine = new StateMachine((int)PlayerStateType.Count);
            _stateMachine.AddState((int)PlayerStateType.Idle, new PlayerIdleState(this, _stateMachine));
            _stateMachine.AddState((int)PlayerStateType.Walk, new PlayerWalkState(this, _stateMachine));
            _stateMachine.Initialize((int)PlayerStateType.Idle);
        }

        private void HandleInteractPressed() {
            Magnet?.ToggleMagnet();
        }

        private void HandleJumpPressed() {
            if (Mover != null && Mover.TryJump(jumpForce)) AudioServices.Current?.PlaySfx(Sfx.Jump);
        }

        private void HandleMagnetActiveChanged(bool isActive) {
            SyncMagnetParticles(isActive);
            if (isActive) AudioServices.Current?.PlaySfx(Sfx.Magnet);
        }

        private void SyncMagnetParticles(bool isActive) {
            if (magnetParticles == null) return;

            if (isActive)
                magnetParticles.Play();
            else
                magnetParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}