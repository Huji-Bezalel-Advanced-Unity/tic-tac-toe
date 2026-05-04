using UnityEngine;
using UnityEngine.Serialization;

namespace TicTacToe
{
    public class Board : MonoBehaviour
    {
        [SerializeField] private Cell[] cells;
        [SerializeField] private GameObject confirmCellClick;

        private string _currentPlayer = "X";
        private bool _isGameOver;
        private Cell _cellClicked;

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
            confirmCellClick.SetActive(false);
        }

        private void OnDisable()
        {
            GameEvents.CellClicked -= OnCellClicked;
        }
        

        private void OnCellClicked(Cell cell)
        {
            confirmCellClick.SetActive(true);
            _cellClicked = cell;
        }

        public void CellClickedDisapproved()
        {
            confirmCellClick.SetActive(false);
        }

        public void CellClickApproved()
        {
            confirmCellClick.SetActive(false);
            if (_isGameOver)
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }

            if (!_cellClicked.IsEmpty())
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }

            var turn = new Turn(this, _cellClicked,  _currentPlayer);
            TurnsDoUndoManager.Instance.ExecuteTurn(turn);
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

            _cellClicked = null;
        }

        private void ResetBoard()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].Clear();
            }
            _currentPlayer = "X";
            _isGameOver = false;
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
    }
}
