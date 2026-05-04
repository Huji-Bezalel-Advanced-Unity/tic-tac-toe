using UnityEngine;

namespace TicTacToe
{
    public class Turn : ITurn
    {
        private readonly Board _board;
        private readonly Cell _cell;
        private readonly string _player;

        public Turn(Board board, Cell cell, string player)
        {
            _board = board;
            _cell = cell;
            _player = player;
        }

        public void Execute()
        {
            _cell.SetMark(_player);
            _board.SetPlayer(_player);
            _board.SetTurnConfirmation(false);
        }

        public void Undo()
        {
            _cell.Clear();
            _board.SetPlayer(_player);
            _board.SetTurnConfirmation(true);
        }
    }
}