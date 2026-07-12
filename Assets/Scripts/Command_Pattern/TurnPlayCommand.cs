namespace TicTacToe.Command_Pattern
{
    public class TurnPlayCommand : ICommand
    {
        private Board _board;
        private Cell _cell;

        public TurnPlayCommand(Board board,  Cell cell)
        {
            _board = board;
            _cell = cell;
        }
        
        public void Execute()
        {
            _board.PlayMove(_cell);
        }

        public void Undo()
        {
            _cell.Clear();
            _board.SwitchPlayer();
        }
    }
}