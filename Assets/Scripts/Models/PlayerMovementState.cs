using UnityEngine;

namespace Project
{
    public sealed class PlayerMovementState
    {
        private float? _pendingLiftSpeed;

        public Vector3 HorizontalVelocity { get; private set; }
        public float VerticalSpeed { get; private set; }
        public Vector3 DashDirection { get; private set; }
        public float DashTimeRemaining { get; private set; }

        public void SetVelocity(Vector3 horizontalVelocity, float verticalSpeed)
        {
            HorizontalVelocity = Vector3.ProjectOnPlane(horizontalVelocity, Vector3.up);
            VerticalSpeed = verticalSpeed;
        }

        internal void BeginDash(Vector3 direction, float duration)
        {
            Vector3 horizontalDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
            if (horizontalDirection.sqrMagnitude < 0.0001f || duration <= 0f)
            {
                return;
            }

            DashDirection = horizontalDirection.normalized;
            DashTimeRemaining = duration;
        }

        internal float SpendDashTime(float deltaTime)
        {
            float time = Mathf.Min(DashTimeRemaining, deltaTime);
            DashTimeRemaining -= time;
            return time;
        }

        internal void BeginLift(float speed)
        {
            if (speed <= 0f)
            {
                return;
            }

            DashTimeRemaining = 0f;
            _pendingLiftSpeed = speed;
        }

        internal float? TakeLiftSpeed()
        {
            float? speed = _pendingLiftSpeed;
            _pendingLiftSpeed = null;
            return speed;
        }

        internal void Reset()
        {
            HorizontalVelocity = Vector3.zero;
            VerticalSpeed = 0f;
            DashDirection = Vector3.zero;
            DashTimeRemaining = 0f;
            _pendingLiftSpeed = null;
        }
    }
}
