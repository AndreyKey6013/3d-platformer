using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Project
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private string _gameScene;
        [SerializeField] private GameObject _mainPanel;
        [SerializeField] private GameObject _controlsPanel;
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _controlsButton;
        [SerializeField] private Button _backButton;
        [SerializeField] private GameObject _quitButton;

        private InputAction _cancelAction;
        private bool _loading;

        private void OnEnable()
        {
            _cancelAction = _inputActions.FindAction("UI/Cancel", throwIfNotFound: true).Clone();
            _cancelAction.Enable();
        }

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput = false;
            WebGLInput.stickyCursorLock = false;
            _quitButton.SetActive(false);
#endif
            _playButton.Select();
        }

        private void Update()
        {
            if (_controlsPanel.activeSelf && _cancelAction.WasPressedThisFrame())
            {
                CloseControls();
            }
        }

        private void OnDisable()
        {
            _cancelAction?.Dispose();
            _cancelAction = null;
        }

        public void StartGame()
        {
            if (_loading)
            {
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(_gameScene))
            {
                Debug.LogError($"The game scene '{_gameScene}' is missing from the build list.", this);
                return;
            }

            _loading = true;
            SceneManager.LoadScene(_gameScene);
        }

        public void OpenControls()
        {
            _mainPanel.SetActive(false);
            _controlsPanel.SetActive(true);
            _backButton.Select();
        }

        public void CloseControls()
        {
            _controlsPanel.SetActive(false);
            _mainPanel.SetActive(true);
            _controlsButton.Select();
        }

        public void Quit() => RoomMenuView.Exit();
    }
}
