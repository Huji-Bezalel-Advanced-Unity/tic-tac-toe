using System;
using UnityEngine;

namespace TicTacToe
{
    public static class GameEvents
    {
        public static Action<Cell> CellClicked;
        public static Action MoveMade;
        public static Action InvalidMove;
        public static Action<string> GameWon;
        public static Action GameDrawn;
        public static Action<int, int> ScoreChanged;
        public static Action<string> ShowResults;
        public static Action NewGame;
        public static Action GameRestored;
        public static Action<string> WinUndone;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            CellClicked = null;
            MoveMade = null;
            InvalidMove = null;
            GameWon = null;
            GameDrawn = null;
            ScoreChanged = null;
            ShowResults = null;
            NewGame = null;
            GameRestored = null;
            WinUndone = null;
        }
    }
}
