using UnityEngine;

namespace Project
{
    [CreateAssetMenu(menuName = "Project/Abilities/Lift")]
    public sealed class LiftAbility : CardAbility
    {
        [SerializeField, Min(0.01f)] private float _height = 2.7f;

        public override void Activate(ActivationContext context)
        {
            float launchSpeed = Mathf.Sqrt(2f * context.Gravity * _height);
            context.Movement.ApplyVerticalImpulse(launchSpeed);
        }
    }
}
