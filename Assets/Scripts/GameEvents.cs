using System;
using UnityEngine;

namespace TicTacToe
{
    public static class GameEvents
    {
        public static Action<Cell> CellClicked;
        public static Action UndoRequested;
        public static Action MoveMade;
        public static Action InvalidMove;
        public static Action<string> GameWon;
        public static Action GameDrawn;
        public static Action<int, int> ScoreChanged;
        public static Action<string> ResultReady;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            CellClicked = null;
            UndoRequested = null;
            MoveMade = null;
            InvalidMove = null;
            GameWon = null;
            GameDrawn = null;
            ScoreChanged = null;
            ResultReady = null;
        }
    }
}
