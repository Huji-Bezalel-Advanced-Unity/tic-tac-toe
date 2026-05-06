using TicTacToe.Command_Pattern;
using UnityEngine;

namespace TicTacToe
{
    public class Board : MonoBehaviour
    {
        [SerializeField] private Cell[] _cells;

        private string _currentPlayer = "X";

        private static readonly int[][] WinningLines = new int[][]
        {
            new[] { 0, 1, 2 },
            new[] { 3, 4, 5 },
            new[] { 6, 7, 8 },
            new[] { 0, 3, 6 },
            new[] { 1, 4, 7 },
            new[] { 2, 5, 8 },
            new[] { 0, 4, 8 },
            new[] { 2, 4, 6 },
        };

        private void OnEnable()
        {
            GameEvents.CellClicked += OnCellClicked;
            GameEvents.GameStart += ResetBoard;
        }

        private void OnDisable()
        {
            GameEvents.CellClicked -= OnCellClicked;
            GameEvents.GameStart -= ResetBoard;
        }

        private void OnCellClicked(Cell cell)
        {

            if (!cell.IsEmpty())
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }

            CommandManager.Instance.ExecuteCommand(new TurnPlayCommand(this, cell));
        }

        public void PlayMove(Cell cell)
        {
            cell.SetMark(_currentPlayer);
            GameEvents.MoveMade?.Invoke();
            SwitchPlayer();

            string winner = CheckWinner();
            if (winner != "")
            {
                GameEvents.GameWon?.Invoke(winner);
                return;
            }

            if (IsBoardFull())
            {
                GameEvents.GameDrawn?.Invoke();
            }

        }

        public void SwitchPlayer()
        {
            _currentPlayer = _currentPlayer == "X" ? "O" : "X";
        }

        private void ResetBoard()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i].Clear();
            }
            _currentPlayer = "X";
        }

        private string CheckWinner()
        {
            for (int i = 0; i < WinningLines.Length; i++)
            {
                int[] line = WinningLines[i];
                string a = _cells[line[0]].Mark;
                string b = _cells[line[1]].Mark;
                string c = _cells[line[2]].Mark;

                if (a != "" && a == b && b == c)
                {
                    return a;
                }
            }
            return "";
        }

        private bool IsBoardFull()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                if (_cells[i].IsEmpty())
                {
                    return false;
                }
            }
            return true;
        }
    }
}
