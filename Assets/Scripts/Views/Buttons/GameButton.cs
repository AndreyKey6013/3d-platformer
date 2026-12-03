using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Project
{
    public interface IButtonCommand
    {
        void Execute();
    }

    [RequireComponent(typeof(Button))]
    public abstract class GameButton<TButtonCommand> : MonoBehaviour where TButtonCommand : IButtonCommand
    {
        private Button _button;
        private TButtonCommand _command;
        private bool _enabled;

        [Inject]
        protected virtual void Construct(TButtonCommand command)
        {
            _button = GetComponent<Button>();
            _command = command;
            if (_enabled)
            {
                _button.onClick.AddListener(Execute);
            }
        }

        protected void OnEnable()
        {
            _enabled = true;
            _button?.onClick.AddListener(Execute);
        }

        protected void OnDisable()
        {
            _enabled = false;
            _button?.onClick.RemoveListener(Execute);
        }

        protected virtual void Execute()
        {
            _command.Execute();
        }
    }
}
