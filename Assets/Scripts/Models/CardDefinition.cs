using UnityEngine;

namespace Project
{
    [CreateAssetMenu(menuName = "Project/Card Definition")]
    public sealed class CardDefinition : ScriptableObject
    {
        [SerializeField] private CardAbility _ability;
        [SerializeField] private string _displayName;
        [SerializeField] private string _symbol;
        [SerializeField] private Sprite _icon;
        [SerializeField] private Color _accent = Color.white;

        public CardAbility Ability => _ability;
        public string DisplayName => _displayName;
        public string Symbol => _symbol;
        public Sprite Icon => _icon;
        public Color Accent => _accent;
    }
}
