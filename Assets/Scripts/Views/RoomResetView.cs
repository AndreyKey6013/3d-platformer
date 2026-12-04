using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Project
{
    [DefaultExecutionOrder(10)]
    public sealed class RoomResetView : MonoBehaviour
    {
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private float _fallHeight = -5f;

        private ResetRoom _resetRoom;
        private PlayerMovementView _player;
        private FirstPersonCameraView _cameraView;
        private CardPickupView[] _pickups;
        private InputAction _resetAction;

        internal bool WasResetPressedThisFrame => _resetAction?.WasPressedThisFrame() == true;

        [Inject]
        private void Construct(ResetRoom resetRoom)
        {
            _resetRoom = resetRoom;
        }

        internal void Initialize(PlayerMovementView player, FirstPersonCameraView cameraView, CardPickupView[] pickups)
        {
            if (_resetAction != null)
            {
                return;
            }

            if (_spawnPoint == null || _inputActions == null || player == null || cameraView == null || pickups == null)
            {
                Debug.LogError("Assign the spawn point, input actions, and room objects before initializing room reset.", this);
                enabled = false;
                return;
            }

            if (_spawnPoint.position.y <= _fallHeight)
            {
                Debug.LogError("Place the spawn point above the fall height.", this);
                enabled = false;
                return;
            }

            _player = player;
            _cameraView = cameraView;
            _pickups = pickups;
            InputActionMap playerActions = _inputActions.FindActionMap("Player", throwIfNotFound: true);
            _resetAction = playerActions.FindAction("ResetRoom", throwIfNotFound: true).Clone();

            if (isActiveAndEnabled)
            {
                _resetAction.Enable();
            }
        }

        private void Update()
        {
            if (_resetAction == null || _player == null || Time.timeScale <= 0f)
            {
                return;
            }

            if (WasResetPressedThisFrame || _player.transform.position.y < _fallHeight)
            {
                RestoreRoom();
            }
        }

        private void OnEnable()
        {
            _resetAction?.Enable();
        }

        private void OnDisable()
        {
            _resetAction?.Disable();
        }

        private void OnDestroy()
        {
            _resetAction?.Dispose();
        }

        internal void RestoreRoom()
        {
            _resetRoom.Execute();
            _player.Teleport(_spawnPoint.position, _spawnPoint.rotation);

            foreach (CardPickupView pickup in _pickups)
            {
                if (pickup != null)
                {
                    pickup.Restore();
                }
            }

            Physics.SyncTransforms();
            _cameraView.ResetPose();
        }
    }
}
