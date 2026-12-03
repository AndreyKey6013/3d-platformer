using System;

namespace Project
{
    public sealed class AbilityCard
    {
        private bool _pickedUp;

        public AbilityCard(CardDefinition definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (definition.Ability == null)
            {
                throw new ArgumentException("The card definition must reference an ability.", nameof(definition));
            }

            Definition = definition;
        }

        public CardDefinition Definition { get; }

        internal bool TryPickUp()
        {
            if (_pickedUp)
            {
                return false;
            }

            _pickedUp = true;
            return true;
        }
    }
}
