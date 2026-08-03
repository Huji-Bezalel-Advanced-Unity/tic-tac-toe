using UnityEngine;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        private int _scoreX;
        private int _scoreO;

        public int ScoreX
        {
            get => _scoreX;
            set => _scoreX = value;
        }

        public int ScoreO
        {
            get => _scoreO;
            set => _scoreO = value;
        }

        private void OnEnable()
        {
            GameEvents.GameWon += OnGameWon;
            GameEvents.GameDrawn += OnGameDrawn;
            GameEvents.MoveUndoConfirmed += HandleUndoConfirmed;
        }

        private void OnDisable()
        {
            GameEvents.GameWon -= OnGameWon;
            GameEvents.GameDrawn -= OnGameDrawn;
            GameEvents.MoveUndoConfirmed -= HandleUndoConfirmed;
        }

        private void Start()
        {
            GameEvents.ScoreChanged?.Invoke(_scoreX, _scoreO);
        }

        private void OnGameWon(string winner)
        {
            if (winner == "X")
            {
                _scoreX++;
            }
            else
            {
                _scoreO++;
            }

            GameEvents.ScoreChanged?.Invoke(_scoreX, _scoreO);
            GameEvents.ResultReady?.Invoke($"{winner} wins!");
        }

        private void OnGameDrawn()
        {
            GameEvents.ResultReady?.Invoke("Draw!");
        }

        private void HandleUndoConfirmed()
        {
            GameEvents.ScoreChanged?.Invoke(ScoreX, ScoreO);
        }
    }
}