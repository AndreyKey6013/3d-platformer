using UnityEngine;
using Zenject;

namespace Project
{
    [RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
    public sealed class CardPickupView : MonoBehaviour
    {
        [SerializeField] private CardDefinition _definition;
        [SerializeField] private TextMesh _symbol;

        private ManageCardInventory _inventoryActions;
        private PlayerMovementView _player;
        private AbilityCard _card;
        private Vector3 _startPosition;
        private Quaternion _startRotation;

        [Inject]
        private void Construct(ManageCardInventory inventoryActions)
        {
            _inventoryActions = inventoryActions;
        }

        internal void Initialize(PlayerMovementView player)
        {
            if (_card != null)
            {
                return;
            }

            if (_definition == null || _definition.Ability == null || _symbol == null || player == null)
            {
                Debug.LogError("Assign a card definition with an ability, a symbol, and the player before initializing the pickup.", this);
                enabled = false;
                return;
            }

            _player = player;
            _startPosition = transform.position;
            _startRotation = transform.rotation;
            _card = new AbilityCard(_definition);
            _symbol.text = _definition.Symbol;
        }

        internal void Restore()
        {
            if (_card == null)
            {
                return;
            }

            transform.SetPositionAndRotation(_startPosition, _startRotation);
            _card = new AbilityCard(_definition);
            gameObject.SetActive(true);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_card == null || _player == null || !isActiveAndEnabled || other.gameObject != _player.gameObject)
            {
                return;
            }

            if (_inventoryActions.TryCollect(_card))
            {
                gameObject.SetActive(false);
            }
        }
    }
}
