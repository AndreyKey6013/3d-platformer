using System;
using UnityEngine;

namespace Project
{
    public sealed class MovePlayer
    {
        private readonly PlayerMovementState _state;
        private readonly PlayerMovementSettings _settings;

        internal bool IsOverridingMovement => _state.ActiveMovementOverride != null;

        public MovePlayer(PlayerMovementState state, PlayerMovementSettings settings)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            _state = state;
            _settings = settings;
        }

        public Vector3 Step(Vector2 input, Quaternion cameraRotation, bool sprint, bool grounded, bool jumpPressed, float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return Vector3.zero;
            }

            IMovementOverride movementOverride = _state.ActiveMovementOverride;
            if (movementOverride == null)
            {
                return StepMovement(input, cameraRotation, sprint, grounded, jumpPressed, deltaTime);
            }

            float overrideTime = movementOverride.Step(_state, grounded, deltaTime, out Vector3 overrideVelocity);
            if (movementOverride.IsFinished && ReferenceEquals(_state.ActiveMovementOverride, movementOverride))
            {
                _state.ClearMovementOverride();
            }

            float movementTime = deltaTime - overrideTime;
            if (movementTime <= 0f)
            {
                return overrideVelocity;
            }

            Vector3 movementVelocity = StepMovement(input, cameraRotation, sprint, grounded, false, movementTime);
            return (overrideVelocity * overrideTime + movementVelocity * movementTime) / deltaTime;
        }

        public void ActivateAbility(CardAbility ability, Vector2 input, Quaternion cameraRotation, Vector3 playerForward)
        {
            if (ability == null)
            {
                throw new ArgumentNullException(nameof(ability));
            }

            Vector3 direction = GetMovementDirection(input, cameraRotation);
            ability.Activate(new CardAbility.ActivationContext(_state, direction, playerForward, _settings.Gravity));
        }

        public void StopAscent()
        {
            _state.SetVelocity(_state.HorizontalVelocity, Mathf.Min(0f, _state.VerticalSpeed));
        }

        private Vector3 StepMovement(Vector2 input, Quaternion cameraRotation, bool sprint, bool grounded, bool jumpPressed, float deltaTime)
        {
            Vector3 direction = GetMovementDirection(input, cameraRotation);
            float targetSpeed = sprint ? _settings.SprintSpeed : _settings.RunSpeed;
            Vector3 targetVelocity = direction * targetSpeed;
            float changeRate = _settings.AirAcceleration;
            if (grounded)
            {
                changeRate = targetVelocity.sqrMagnitude < _state.HorizontalVelocity.sqrMagnitude
                    ? _settings.Deceleration
                    : _settings.Acceleration;
            }

            Vector3 horizontalVelocity = Vector3.MoveTowards(_state.HorizontalVelocity, targetVelocity, changeRate * deltaTime);
            float? verticalImpulse = _state.TakeVerticalImpulse();
            if (grounded && !jumpPressed && !verticalImpulse.HasValue)
            {
                _state.SetVelocity(horizontalVelocity, PlayerMovementState.GroundedVerticalSpeed);
                return horizontalVelocity + Vector3.up * PlayerMovementState.GroundedVerticalSpeed;
            }

            float initialVerticalSpeed = verticalImpulse ?? (grounded ? _settings.JumpSpeed : _state.VerticalSpeed);
            float verticalSpeed = initialVerticalSpeed - _settings.Gravity * deltaTime;
            _state.SetVelocity(horizontalVelocity, verticalSpeed);

            // The average speed integrates constant gravity over the whole frame.
            float averageVerticalSpeed = (initialVerticalSpeed + verticalSpeed) * 0.5f;
            return horizontalVelocity + Vector3.up * averageVerticalSpeed;
        }

        private static Vector3 GetMovementDirection(Vector2 input, Quaternion cameraRotation)
        {
            Vector3 forward = Vector3.ProjectOnPlane(cameraRotation * Vector3.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = Vector3.Cross(cameraRotation * Vector3.right, Vector3.up);
            }

            forward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            return Vector3.ClampMagnitude(right * input.x + forward * input.y, 1f);
        }
    }
}
