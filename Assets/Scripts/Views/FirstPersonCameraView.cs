#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project
{
    [DefaultExecutionOrder(-10)]
    [RequireComponent(typeof(Camera))]
    public sealed class FirstPersonCameraView : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField, Min(0f)] private float _eyeHeight = 1.65f;
        [SerializeField, Min(0f)] private float _lookSensitivity = 0.2f;
        [SerializeField, Range(0f, 89f)] private float _pitchLimit = 85f;

        private InputAction _lookAction;
        private InputAction _toggleCursorAction;
        private float _startPitch;
        private float _yaw;
        private float _pitch;
        private bool _gameplayActive = true;
        private bool _hasFocus;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void Relay_SetPointerCaptureEnabled(int enabled);

        [DllImport("__Internal")]
        private static extern int Relay_IsPointerCaptured();

        internal bool IsPointerCaptured => isActiveAndEnabled && _gameplayActive && _hasFocus && Relay_IsPointerCaptured() != 0;
#else
        private bool _wantsCursorLocked = true;
        private bool _nativeLockConfirmed;

        internal bool IsPointerCaptured => isActiveAndEnabled && _gameplayActive && _hasFocus && _wantsCursorLocked;
#endif

        internal void Initialize()
        {
            if (_toggleCursorAction != null)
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
            _toggleCursorAction = playerActions.FindAction("ToggleCursor", throwIfNotFound: true).Clone();

            _hasFocus = Application.isFocused;
            _startPitch = Mathf.Clamp(Mathf.DeltaAngle(0f, transform.eulerAngles.x), -_pitchLimit, _pitchLimit);
            ResetPose();

            if (isActiveAndEnabled)
            {
                EnableInput();
            }
        }

        internal void ResetPose()
        {
            if (_toggleCursorAction == null || _target == null)
            {
                return;
            }

            _yaw = _target.eulerAngles.y;
            _pitch = _startPitch;
            UpdateHeading();
            FollowTarget();
        }

        internal void SetGameplayActive(bool active)
        {
            _gameplayActive = active;
#if !UNITY_WEBGL || UNITY_EDITOR
            _wantsCursorLocked = active;
#endif
            UpdateCursor();
        }

        private void Update()
        {
            if (_toggleCursorAction == null || !_gameplayActive || !_hasFocus || Time.timeScale <= 0f)
            {
                return;
            }

#if !UNITY_WEBGL || UNITY_EDITOR
            if (_nativeLockConfirmed && Cursor.lockState != CursorLockMode.Locked)
            {
                _wantsCursorLocked = false;
                UpdateCursor();
            }

            _nativeLockConfirmed = IsPointerCaptured && Cursor.lockState == CursorLockMode.Locked;

            if (_toggleCursorAction.WasPressedThisFrame())
            {
                _wantsCursorLocked = !IsPointerCaptured;
                UpdateCursor();
                return;
            }

#endif

            if (!IsPointerCaptured || _target == null)
            {
                return;
            }

            Vector2 look = _lookAction.ReadValue<Vector2>() * _lookSensitivity;
            if (look == Vector2.zero)
            {
                return;
            }

            _yaw = Mathf.Repeat(_yaw + look.x, 360f);
            _pitch = Mathf.Clamp(_pitch - look.y, -_pitchLimit, _pitchLimit);
            UpdateHeading();
        }

        private void LateUpdate()
        {
            if (_toggleCursorAction != null && _target != null)
            {
                FollowTarget();
            }
        }

        private void OnEnable()
        {
            EnableInput();
        }

        private void OnDisable()
        {
            if (_toggleCursorAction == null)
            {
                return;
            }

            _lookAction.Disable();
            _toggleCursorAction.Disable();
            UpdateCursor();
        }

        private void OnDestroy()
        {
            _lookAction?.Dispose();
            _toggleCursorAction?.Dispose();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            _hasFocus = hasFocus;
            if (_toggleCursorAction != null && isActiveAndEnabled)
            {
                UpdateCursor();
            }
        }

        private void EnableInput()
        {
            if (_toggleCursorAction == null)
            {
                return;
            }

            _lookAction.Enable();
            _toggleCursorAction.Enable();
            UpdateCursor();
        }

        private void UpdateHeading()
        {
            _target.rotation = Quaternion.Euler(0f, _yaw, 0f);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        private void FollowTarget()
        {
            transform.position = _target.position + Vector3.up * _eyeHeight;
        }

        private void UpdateCursor()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Relay_SetPointerCaptureEnabled(isActiveAndEnabled && _gameplayActive ? 1 : 0);
#else
            bool locked = IsPointerCaptured;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            _nativeLockConfirmed = locked && Cursor.lockState == CursorLockMode.Locked;
            Cursor.visible = !locked;
#endif
        }
    }
}
