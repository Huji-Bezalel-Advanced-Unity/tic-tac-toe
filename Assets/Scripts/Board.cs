using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace TicTacToe
{
    public class Board : MonoBehaviour
    {
        [SerializeField] private Cell[] cells;
        [SerializeField] private GameObject confirmCellClickButton;

        private string _currentPlayer = "X";
        private bool _isGameOver;
        private bool _turnConfirmed = true;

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
            confirmCellClickButton.SetActive(false);
        }

        private void OnDisable()
        {
            GameEvents.CellClicked -= OnCellClicked;
        }
        

        private void OnCellClicked(Cell cell)
        {
            if (!cell.IsEmpty() || !_turnConfirmed)
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }
            
            var turn = new Turn(this, cell,  _currentPlayer);
            TurnsDoUndoManager.Instance.ExecuteTurn(turn);
            confirmCellClickButton.SetActive(true);
            _turnConfirmed = false;
        }
        

        public void CellClickApproved()
        {
            confirmCellClickButton.SetActive(false);
            _turnConfirmed = true;

            if (_isGameOver)
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }
            
            GameEvents.MoveMade?.Invoke();

            string winner = CheckWinner();
            if (winner != "")
            {
                _isGameOver = true;
                GameEvents.GameWon?.Invoke(winner);
                ResetBoard();
                return;
            }

            if (IsBoardFull())
            {
                _isGameOver = true;
                GameEvents.GameDrawn?.Invoke();
                ResetBoard();
                return;
            }
        }

        private void ResetBoard()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].Clear();
            }
            _currentPlayer = "X";
            _isGameOver = false;
            _turnConfirmed = true;
            GameEvents.BoardHasReset?.Invoke();
        }

        private string CheckWinner()
        {
            for (int i = 0; i < WinningLines.Length; i++)
            {
                int[] line = WinningLines[i];
                string a = cells[line[0]].Mark;
                string b = cells[line[1]].Mark;
                string c = cells[line[2]].Mark;

                if (a != "" && a == b && b == c)
                {
                    return a;
                }
            }
            return "";
        }

        private bool IsBoardFull()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i].IsEmpty())
                {
                    return false;
                }
            }
            return true;
        }

        public void SetPlayer(string player)
        {
            _currentPlayer = _currentPlayer == "X" ? "O" : "X";
        }

        public void SetTurnConfirmation(bool confirmed)
        {
            _turnConfirmed = confirmed;
            confirmCellClickButton.SetActive(!confirmed);
        }
    }
}
