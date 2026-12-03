using UnityEngine;

namespace Project
{
    [CreateAssetMenu(menuName = "Project/Card Definition")]
    public sealed class CardDefinition : ScriptableObject
    {
        [SerializeField] private CardAbility _ability;
        [SerializeField] private string _displayName;
        [SerializeField] private string _symbol;

        public CardAbility Ability => _ability;
        public string DisplayName => _displayName;
        public string Symbol => _symbol;
    }
}
