using UnityEngine;

namespace Project
{
    public enum CardType
    {
        Dash,
        Lift
    }

    [CreateAssetMenu(menuName = "Project/Card Definition")]
    public sealed class CardDefinition : ScriptableObject
    {
        [SerializeField] private CardType _type;
        [SerializeField] private string _displayName;
        [SerializeField] private string _symbol;

        public CardType Type => _type;
        public string DisplayName => _displayName;
        public string Symbol => _symbol;
    }
}
