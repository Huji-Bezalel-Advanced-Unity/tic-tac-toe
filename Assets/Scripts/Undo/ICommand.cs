namespace TicTacToe.Undo
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}