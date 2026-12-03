using System;

namespace Project
{
    public sealed class RoomMenuCommand : IButtonCommand
    {
        private readonly Action _execute;

        public RoomMenuCommand(Action execute)
        {
            _execute = execute;
        }

        public void Execute()
        {
            _execute();
        }
    }
}
