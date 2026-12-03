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

        public Vector3 Step(Vector2 input, Quaternion cameraRotation, bool sprint, bool grounded, float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return Vector3.zero;
            }

            Vector3 forward = Vector3.ProjectOnPlane(cameraRotation * Vector3.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = Vector3.Cross(cameraRotation * Vector3.right, Vector3.up);
            }

            forward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 direction = Vector3.ClampMagnitude(right * input.x + forward * input.y, 1f);
            float targetSpeed = sprint ? _settings.SprintSpeed : _settings.RunSpeed;
            Vector3 targetVelocity = direction * targetSpeed;
            float changeRate = targetVelocity.sqrMagnitude < _state.HorizontalVelocity.sqrMagnitude
                ? _settings.Deceleration
                : _settings.Acceleration;
            Vector3 horizontalVelocity = Vector3.MoveTowards(_state.HorizontalVelocity, targetVelocity, changeRate * deltaTime);
            float verticalSpeed = grounded ? GroundedVerticalSpeed : _state.VerticalSpeed - _settings.Gravity * deltaTime;

            _state.SetVelocity(horizontalVelocity, verticalSpeed);
            return horizontalVelocity + Vector3.up * verticalSpeed;
        }
    }
}
