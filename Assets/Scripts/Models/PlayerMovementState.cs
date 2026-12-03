using System;
using UnityEngine;

namespace Project
{
    public sealed class PlayerMovementState
    {
        internal const float GroundedVerticalSpeed = -2f;

        private float? _pendingVerticalImpulse;

        public Vector3 HorizontalVelocity { get; private set; }
        public float VerticalSpeed { get; private set; }
        internal IMovementOverride ActiveMovementOverride { get; private set; }

        public void SetVelocity(Vector3 horizontalVelocity, float verticalSpeed)
        {
            HorizontalVelocity = Vector3.ProjectOnPlane(horizontalVelocity, Vector3.up);
            VerticalSpeed = verticalSpeed;
        }

        public void BeginMovementOverride(IMovementOverride movementOverride)
        {
            if (movementOverride == null)
            {
                throw new ArgumentNullException(nameof(movementOverride));
            }

            ActiveMovementOverride = movementOverride;
        }

        internal void ClearMovementOverride()
        {
            ActiveMovementOverride = null;
        }

        public void ApplyVerticalImpulse(float speed)
        {
            if (speed <= 0f)
            {
                return;
            }

            ClearMovementOverride();
            _pendingVerticalImpulse = speed;
        }

        internal float? TakeVerticalImpulse()
        {
            float? speed = _pendingVerticalImpulse;
            _pendingVerticalImpulse = null;
            return speed;
        }

        internal void Reset()
        {
            HorizontalVelocity = Vector3.zero;
            VerticalSpeed = 0f;
            ClearMovementOverride();
            _pendingVerticalImpulse = null;
        }
    }
}
