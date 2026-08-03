using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace TicTacToe
{
    public class Board : MonoBehaviour
    {
        [SerializeField] private Cell[] _cells;
        [FormerlySerializedAs("gameManager")]
        [SerializeField] private GameManager Manager;

        public string CurrentPlayer { get; set; } = "X";
        public bool IsGameOver { get; set; }

        private Stack<ICommand> History = new();
        public int CellCount => _cells.Length;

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
            GameEvents.UndoRequested += OnUndoRequested;
            GameEvents.NewGameStarted += OnNewGameStarted;
        }

        private void OnDisable()
        {
            GameEvents.CellClicked -= OnCellClicked;
            GameEvents.UndoRequested -= OnUndoRequested;
            GameEvents.NewGameStarted -= OnNewGameStarted;
        }

        private void OnCellClicked(Cell cell)
        {
            if (IsGameOver)
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }

            if (!cell.IsEmpty())
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }

            ICommand command = new PlaceMarkCommand(this, Manager, cell, CurrentPlayer);
            command.Execute();
            History.Push(command);
        }

        public void ResetBoard()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                _cells[i].Clear();
            }
            CurrentPlayer = "X";
            IsGameOver = false;
        }

        public string CheckWinner()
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

        public bool IsBoardFull()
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

        public Cell GetCell(int index)
        {
            return _cells[index];
        }

        private void OnUndoRequested()
        {
            if (History.Count == 0)
            {
                return;
            }

            History.Pop().Undo();
        }

        private void OnNewGameStarted()
        {
            History.Clear();
        }
    }
}