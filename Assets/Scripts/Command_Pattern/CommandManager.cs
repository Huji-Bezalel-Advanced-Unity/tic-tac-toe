using System;
using System.Collections.Generic;
using UnityEngine;

namespace TicTacToe.Command_Pattern
{
    public class CommandManager : MonoBehaviour
    {
        private static CommandManager _insance;
        private static Stack<ICommand> _commandStack;

        private void OnEnable()
        {
            GameEvents.GameStart += ResetHistory;
        }

        private void OnDisable()
        {
            GameEvents.GameStart -= ResetHistory;
        }

        public static CommandManager Instance
        {
            get
            {
                if (_insance) return _insance;
                var obj = new GameObject("CommandManager");
                _insance = obj.AddComponent<CommandManager>();
                _commandStack = new Stack<ICommand>();

                return _insance;
            }
        }

        public void ExecuteCommand(ICommand command)
        {
            if (command == null) return;
            _commandStack.Push(command);
            command.Execute();
        }

        public void UndoCommand()
        {
            if (_commandStack.Count > 0)
                _commandStack.Pop().Undo();
        }

        private void ResetHistory()
        {
            _commandStack.Clear();
        }
    }
}