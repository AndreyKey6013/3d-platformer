using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Project
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovementView : MonoBehaviour
    {
        [SerializeField] private CharacterController _controller;
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private InputActionAsset _inputActions;

        private MovePlayer _movePlayer;
        private InputActionAsset _inputInstance;
        private InputAction _moveAction;
        private InputAction _sprintAction;
        private InputAction _jumpAction;

        [Inject]
        private void Construct(MovePlayer movePlayer)
        {
            _movePlayer = movePlayer;
        }

        internal void Initialize()
        {
            if (_inputInstance != null)
            {
                return;
            }

            if (_controller == null || _cameraTransform == null || _inputActions == null)
            {
                Debug.LogError("Assign the character controller, camera, and input actions in the Inspector.", this);
                enabled = false;
                return;
            }

            _inputInstance = Instantiate(_inputActions);
            InputActionMap playerActions = _inputInstance.FindActionMap("Player", throwIfNotFound: true);
            _moveAction = playerActions.FindAction("Move", throwIfNotFound: true);
            _sprintAction = playerActions.FindAction("Sprint", throwIfNotFound: true);
            _jumpAction = playerActions.FindAction("Jump", throwIfNotFound: true);

            if (isActiveAndEnabled)
            {
                EnableInput();
            }
        }

        internal void StartDash()
        {
            if (_moveAction == null || !isActiveAndEnabled)
            {
                return;
            }

            _movePlayer.StartDash(_moveAction.ReadValue<Vector2>(), _cameraTransform.rotation, transform.forward);
        }

        internal void StartLift()
        {
            if (_moveAction == null || !isActiveAndEnabled)
            {
                return;
            }

            _movePlayer.StartLift();
        }

        internal void Teleport(Vector3 position, Quaternion rotation)
        {
            bool controllerEnabled = _controller.enabled;
            _controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            _controller.enabled = controllerEnabled;

            if (controllerEnabled)
            {
                _controller.Move(Vector3.zero);
            }
        }

        private void OnEnable()
        {
            EnableInput();
        }

        private void OnDisable()
        {
            _moveAction?.Disable();
            _sprintAction?.Disable();
            _jumpAction?.Disable();
        }

        private void OnDestroy()
        {
            if (_inputInstance != null)
            {
                Destroy(_inputInstance);
            }
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (_moveAction == null || _sprintAction == null || _jumpAction == null || deltaTime <= 0f)
            {
                return;
            }

            Vector3 velocity = _movePlayer.Step(
                _moveAction.ReadValue<Vector2>(),
                _cameraTransform.rotation,
                _sprintAction.IsPressed(),
                _controller.isGrounded,
                _jumpAction.WasPressedThisFrame(),
                deltaTime);

            CollisionFlags contacts = _controller.Move(velocity * deltaTime);
            if ((contacts & CollisionFlags.Above) != 0)
            {
                _movePlayer.StopAscent();
            }

            Vector3 heading = Vector3.ProjectOnPlane(velocity, Vector3.up);
            if (heading.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(heading);
            }
        }

        private void EnableInput()
        {
            _moveAction?.Enable();
            _sprintAction?.Enable();
            _jumpAction?.Enable();
        }
    }
}
