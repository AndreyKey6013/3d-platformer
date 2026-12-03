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

            if (!card.TryPickUp())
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

        internal AbilityCard TakeSelected()
        {
            AbilityCard card = SelectedCard;
            if (card == null)
            {
                return null;
            }

            _cards.RemoveAt(SelectedIndex);
            if (SelectedIndex == _cards.Count)
            {
                SelectedIndex = _cards.Count == 0 ? -1 : 0;
            }

            Changed?.Invoke();
            return card;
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

        internal void Clear()
        {
            if (_cards.Count == 0)
            {
                return;
            }

            _cards.Clear();
            SelectedIndex = -1;
            Changed?.Invoke();
        }
    }
}
