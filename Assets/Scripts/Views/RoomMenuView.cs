using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project
{
    [DefaultExecutionOrder(-20)]
    public sealed class RoomMenuView : MonoBehaviour
    {
        private enum Screen
        {
            Playing,
            Paused,
            Victory
        }

        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private RoomResetView _roomReset;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private GameObject _pauseScreen;
        [SerializeField] private Button _continueButton;
        [SerializeField] private GameObject _victoryScreen;
        [SerializeField] private Button _playAgainButton;

        private InputAction _pauseAction;
        private FirstPersonCameraView _cameraView;
        private Screen _screen;
        private float _timeScaleBeforePause;

        internal void Initialize(FirstPersonCameraView cameraView)
        {
            if (_pauseAction != null)
            {
                return;
            }

            if (_inputActions == null || cameraView == null)
            {
                Debug.LogError("Assign the input actions and camera before initializing the room menu.", this);
                enabled = false;
                return;
            }

            _cameraView = cameraView;
            _pauseAction = _inputActions.FindAction("UI/Cancel", throwIfNotFound: true).Clone();
            if (isActiveAndEnabled)
            {
                _pauseAction.Enable();
            }
        }

        private void OnEnable()
        {
            _pauseAction?.Enable();
        }

        private void Update()
        {
            if (_pauseAction != null && _pauseAction.WasPressedThisFrame())
            {
                TogglePause();
            }
        }

        private void OnDisable()
        {
            _pauseAction?.Disable();
            Show(Screen.Playing);
        }

        private void OnDestroy()
        {
            _pauseAction?.Dispose();
        }

        internal void ShowVictory()
        {
            if (_screen == Screen.Playing)
            {
                Show(Screen.Victory);
            }
        }

        internal void TogglePause()
        {
            if (_screen == Screen.Victory)
            {
                return;
            }

            Show(_screen == Screen.Paused ? Screen.Playing : Screen.Paused);
        }

        internal void Resume()
        {
            Show(Screen.Playing);
        }

        internal void Restart()
        {
            _roomReset.RestoreRoom();
            Show(Screen.Playing);
        }

        internal static void Exit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private void Show(Screen screen)
        {
            if (_screen == screen)
            {
                return;
            }

            if (screen == Screen.Playing)
            {
                Time.timeScale = _timeScaleBeforePause;
            }
            else
            {
                _timeScaleBeforePause = Time.timeScale;
                Time.timeScale = 0f;
            }

            _screen = screen;
            if (_cameraView != null)
            {
                _cameraView.SetGameplayActive(screen == Screen.Playing);
            }

            _settingsButton.gameObject.SetActive(screen == Screen.Playing);
            _pauseScreen.SetActive(screen == Screen.Paused);
            _victoryScreen.SetActive(screen == Screen.Victory);
            EventSystem.current?.SetSelectedGameObject(screen switch
            {
                Screen.Paused => _continueButton.gameObject,
                Screen.Victory => _playAgainButton.gameObject,
                _ => null
            });
        }
    }
}
