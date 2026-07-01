using UnityEngine;
using UnityEngine.InputSystem;

namespace TicTacToe
{
    public class UndoInput : MonoBehaviour
    {
        private InputSystem_Actions _actions;

        private void Awake()
        {
            _actions = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            _actions.Game.Enable();
            _actions.Game.Undo.performed += OnUndoPerformed;
        }

        private void OnDisable()
        {
            _actions.Game.Undo.performed -= OnUndoPerformed;
            _actions.Game.Disable();
        }

        private void OnDestroy()
        {
            _actions.Dispose();
        }

        private void OnUndoPerformed(InputAction.CallbackContext context)
        {
            GameEvents.UndoRequested?.Invoke();
        }
    }
}
