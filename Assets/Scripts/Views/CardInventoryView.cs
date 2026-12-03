using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zenject;

namespace Project
{
    [DefaultExecutionOrder(-5)]
    public sealed class CardInventoryView : MonoBehaviour
    {
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private Text _cardName;
        [SerializeField] private Text _cardSymbol;
        [SerializeField] private Text _selection;

        private readonly List<RaycastResult> _pointerHits = new List<RaycastResult>();
        private ManageCardInventory _inventoryActions;
        private CardInventory _inventory;
        private FirstPersonCameraView _cameraView;
        private InputAction _previousAction;
        private InputAction _nextAction;
        private InputAction _activateAction;
        private InputDevice _activationDevice;

        [Inject]
        private void Construct(CardInventory inventory, ManageCardInventory inventoryActions)
        {
            _inventory = inventory;
            _inventoryActions = inventoryActions;
        }

        internal void Initialize(FirstPersonCameraView cameraView)
        {
            if (_activateAction != null)
            {
                return;
            }

            if (_inputActions == null || _cardName == null || _cardSymbol == null || _selection == null || cameraView == null)
            {
                Debug.LogError("Assign the inventory input actions, text fields, and camera before initializing the inventory.", this);
                enabled = false;
                return;
            }

            _cameraView = cameraView;
            InputActionMap playerActions = _inputActions.FindActionMap("Player", throwIfNotFound: true);
            _previousAction = playerActions.FindAction("Previous", throwIfNotFound: true).Clone();
            _nextAction = playerActions.FindAction("Next", throwIfNotFound: true).Clone();
            _activateAction = playerActions.FindAction("Attack", throwIfNotFound: true).Clone();
            _activateAction.performed += RecordActivationDevice;

            if (isActiveAndEnabled)
            {
                EnableInventory();
            }
        }

        private void Update()
        {
            if (_activateAction == null || Time.timeScale <= 0f)
            {
                return;
            }

            bool previous = _previousAction.WasPressedThisFrame();
            bool next = _nextAction.WasPressedThisFrame();
            if (previous != next)
            {
                _inventoryActions.ChangeSelection(next);
            }

            if (_activateAction.WasPressedThisFrame() &&
                (_activationDevice is not Mouse || _cameraView.IsPointerCaptured) && !IsUiActivation())
            {
                _inventoryActions.TryActivateSelected();
            }
        }

        private bool IsUiActivation()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            if (_activationDevice is Pointer pointer)
            {
                var eventData = new PointerEventData(eventSystem) { position = pointer.position.ReadValue() };
                eventSystem.RaycastAll(eventData, _pointerHits);
                bool hitUi = _pointerHits.Exists(hit => hit.module is GraphicRaycaster);
                _pointerHits.Clear();
                return hitUi;
            }

            GameObject selected = eventSystem.currentSelectedGameObject;
            return _activationDevice is Keyboard && selected != null &&
                selected.TryGetComponent(out Button button) && button.IsInteractable();
        }

        private void RecordActivationDevice(InputAction.CallbackContext context)
        {
            _activationDevice = context.control.device;
        }

        private void OnEnable()
        {
            EnableInventory();
        }

        private void OnDisable()
        {
            if (_activateAction == null)
            {
                return;
            }

            _inventory.Changed -= Refresh;
            _previousAction.Disable();
            _nextAction.Disable();
            _activateAction.Disable();
        }

        private void OnDestroy()
        {
            _previousAction?.Dispose();
            _nextAction?.Dispose();
            _activateAction?.Dispose();
        }

        private void EnableInventory()
        {
            if (_activateAction == null)
            {
                return;
            }

            _inventory.Changed += Refresh;
            _previousAction.Enable();
            _nextAction.Enable();
            _activateAction.Enable();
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
