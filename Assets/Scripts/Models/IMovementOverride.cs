using UnityEngine;

namespace Project
{
    public interface IMovementOverride
    {
        bool IsFinished { get; }

        // Returns the portion of deltaTime covered by the override velocity.
        float Step(PlayerMovementState movement, bool grounded, float deltaTime, out Vector3 velocity);
    }
}
