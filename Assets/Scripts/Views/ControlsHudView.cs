using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project
{
    public sealed class ControlsHudView : MonoBehaviour
    {
        private const string Unbound = "—";
        private static readonly InputBinding Desktop = InputBinding.MaskByGroup("Keyboard&Mouse");

        [SerializeField] private InputActionAsset _inputActions;
        [SerializeField] private Text _movement;
        [SerializeField] private Text _jump;
        [SerializeField] private Text _sprint;
        [SerializeField] private Text _activateCard;
        [SerializeField] private Text _switchCard;
        [SerializeField] private Text _reset;
        [SerializeField] private Text _cursor;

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
            InputActionMap player = _inputActions.FindActionMap("Player", throwIfNotFound: true);
            InputAction move = player.FindAction("Move", throwIfNotFound: true);
            string movement = $"{BindingLabel(move, "up")} {BindingLabel(move, "left")} " +
                              $"{BindingLabel(move, "down")} {BindingLabel(move, "right")}";
            string previous = BindingLabel(player.FindAction("Previous", throwIfNotFound: true));
            string next = BindingLabel(player.FindAction("Next", throwIfNotFound: true));

            SetHint(_movement, movement, "Ходьба");
            SetHint(_jump, BindingLabel(player.FindAction("Jump", throwIfNotFound: true)), "Прыжок");
            SetHint(_sprint, BindingLabel(player.FindAction("Sprint", throwIfNotFound: true)), "Ускорение");
            SetHint(_activateCard, BindingLabel(player.FindAction("Attack", throwIfNotFound: true)), "Активировать карту");
            SetHint(_switchCard, $"{previous} / {next}", "Сменить карту");
            SetHint(_reset, BindingLabel(player.FindAction("ResetRoom", throwIfNotFound: true)), "Начать заново");
            SetHint(_cursor, BindingLabel(player.FindAction("ToggleCursor", throwIfNotFound: true)), "Курсор");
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

                string display = binding.ToDisplayString(out string device, out string control);
                return (device, control) switch
                {
                    ("Mouse", "leftButton") => "ЛКМ",
                    ("Mouse", "rightButton") => "ПКМ",
                    ("Mouse", "middleButton") => "СКМ",
                    ("Keyboard", "space") => "Пробел",
                    ("Keyboard", "leftShift") => "Shift",
                    ("Keyboard", "rightShift") => "Правый Shift",
                    _ => display
                };
            }

            return Unbound;
        }

        private static void SetHint(Text text, string keys, string action)
        {
            text.text = $"<size=22><b>{keys}</b></size>\n<color=#B9C9D6>{action}</color>";
        }
    }
}
