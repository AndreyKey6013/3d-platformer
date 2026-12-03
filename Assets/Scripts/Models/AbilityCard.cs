using System;

namespace Project
{
    public sealed class AbilityCard
    {
        public AbilityCard(CardDefinition definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            Definition = definition;
        }

        public CardDefinition Definition { get; }
    }
}
