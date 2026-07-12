using UnityEngine;

namespace TicTacToe
{
    public interface ITurn
    {
        void Execute();
        void Undo();
    }
}