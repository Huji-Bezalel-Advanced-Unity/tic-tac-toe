using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace TicTacToe
{
    public class TurnsDoUndoManager:MonoBehaviour
    {
        public static TurnsDoUndoManager Instance { get; private set; }
        
        private readonly Stack<ITurn> _undoTurnsStack = new Stack<ITurn>();
        private readonly Stack<ITurn> _redoTurnsStack =  new Stack<ITurn>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void ExecuteTurn(ITurn turn)
        {
            turn.Execute();
            _undoTurnsStack.Push(turn);
            _redoTurnsStack.Clear();
        }

        public void UndoTurn()
        {
            if (_undoTurnsStack.Count <= 0) return;
            var turn = _undoTurnsStack.Pop();
            turn.Undo();
            _redoTurnsStack.Push(turn);

        }

        public void ReDoTurn()
        {
            if (_redoTurnsStack.Count <= 0) return;
            var turn = _redoTurnsStack.Pop();
            turn.Execute();
            _undoTurnsStack.Push(turn);
        }
        
        public bool IsUndoEmpty() =>  _undoTurnsStack.Count == 0;
        public bool IsReDoEmpty() =>  _redoTurnsStack.Count == 0;
    }
}