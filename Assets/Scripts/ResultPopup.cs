using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TicTacToe
{
    public class ResultPopup : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _resultText;
        [SerializeField] private Button _newGameButton;

        private void Awake()
        {
            _newGameButton.onClick.AddListener(Hide);
            _newGameButton.onClick.AddListener(HandleNewGameClick);
            _root.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.ResultReady += OnResultReady;
            GameEvents.MoveUndoConfirmed += HandleUndoConfirmed;
        }

        private void OnDisable()
        {
            GameEvents.ResultReady -= OnResultReady;
            GameEvents.MoveUndoConfirmed -= HandleUndoConfirmed;
        }

        private void OnResultReady(string message)
        {
            _resultText.text = message;
            _root.SetActive(true);
        }
        // i decided to create my own handler for game events
        private void HandleNewGameClick()
        {
            GameEvents.NewGameStarted?.Invoke();
        }

        private void HandleUndoConfirmed()
        {
            Hide();
        }

        private void Hide()
        {
            _root.SetActive(false);
        }
    }
}