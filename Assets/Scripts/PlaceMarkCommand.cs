namespace TicTacToe
{
    public class PlaceMarkCommand : ICommand
    {
        private readonly Cell _cell;
        private readonly string _mark;

        public PlaceMarkCommand(Cell cell, string mark)
        {
            _cell = cell;
            _mark = mark;
        }

        public void Execute()
        {
            _cell.SetMark(_mark);
        }

        public void Undo()
        {
            _cell.Clear();
        }
    }
}
