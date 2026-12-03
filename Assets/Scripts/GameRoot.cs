using UnityEngine;
using Zenject;

namespace Project
{
    public sealed class GameRoot : MonoInstaller, IInitializable
    {
        [SerializeField] private PlayerMovementSettings _movementSettings = new PlayerMovementSettings();
        [SerializeField] private PlayerMovementView _playerMovementView;
        [SerializeField] private ThirdPersonCameraView _cameraView;

        public override void InstallBindings()
        {
            Container.BindInstance(_movementSettings);
            Container.Bind<PlayerMovementState>().AsSingle();
            Container.Bind<MovePlayer>().AsSingle();
            Container.Bind<IInitializable>().FromInstance(this);
        }

        public void Initialize()
        {
            if (_playerMovementView == null || _cameraView == null)
            {
                Debug.LogError("Assign the player movement view and third-person camera in the Inspector.", this);
                return;
            }

            _cameraView.Initialize();
            _playerMovementView.Initialize();
        }
    }
}
