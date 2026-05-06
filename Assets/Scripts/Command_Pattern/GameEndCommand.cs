namespace TicTacToe.Command_Pattern
{
    public class GameEndCommand : ICommand
    {
        private GameManager _manager;
        private ResultPopup _resultPopup;
        private string _winner;

        public GameEndCommand(GameManager manager, ResultPopup resultPopup, string winner)
        {
            _manager = manager;
            _resultPopup = resultPopup;
            _winner = winner;
        }
        
        public void Execute()
        {
            _manager.UpdateScore(_winner, 1);
            _resultPopup.Display(true);
        }

        public void Undo()
        {
            if (_winner != "")
                _manager.UpdateScore(_winner, -1);
            _resultPopup.Display(false);
            CommandManager.Instance.UndoCommand(); // after the game ends we want to undo the last move too
        }
    }
}