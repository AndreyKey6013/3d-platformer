using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project
{
    public sealed class ControlsHudView : MonoBehaviour
    {
        private const string Unbound = "—";
        private static readonly InputBinding Desktop = InputBinding.MaskByGroup("Keyboard&Mouse");

        [Serializable]
        private struct Prompt
        {
            public string ActionPath;
            public Text Label;
            public Image RightMouseGlyph;
        }

        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private Text _movement;
        [SerializeField] private Prompt[] _prompts = Array.Empty<Prompt>();

        private void OnEnable()
        {
            Refresh();
            InputSystem.onActionChange += OnActionChange;
        }

        private void OnDisable()
        {
            InputSystem.onActionChange -= OnActionChange;
        }

        private void OnActionChange(object source, InputActionChange change)
        {
            if (ReferenceEquals(source, _inputActions) && change == InputActionChange.BoundControlsChanged)
            {
                Refresh();
            }
        }

        private void Refresh()
        {
            if (_movement != null)
            {
                InputAction move = _inputActions.FindAction("Player/Move", throwIfNotFound: true);
                _movement.text = $"{BindingLabel(move, "up")} {BindingLabel(move, "left")} " +
                                 $"{BindingLabel(move, "down")} {BindingLabel(move, "right")}";
            }

            foreach (Prompt prompt in _prompts)
            {
                string label = BindingLabel(_inputActions.FindAction(prompt.ActionPath, throwIfNotFound: true));
                prompt.Label.text = label;
                if (prompt.RightMouseGlyph != null)
                {
                    prompt.RightMouseGlyph.enabled = label == "ПКМ";
                }
            }
        }

        private static string BindingLabel(InputAction action, string partName = null)
        {
            foreach (InputBinding binding in action.bindings)
            {
                if (binding.isComposite || binding.isPartOfComposite != (partName != null) ||
                    (partName != null && binding.name != partName) ||
                    !Desktop.Matches(binding) || string.IsNullOrEmpty(binding.effectivePath))
                {
                    continue;
                }

                // The shared Cancel usage includes Escape on the desktop keyboard.
                if (binding.effectivePath == "*/{Cancel}")
                {
#if UNITY_WEBGL && !UNITY_EDITOR
                    // The browser can consume Escape when it releases pointer lock.
                    continue;
#else
                    return "Esc";
#endif
                }

                string display = binding.ToDisplayString(out string device, out string control);
                return (device, control) switch
                {
                    ("Mouse", "leftButton") => "ЛКМ",
                    ("Mouse", "rightButton") => "ПКМ",
                    ("Mouse", "middleButton") => "СКМ",
                    ("Mouse" or "Pointer", "delta") => "Мышь",
                    ("Keyboard", "space") => "Пробел",
                    ("Keyboard", "leftShift") => "Shift",
                    ("Keyboard", "rightShift") => "Правый Shift",
                    ("Keyboard", "escape") => "Esc",
                    _ => display
                };
            }

            return Unbound;
        }
    }
}
