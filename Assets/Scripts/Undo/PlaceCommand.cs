using System;

namespace TicTacToe.Undo
{
    public class PlaceCommand : ICommand
    {
        private Cell _cell;
        private String _playerMark;
        
        public PlaceCommand(Cell cell, String playerMark)
        {
            _cell = cell;
            _playerMark = playerMark;
        }
        
        public void Execute()
        {
            _cell.SetMark(_playerMark);
        }

        public void Undo()
        {
            _cell.Clear();
            GameEvents.ChangePlayerRequested(_playerMark);
        }
    }
}