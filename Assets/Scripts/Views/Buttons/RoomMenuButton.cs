using UnityEngine;

namespace Project
{
    internal enum RoomMenuAction
    {
        OpenPause,
        Continue,
        Restart,
        Exit,
        MainMenu
    }

    public sealed class RoomMenuButton : GameButton<RoomMenuCommand>
    {
        [SerializeField] private RoomMenuAction _action;

        internal RoomMenuAction Action => _action;
    }
}
