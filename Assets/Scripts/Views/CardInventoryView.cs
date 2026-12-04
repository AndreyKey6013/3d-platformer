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
        [SerializeField] private Image _cardIcon;
        [SerializeField] private Image _accent;
        [SerializeField] private Color _emptyAccent = new Color32(138, 157, 163, 255);
        [SerializeField] private string _emptyCardName = "Нет карт";
        [SerializeField] private string _emptyCardSymbol = "–";
        [SerializeField] private GameObject _activateHint;
        [SerializeField] private GameObject _cycleHints;
        [SerializeField] private AudioSource _uiAudio;
        [SerializeField] private AudioClip _selectionClick;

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
                int selectedIndex = _inventory.SelectedIndex;
                _inventoryActions.ChangeSelection(next);
                if (_inventory.SelectedIndex != selectedIndex && _uiAudio != null && _selectionClick != null)
                {
                    _uiAudio.PlayOneShot(_selectionClick);
                }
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
            CardDefinition card = _inventory.SelectedCard?.Definition;
            _cardName.text = card != null ? card.DisplayName : _emptyCardName;
            _cardSymbol.text = card != null ? card.Symbol : (_cardIcon != null ? _emptyCardSymbol : string.Empty);

            if (_cardIcon != null)
            {
                _cardIcon.sprite = card != null ? card.Icon : null;
                _cardIcon.enabled = _cardIcon.sprite != null;
                _cardSymbol.enabled = !_cardIcon.enabled;
                if (card != null)
                {
                    _cardIcon.color = card.Accent;
                    _cardSymbol.color = card.Accent;
                }
            }

            if (_accent != null)
            {
                _accent.color = card != null ? card.Accent : _emptyAccent;
                if (card == null)
                {
                    _cardSymbol.color = _emptyAccent;
                }
            }

            if (_activateHint != null)
            {
                _activateHint.SetActive(card != null);
            }

            int count = _inventory.Count;
            string position = card != null ? $"{_inventory.SelectedIndex + 1} из {count}" : string.Empty;
            if (_cycleHints != null)
            {
                _cycleHints.SetActive(count > 1);
                _selection.gameObject.SetActive(count > 1);
                _selection.text = count > 1 ? position : string.Empty;
            }
            else
            {
                _selection.text = count > 1 ? $"Q    {position}    E" : position;
            }
        }
    }
}
