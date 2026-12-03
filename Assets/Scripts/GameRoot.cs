using System;
using UnityEngine;
using Zenject;

namespace Project
{
    public sealed class GameRoot : MonoInstaller, IInitializable
    {
        [SerializeField] private PlayerMovementSettings _movementSettings = new PlayerMovementSettings();
        [SerializeField] private PlayerMovementView _playerMovementView;
        [SerializeField] private ThirdPersonCameraView _cameraView;
        [SerializeField] private CardInventoryView _cardInventoryView;
        [SerializeField] private CardPickupView[] _cardPickups = Array.Empty<CardPickupView>();

        private ManageCardInventory _inventoryActions;

        public override void InstallBindings()
        {
            Container.BindInstance(_movementSettings);
            Container.Bind<PlayerMovementState>().AsSingle();
            Container.Bind<MovePlayer>().AsSingle();
            Container.Bind<CardInventory>().AsSingle();
            Container.Bind<ManageCardInventory>().AsSingle();
            Container.Bind<IInitializable>().FromInstance(this);
        }

        public void Initialize()
        {
            if (_playerMovementView == null || _cameraView == null || _cardInventoryView == null)
            {
                Debug.LogError("Assign the player movement view, third-person camera, and card inventory view in the Inspector.", this);
                return;
            }

            _cameraView.Initialize();
            _playerMovementView.Initialize();
            _cardInventoryView.Initialize();

            if (_inventoryActions == null)
            {
                _inventoryActions = Container.Resolve<ManageCardInventory>();
                _inventoryActions.CardActivated += ActivateCard;
            }

            foreach (CardPickupView pickup in _cardPickups)
            {
                if (pickup == null)
                {
                    Debug.LogError("Assign every card pickup in the Inspector.", this);
                    continue;
                }

                pickup.Initialize(_playerMovementView);
            }
        }

        private void OnDestroy()
        {
            if (_inventoryActions != null)
            {
                _inventoryActions.CardActivated -= ActivateCard;
            }
        }

        private void ActivateCard(AbilityCard card)
        {
            switch (card.Definition.Type)
            {
                case CardType.Dash:
                    _playerMovementView.StartDash();
                    break;
                case CardType.Lift:
                    _playerMovementView.StartLift();
                    break;
            }
        }
    }
}
