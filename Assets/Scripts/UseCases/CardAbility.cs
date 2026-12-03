using UnityEngine;

namespace Project
{
    public abstract class CardAbility : ScriptableObject
    {
        public abstract void Activate(ActivationContext context);

        public readonly struct ActivationContext
        {
            internal ActivationContext(PlayerMovementState movement, Vector3 movementDirection, Vector3 playerForward, float gravity)
            {
                Movement = movement;
                MovementDirection = movementDirection;
                PlayerForward = playerForward;
                Gravity = gravity;
            }

            public PlayerMovementState Movement { get; }
            public Vector3 MovementDirection { get; }
            public Vector3 PlayerForward { get; }
            public float Gravity { get; }
        }
    }
}
