using UnityEngine;

namespace Project
{
    [CreateAssetMenu(menuName = "Project/Abilities/Dash")]
    public sealed class DashAbility : CardAbility
    {
        [SerializeField, Min(0.01f)] private float _speed = 20f;
        [SerializeField, Min(0.01f)] private float _duration = 0.25f;

        public override void Activate(ActivationContext context)
        {
            Vector3 direction = context.MovementDirection;
            if (direction.sqrMagnitude < 0.0001f)
            {
                direction = Vector3.ProjectOnPlane(context.PlayerForward, Vector3.up);
            }

            if (direction.sqrMagnitude < 0.0001f || _duration <= 0f)
            {
                return;
            }

            context.Movement.BeginMovementOverride(new DashMovement(direction.normalized * _speed, _duration));
        }

        private sealed class DashMovement : IMovementOverride
        {
            private readonly Vector3 _horizontalVelocity;
            private float _timeRemaining;

            public DashMovement(Vector3 horizontalVelocity, float duration)
            {
                _horizontalVelocity = horizontalVelocity;
                _timeRemaining = duration;
            }

            public bool IsFinished => _timeRemaining <= 0f;

            public float Step(PlayerMovementState movement, bool grounded, float deltaTime, out Vector3 velocity)
            {
                float time = Mathf.Min(_timeRemaining, deltaTime);
                _timeRemaining -= time;
                velocity = _horizontalVelocity;
                if (grounded)
                {
                    movement.SetVelocity(movement.HorizontalVelocity, PlayerMovementState.GroundedVerticalSpeed);
                    velocity += Vector3.up * PlayerMovementState.GroundedVerticalSpeed;
                }

                return time;
            }
        }
    }
}
