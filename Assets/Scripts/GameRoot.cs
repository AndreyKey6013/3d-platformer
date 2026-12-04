using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Project
{
    public sealed class GameRoot : MonoInstaller, IInitializable
    {
        [SerializeField] private PlayerMovementSettings _movementSettings = new PlayerMovementSettings();
        [SerializeField] private PlayerMovementView _playerMovementView;
        [SerializeField] private FirstPersonCameraView _cameraView;
        [SerializeField] private CardInventoryView _cardInventoryView;
        [SerializeField] private CardPickupView[] _cardPickups = Array.Empty<CardPickupView>();
        [SerializeField] private RoomResetView _roomResetView;
        [SerializeField] private RoomMenuView _roomMenuView;

        private ManageCardInventory _inventoryActions;

        public override void InstallBindings()
        {
            Container.BindInstance(_movementSettings);
            Container.Bind<PlayerMovementState>().AsSingle();
            Container.Bind<MovePlayer>().AsSingle();
            Container.Bind<CardInventory>().AsSingle();
            Container.Bind<ManageCardInventory>().AsSingle();
            Container.Bind<ResetRoom>().AsSingle();
            Container.Bind<IInitializable>().FromInstance(this);

            if (_roomMenuView != null)
            {
                var menuCommands = new Dictionary<RoomMenuAction, RoomMenuCommand>
                {
                    [RoomMenuAction.OpenPause] = new RoomMenuCommand(_roomMenuView.TogglePause),
                    [RoomMenuAction.Continue] = new RoomMenuCommand(_roomMenuView.Resume),
                    [RoomMenuAction.Restart] = new RoomMenuCommand(_roomMenuView.Restart),
                    [RoomMenuAction.Exit] = new RoomMenuCommand(RoomMenuView.Exit),
                    [RoomMenuAction.MainMenu] = new RoomMenuCommand(_roomMenuView.ReturnToMainMenu)
                };

                Container.Bind<RoomMenuCommand>()
                    .FromMethod(context => menuCommands[((RoomMenuButton)context.ObjectInstance).Action])
                    .AsTransient()
                    .WhenInjectedInto<RoomMenuButton>();
            }
        }

        public void Initialize()
        {
            if (_playerMovementView == null || _cameraView == null || _cardInventoryView == null || _roomResetView == null)
            {
                Debug.LogError("Assign the player, camera, inventory, and room reset views in the Inspector.", this);
                return;
            }

            _cameraView.Initialize();
            _playerMovementView.Initialize();
            _cardInventoryView.Initialize(_cameraView);

            if (_inventoryActions == null)
            {
                _inventoryActions = Container.Resolve<ManageCardInventory>();
                _inventoryActions.CardActivated += _playerMovementView.ActivateCard;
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

            _roomResetView.Initialize(_playerMovementView, _cameraView, _cardPickups);
            if (_roomMenuView != null)
            {
                _roomMenuView.Initialize(_cameraView, _roomResetView);
            }
        }

        private void OnDestroy()
        {
            if (_inventoryActions != null)
            {
                _inventoryActions.CardActivated -= _playerMovementView.ActivateCard;
            }
        }
    }
}
