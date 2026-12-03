using UnityEngine;
using UnityEngine.InputSystem;

namespace Project
{
    [DefaultExecutionOrder(-10)]
    public sealed class ThirdPersonCameraView : MonoBehaviour
    {
        private const float ObstructionRadius = 0.35f;
        private const float ObstructionPadding = 0.03f;

        [SerializeField] private Transform _target;
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField, Min(0.1f)] private float _distance = 7.5f;
        [SerializeField, Min(0f)] private float _targetHeight = 1.1f;
        [SerializeField, Min(0.01f)] private float _followTime = 0.1f;
        [SerializeField, Min(0f)] private float _lookSensitivity = 0.2f;
        [SerializeField, Range(5f, 85f)] private float _minimumPitch = 15f;
        [SerializeField, Range(5f, 85f)] private float _maximumPitch = 65f;

        private readonly RaycastHit[] _obstructionHits = new RaycastHit[8];
        private InputAction _lookAction;
        private InputAction _orbitAction;
        private Vector3 _focusPosition;
        private Vector3 _followVelocity;
        private float _startYaw;
        private float _startPitch;
        private float _yaw;
        private float _pitch;
        private bool _cursorCaptured;
        private CursorLockMode _previousCursorLock;

        internal void Initialize()
        {
            if (_orbitAction != null)
            {
                return;
            }

            if (_target == null || _inputActions == null)
            {
                Debug.LogError("Assign the camera target and input actions in the Inspector.", this);
                enabled = false;
                return;
            }

            InputActionMap playerActions = _inputActions.FindActionMap("Player", throwIfNotFound: true);
            _lookAction = playerActions.FindAction("Look", throwIfNotFound: true).Clone();
            _lookAction.bindingMask = InputBinding.MaskByGroup("Keyboard&Mouse");
            _orbitAction = playerActions.FindAction("OrbitCamera", throwIfNotFound: true).Clone();

            Vector3 angles = transform.eulerAngles;
            _startYaw = angles.y;
            _startPitch = ClampPitch(Mathf.DeltaAngle(0f, angles.x));
            ResetPose();

            if (isActiveAndEnabled)
            {
                EnableInput();
            }
        }

        internal void ResetPose()
        {
            if (_orbitAction == null || _target == null)
            {
                return;
            }

            ReleaseCursor();
            _yaw = _startYaw;
            _pitch = _startPitch;
            _followVelocity = Vector3.zero;
            _focusPosition = _target.position + Vector3.up * _targetHeight;
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 desiredPosition = _focusPosition - rotation * Vector3.forward * _distance;
            transform.SetPositionAndRotation(ResolveObstruction(_focusPosition, desiredPosition), rotation);
        }

        private void Update()
        {
            if (_orbitAction == null || !_orbitAction.IsPressed() || Time.deltaTime <= 0f)
            {
                ReleaseCursor();
                return;
            }

            if (!_cursorCaptured)
            {
                _previousCursorLock = Cursor.lockState;
                Cursor.lockState = CursorLockMode.Locked;
                _cursorCaptured = true;
            }

            Vector2 look = _lookAction.ReadValue<Vector2>() * _lookSensitivity;
            _yaw = Mathf.Repeat(_yaw + look.x, 360f);
            _pitch = ClampPitch(_pitch - look.y);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        private void LateUpdate()
        {
            if (_orbitAction == null || _target == null || Time.deltaTime <= 0f)
            {
                return;
            }

            Vector3 focus = _target.position + Vector3.up * _targetHeight;
            _focusPosition = Vector3.SmoothDamp(_focusPosition, focus, ref _followVelocity, _followTime);
            Vector3 desiredPosition = _focusPosition - transform.forward * _distance;
            transform.position = ResolveObstruction(focus, desiredPosition);
        }

        private void OnEnable()
        {
            EnableInput();
        }

        private void OnDisable()
        {
            _lookAction?.Disable();
            _orbitAction?.Disable();
            ReleaseCursor();
        }

        private void OnDestroy()
        {
            _lookAction?.Dispose();
            _orbitAction?.Dispose();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                ReleaseCursor();
            }
        }

        private void EnableInput()
        {
            _lookAction?.Enable();
            _orbitAction?.Enable();
        }

        private Vector3 ResolveObstruction(Vector3 focus, Vector3 desiredPosition)
        {
            Vector3 offset = desiredPosition - focus;
            float distance = offset.magnitude;
            if (distance <= Mathf.Epsilon)
            {
                return desiredPosition;
            }

            Vector3 direction = offset / distance;
            RaycastHit[] hits = _obstructionHits;
            int hitCount = Physics.SphereCastNonAlloc(focus, ObstructionRadius, direction, hits, distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (hitCount == hits.Length)
            {
                hits = Physics.SphereCastAll(focus, ObstructionRadius, direction, distance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                hitCount = hits.Length;
            }

            float clearDistance = distance;
            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = hits[i];
                if (!hit.collider.transform.IsChildOf(_target))
                {
                    clearDistance = Mathf.Min(clearDistance, Mathf.Max(0f, hit.distance - ObstructionPadding));
                }
            }

            return focus + direction * clearDistance;
        }

        private float ClampPitch(float pitch)
        {
            return Mathf.Clamp(pitch, Mathf.Min(_minimumPitch, _maximumPitch), Mathf.Max(_minimumPitch, _maximumPitch));
        }

        private void ReleaseCursor()
        {
            if (!_cursorCaptured)
            {
                return;
            }

            Cursor.lockState = _previousCursorLock;
            _cursorCaptured = false;
        }
    }
}
