using System.Collections.Generic;
using TicTacToe.Undo;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.UIElements;

namespace TicTacToe
{
    public class Board : MonoBehaviour
    {
        [SerializeField] private Cell[] _cells;

        private string _currentPlayer = "X";
        private bool _isGameOver;
        private Stack<ICommand> _moves = new();
        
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
            GameEvents.UndoRequested += OnUndo;
            GameEvents.NewGame += ResetBoard;
            GameEvents.ChangePlayerRequested += ChangePlayer;
        }

        private void OnDisable()
        {
            GameEvents.CellClicked -= OnCellClicked;
            GameEvents.UndoRequested -= OnUndo;
            GameEvents.NewGame -= ResetBoard;
            GameEvents.ChangePlayerRequested -= ChangePlayer;
        }

        private void OnCellClicked(Cell cell)
        {
            if (_isGameOver)
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }

            if (!cell.IsEmpty())
            {
                GameEvents.InvalidMove?.Invoke();
                return;
            }

            // cell.SetMark(_currentPlayer);
            PlaceCommand placeCommand = new PlaceCommand(cell, _currentPlayer);
            placeCommand.Execute();
            _moves.Push(placeCommand);
            GameEvents.MoveMade?.Invoke();

            if(!CheckEndGame())
                _currentPlayer = _currentPlayer == "X" ? "O" : "X";
        }

        private bool CheckEndGame()
        {
            string winner = CheckWinner();
            if (winner != "")
            {
                _isGameOver = true;
                GameEvents.GameWon?.Invoke(winner);
                return true;
            }

            if (IsBoardFull())
            {
                _isGameOver = true;
                GameEvents.GameDrawn?.Invoke();
                return true;
            }

            return false;
        }

        private void OnUndo()
        {
            if (_moves.Count == 0)
            {
                GameEvents.UndoFailed?.Invoke();
            }
            else
            {
                if (_isGameOver)
                {
                    GameEvents.UndoWinning?.Invoke(CheckWinner());
                    _isGameOver = false;
                }
                _moves.Pop().Undo();
            }
        }

        private void ChangePlayer(string player)
        {
            if (player is "X" or "O")
            {
                _currentPlayer = player;
            }
        }
        
        private void ResetBoard()
        {
            foreach (ICommand command in _moves)
            {
                command.Undo();
            }
            _moves.Clear();
            _currentPlayer = "X";
            _isGameOver = false;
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
