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
            _newGameButton.onClick.AddListener(OnNewGameButton);
            _root.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.ShowResults += OnResultReady;
            GameEvents.GameRestored += Hide;
        }

        private void OnDisable()
        {
            GameEvents.ShowResults -= OnResultReady;
            GameEvents.GameRestored -= Hide;
        }

        private void OnResultReady(string message)
        {
            _resultText.text = message;
            _root.SetActive(true);
        }

        private void Hide()
        {
            _root.SetActive(false);
        }
        
        private void OnNewGameButton()
        {
            Hide();
            GameEvents.NewGame?.Invoke();
        }
    }
}
