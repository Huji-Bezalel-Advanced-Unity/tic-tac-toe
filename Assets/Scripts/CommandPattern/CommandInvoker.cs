using System.Collections.Generic;

namespace CommandPattern
{
    public class CommandInvoker
    {
        private Stack<ICommand> _commandHistory = new Stack<ICommand>();

        public void Run(ICommand command)
        {
            command.Execute();
            _commandHistory.Push(command);
        }
        
        public void UndoLast()
        {
            if (_commandHistory.Count > 0)
            {
                _commandHistory.Pop().Undo();
            }
        }
        
        public void ClearHistory()
        {
            _commandHistory.Clear();
        }
    }
}