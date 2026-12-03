using UnityEngine;

namespace Project
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RelayGoalView : MonoBehaviour
    {
        [SerializeField] private PlayerMovementView _player;
        [SerializeField] private RoomMenuView _menu;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == _player.gameObject)
            {
                _menu.ShowVictory();
            }
        }
    }
}
