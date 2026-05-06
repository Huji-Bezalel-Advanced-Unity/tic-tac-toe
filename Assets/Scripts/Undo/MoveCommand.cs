using System;

namespace TicTacToe.Undo
{
    public class MoveCommand : ICommand
    {
        private readonly Cell _cell;
        private readonly String _playerMark;
        
        public MoveCommand(Cell cell, String playerMark)
        {
            _cell = cell;
            _playerMark = playerMark;
        }
        
        public void Execute()
        {
            _cell.SetMark(_playerMark);
            GameEvents.MoveMade?.Invoke();
        }

        public void Undo()
        {
            _cell.Clear();
            GameEvents.ChangePlayerRequested(_playerMark);
            GameEvents.UndoMade?.Invoke();
        }
    }
}