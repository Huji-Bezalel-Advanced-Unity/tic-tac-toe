namespace TicTacToe
{
    public class PlaceMarkCommand : ICommand
    {
        private Board GameBoard;
        private GameManager Manager;
        private Cell TargetCell;
        private string PlayerMark;

        private string[] AllSavedMarks;
        private string AllSavedPlayer;
        private bool AllSavedIsGameOver;
        private int AllSavedScoreX;
        private int AllSavedScoreO;

        public PlaceMarkCommand(Board board, GameManager gameManager, Cell cell, string mark)
        {
            GameBoard = board;
            Manager = gameManager;
            TargetCell = cell;
            PlayerMark = mark;
        }

        public void Execute()
        {
            AllSavedMarks = new string[GameBoard.CellCount];
            for (int i = 0; i < GameBoard.CellCount; i++)
            {
                AllSavedMarks[i] = GameBoard.GetCell(i).Mark;
            }
            AllSavedPlayer = GameBoard.CurrentPlayer;
            AllSavedIsGameOver = GameBoard.IsGameOver;
            AllSavedScoreX = Manager.ScoreX;
            AllSavedScoreO = Manager.ScoreO;

            TargetCell.SetMark(PlayerMark);
            GameEvents.MoveMade?.Invoke();

            string winner = GameBoard.CheckWinner();
            if (winner != "")
            {
                GameBoard.IsGameOver = true;
                GameEvents.GameWon?.Invoke(winner);
                GameBoard.ResetBoard();
                return;
            }

            if (GameBoard.IsBoardFull())
            {
                GameBoard.IsGameOver = true;
                GameEvents.GameDrawn?.Invoke();
                GameBoard.ResetBoard();
                return;
            }

            GameBoard.CurrentPlayer = GameBoard.CurrentPlayer == "X" ? "O" : "X";
        }

        public void Undo()
        {
            for (int i = 0; i < AllSavedMarks.Length; ++i)
            {
                GameBoard.GetCell(i).SetMark(AllSavedMarks[i]);
            }

            GameBoard.CurrentPlayer = AllSavedPlayer;
            GameBoard.IsGameOver = AllSavedIsGameOver;

            Manager.ScoreX = AllSavedScoreX;
            Manager.ScoreO = AllSavedScoreO;

            GameEvents.MoveUndoConfirmed?.Invoke();
        }
    }
}