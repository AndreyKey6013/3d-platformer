using UnityEngine;

namespace Project
{
    public sealed class PlayerMovementState
    {
        public Vector3 HorizontalVelocity { get; private set; }
        public float VerticalSpeed { get; private set; }

        public void SetVelocity(Vector3 horizontalVelocity, float verticalSpeed)
        {
            HorizontalVelocity = Vector3.ProjectOnPlane(horizontalVelocity, Vector3.up);
            VerticalSpeed = verticalSpeed;
        }
    }
}
