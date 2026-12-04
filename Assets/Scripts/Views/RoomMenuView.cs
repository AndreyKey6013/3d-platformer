using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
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
        [SerializeField] private Button _settingsButton;
        [SerializeField] private GameObject _pauseScreen;
        [SerializeField] private Button _continueButton;
        [SerializeField] private GameObject _victoryScreen;
        [SerializeField] private Button _playAgainButton;
        [SerializeField] private AudioSource _uiAudio;
        [SerializeField] private AudioClip _menuClick;
        [SerializeField] private string _mainMenuScene;
        [SerializeField] private string _firstRoomScene;

        private InputAction _pauseAction;
        private FirstPersonCameraView _cameraView;
        private RoomResetView _roomReset;
        private Screen _screen;
        private float _timeScaleBeforePause;
        private bool _loading;

        internal void Initialize(FirstPersonCameraView cameraView, RoomResetView roomReset)
        {
            if (_pauseAction != null)
            {
                return;
            }

            if (_inputActions == null || cameraView == null || roomReset == null)
            {
                Debug.LogError("Assign the input actions, camera, and room reset before initializing the room menu.", this);
                enabled = false;
                return;
            }

            _cameraView = cameraView;
            _roomReset = roomReset;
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

        private void LateUpdate()
        {
            if (_screen != Screen.Playing && _roomReset.WasResetPressedThisFrame)
            {
                Restart();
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

        internal void CompleteRoom(string nextRoomScene)
        {
            if (_screen != Screen.Playing)
            {
                return;
            }

            if (string.IsNullOrEmpty(nextRoomScene))
            {
                Show(Screen.Victory);
                return;
            }

            LoadScene(nextRoomScene);
        }

        internal void TogglePause()
        {
            if (_screen == Screen.Victory)
            {
                return;
            }

            PlayClick();
            Show(_screen == Screen.Paused ? Screen.Playing : Screen.Paused);
        }

        internal void Resume()
        {
            PlayClick();
            Show(Screen.Playing);
        }

        internal void Restart()
        {
            PlayClick();
            if (_screen == Screen.Victory)
            {
                LoadScene(_firstRoomScene);
                return;
            }

            _roomReset.RestoreRoom();
            Show(Screen.Playing);
        }

        private void PlayClick()
        {
            if (_uiAudio != null && _menuClick != null)
            {
                _uiAudio.PlayOneShot(_menuClick);
            }
        }

        internal static void Exit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        internal void ReturnToMainMenu() => LoadScene(_mainMenuScene);

        private void LoadScene(string sceneName)
        {
            if (_loading)
            {
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"The scene '{sceneName}' is missing from the build list.", this);
                return;
            }

            _loading = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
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
