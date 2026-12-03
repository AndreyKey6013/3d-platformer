using System;

namespace Project
{
    public sealed class ManageCardInventory
    {
        private readonly CardInventory _inventory;

        public event Action<AbilityCard> CardActivated;

        public ManageCardInventory(CardInventory inventory)
        {
            if (inventory == null)
            {
                throw new ArgumentNullException(nameof(inventory));
            }

            _inventory = inventory;
        }

        public bool TryCollect(AbilityCard card)
        {
            return _inventory.TryAdd(card);
        }

        public bool TryActivateSelected()
        {
            AbilityCard card = _inventory.TakeSelected();
            if (card == null)
            {
                return false;
            }

            CardActivated?.Invoke(card);
            return true;
        }

        public void ChangeSelection(bool next)
        {
            int count = _inventory.Count;
            if (count < 2)
            {
                return;
            }

            int offset = next ? 1 : -1;
            int index = (_inventory.SelectedIndex + offset + count) % count;
            _inventory.Select(index);
        }
    }
}
