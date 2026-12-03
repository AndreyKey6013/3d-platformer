using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zenject;

namespace Project
{
    public sealed class CardInventoryView : MonoBehaviour
    {
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private Text _cardName;
        [SerializeField] private Text _cardSymbol;
        [SerializeField] private Text _selection;

        private ManageCardInventory _inventoryActions;
        private CardInventory _inventory;
        private InputAction _previousAction;
        private InputAction _nextAction;

        [Inject]
        private void Construct(CardInventory inventory, ManageCardInventory inventoryActions)
        {
            _inventory = inventory;
            _inventoryActions = inventoryActions;
        }

        internal void Initialize()
        {
            if (_nextAction != null)
            {
                return;
            }

            if (_inputActions == null || _cardName == null || _cardSymbol == null || _selection == null)
            {
                Debug.LogError("Assign the inventory input actions and text fields in the Inspector.", this);
                enabled = false;
                return;
            }

            InputActionMap playerActions = _inputActions.FindActionMap("Player", throwIfNotFound: true);
            _previousAction = playerActions.FindAction("Previous", throwIfNotFound: true).Clone();
            _nextAction = playerActions.FindAction("Next", throwIfNotFound: true).Clone();

            if (isActiveAndEnabled)
            {
                EnableInventory();
            }
        }

        private void Update()
        {
            if (_nextAction == null)
            {
                return;
            }

            bool previous = _previousAction.WasPressedThisFrame();
            bool next = _nextAction.WasPressedThisFrame();
            if (previous == next)
            {
                return;
            }

            _inventoryActions.ChangeSelection(next);
        }

        private void OnEnable()
        {
            EnableInventory();
        }

        private void OnDisable()
        {
            if (_nextAction == null)
            {
                return;
            }

            _inventory.Changed -= Refresh;
            _previousAction.Disable();
            _nextAction.Disable();
        }

        private void OnDestroy()
        {
            _previousAction?.Dispose();
            _nextAction?.Dispose();
        }

        private void EnableInventory()
        {
            if (_nextAction == null)
            {
                return;
            }

            _inventory.Changed += Refresh;
            _previousAction.Enable();
            _nextAction.Enable();
            Refresh();
        }

        private void Refresh()
        {
            AbilityCard card = _inventory.SelectedCard;
            if (card == null)
            {
                _cardName.text = "Нет карт";
                _cardSymbol.text = string.Empty;
                _selection.text = string.Empty;
                return;
            }

            _cardName.text = card.Definition.DisplayName;
            _cardSymbol.text = card.Definition.Symbol;
            string position = $"{_inventory.SelectedIndex + 1} из {_inventory.Count}";
            _selection.text = _inventory.Count > 1 ? $"Q    {position}    E" : position;
        }
    }
}
