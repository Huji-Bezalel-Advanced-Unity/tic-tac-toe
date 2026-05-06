using TicTacToe.Command_Pattern;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private ResultPopup resultPopup;
        
        private int _scoreX;
        private int _scoreO;

        private void OnEnable()
        {
            GameEvents.GameWon += OnGameWon;
            GameEvents.GameDrawn += OnGameDrawn;
        }

        private void OnDisable()
        {
            GameEvents.GameWon -= OnGameWon;
            GameEvents.GameDrawn -= OnGameDrawn;
        }

        private void Start()
        {
            GameEvents.ScoreChanged?.Invoke(_scoreX, _scoreO);
        }

        private void Update()
        {
            if (Keyboard.current !=  null)
                if (Keyboard.current.zKey.wasPressedThisFrame)
                    CommandManager.Instance.UndoCommand();
        }

        private void OnGameWon(string winner)
        {
            CommandManager.Instance.ExecuteCommand(new GameEndCommand(this, resultPopup, winner));
        }

        public void UpdateScore(string winner, int value)
        {
            if (winner == "X")
            {
                _scoreX += value;
                GameEvents.ScoreChanged?.Invoke(_scoreX, _scoreO);
            }
            else if (winner == "O")
            {
                _scoreO += value;
                GameEvents.ScoreChanged?.Invoke(_scoreX, _scoreO);
            }

            GameEvents.ResultReady?.Invoke($"{winner} wins!");
        }

        private void OnGameDrawn()
        {
            CommandManager.Instance.ExecuteCommand(new GameEndCommand(this, resultPopup, ""));
            GameEvents.ResultReady?.Invoke($"Draw!");
        }
    }
}
