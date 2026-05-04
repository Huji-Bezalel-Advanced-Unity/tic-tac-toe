using System;
using TicTacToe;
using UnityEngine;

public class UndoRedoVisibility : MonoBehaviour
{
    [SerializeField] private GameObject redoButton;
    [SerializeField] private GameObject undoButton;
    
    void Awake()
    {
        redoButton.SetActive(false);
        undoButton.SetActive(false);
    }

    private void OnEnable()
    {
        GameEvents.CellChanged += SetVisibility;
    }

    private void OnDisable()
    {
        GameEvents.CellChanged -= SetVisibility;
    }

    private void SetVisibility()
    {
        undoButton.SetActive(!TurnsDoUndoManager.Instance.IsUndoEmpty());
        redoButton.SetActive(!TurnsDoUndoManager.Instance.IsReDoEmpty());
    }
}
