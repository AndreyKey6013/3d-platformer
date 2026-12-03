using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using Zenject;

namespace Project
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovementView : MonoBehaviour
    {
        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int Grounded = Animator.StringToHash("Grounded");
        private static readonly int VerticalSpeed = Animator.StringToHash("VerticalSpeed");
        private static readonly int MovementOverride = Animator.StringToHash("MovementOverride");
        private static readonly int Locomotion = Animator.StringToHash("Base Layer.Locomotion");

        [SerializeField] private CharacterController _controller;
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private Animator _animator;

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

            if (_animator != null)
            {
                foreach (Renderer renderer in _animator.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                }
            }

            if (isActiveAndEnabled)
            {
                EnableInput();
            }
        }

        internal void ActivateCard(AbilityCard card)
        {
            if (_moveAction == null || !isActiveAndEnabled)
            {
                return;
            }

            _movePlayer.ActivateAbility(card.Definition.Ability, _moveAction.ReadValue<Vector2>(), _cameraTransform.rotation, transform.forward);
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

            if (_animator != null)
            {
                _animator.SetFloat(Speed, 0f);
                _animator.SetFloat(VerticalSpeed, 0f);
                _animator.SetBool(Grounded, true);
                _animator.SetBool(MovementOverride, false);
                _animator.Play(Locomotion, 0, 0f);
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

            bool movementOverridden = _movePlayer.IsOverridingMovement;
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

            if (_animator != null)
            {
                if (!movementOverridden)
                {
                    Vector3 planarVelocity = Vector3.ProjectOnPlane(_controller.velocity, Vector3.up);
                    _animator.SetFloat(Speed, planarVelocity.magnitude, 0.08f, deltaTime);
                }

                float verticalSpeed = (contacts & CollisionFlags.Above) != 0 ? 0f : velocity.y;
                _animator.SetFloat(VerticalSpeed, verticalSpeed);
                _animator.SetBool(Grounded, _controller.isGrounded && verticalSpeed <= 0f);
                _animator.SetBool(MovementOverride, movementOverridden);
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
