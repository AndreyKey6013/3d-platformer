using System;
using System.Collections.Generic;

namespace Project
{
    public sealed class CardInventory
    {
        private readonly List<AbilityCard> _cards = new List<AbilityCard>();

        public event Action Changed;

        public int Count => _cards.Count;
        public int SelectedIndex { get; private set; } = -1;
        public AbilityCard SelectedCard => SelectedIndex >= 0 ? _cards[SelectedIndex] : null;

        internal bool TryAdd(AbilityCard card)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }

            if (_cards.Contains(card))
            {
                return false;
            }

            _cards.Add(card);
            if (SelectedIndex < 0)
            {
                SelectedIndex = 0;
            }

            Changed?.Invoke();
            return true;
        }

        internal void Select(int index)
        {
            if (index < 0 || index >= _cards.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (SelectedIndex == index)
            {
                return;
            }

            SelectedIndex = index;
            Changed?.Invoke();
        }
    }
}
