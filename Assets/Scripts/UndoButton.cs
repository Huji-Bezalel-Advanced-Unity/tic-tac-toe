using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TicTacToe
{
    public class UndoButton : MonoBehaviour
    {
        [FormerlySerializedAs("_button")]
        [SerializeField] private Button Button;

        private void Awake()
        {
            Button.onClick.AddListener(HandleUndoClick);
        }

        private void HandleUndoClick()
        {
            GameEvents.UndoRequested?.Invoke();
        }
    }
}