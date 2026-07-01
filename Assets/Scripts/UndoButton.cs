using UnityEngine;
using UnityEngine.UI;

namespace TicTacToe
{
    public class UndoButton : MonoBehaviour
    {
        [SerializeField] private Button _button;

        private void Awake()
        {
            _button.onClick.AddListener(OnClicked);
        }

        private void OnClicked()
        {
            GameEvents.UndoRequested?.Invoke();
        }
    }
}
