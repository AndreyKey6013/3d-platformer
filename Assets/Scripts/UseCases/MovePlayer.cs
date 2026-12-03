using System;
using UnityEngine;

namespace Project
{
    public sealed class MovePlayer
    {
        private const float GroundedVerticalSpeed = -2f;

        private readonly PlayerMovementState _state;
        private readonly PlayerMovementSettings _settings;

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

            if (_state.DashTimeRemaining <= 0f)
            {
                return StepMovement(input, cameraRotation, sprint, grounded, jumpPressed, deltaTime);
            }

            float dashTime = _state.SpendDashTime(deltaTime);
            Vector3 dashVelocity = _state.DashDirection * _settings.DashSpeed;
            if (grounded)
            {
                _state.SetVelocity(_state.HorizontalVelocity, GroundedVerticalSpeed);
                dashVelocity += Vector3.up * GroundedVerticalSpeed;
            }

            float movementTime = deltaTime - dashTime;
            if (movementTime <= 0f)
            {
                return dashVelocity;
            }

            Vector3 movementVelocity = StepMovement(input, cameraRotation, sprint, grounded, false, movementTime);
            return (dashVelocity * dashTime + movementVelocity * movementTime) / deltaTime;
        }

        public void StartDash(Vector2 input, Quaternion cameraRotation, Vector3 playerForward)
        {
            Vector3 direction = GetMovementDirection(input, cameraRotation);
            if (direction.sqrMagnitude < 0.0001f)
            {
                direction = playerForward;
            }

            _state.BeginDash(direction, _settings.DashDuration);
        }

        public void StartLift()
        {
            _state.BeginLift(_settings.LiftSpeed);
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
            float? liftSpeed = _state.TakeLiftSpeed();
            if (grounded && !jumpPressed && !liftSpeed.HasValue)
            {
                _state.SetVelocity(horizontalVelocity, GroundedVerticalSpeed);
                return horizontalVelocity + Vector3.up * GroundedVerticalSpeed;
            }

            float initialVerticalSpeed = liftSpeed ?? (grounded ? _settings.JumpSpeed : _state.VerticalSpeed);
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
