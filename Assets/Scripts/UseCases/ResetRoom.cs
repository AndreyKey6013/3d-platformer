using System;

namespace Project
{
    public sealed class ResetRoom
    {
        private readonly PlayerMovementState _movement;
        private readonly CardInventory _inventory;

        public ResetRoom(PlayerMovementState movement, CardInventory inventory)
        {
            if (movement == null)
            {
                throw new ArgumentNullException(nameof(movement));
            }

            if (inventory == null)
            {
                throw new ArgumentNullException(nameof(inventory));
            }

            _movement = movement;
            _inventory = inventory;
        }

        public void Execute()
        {
            _movement.Reset();
            _inventory.Clear();
        }
    }
}
