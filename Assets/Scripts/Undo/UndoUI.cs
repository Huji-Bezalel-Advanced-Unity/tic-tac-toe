using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TicTacToe.Undo
{
    public class UndoUI : MonoBehaviour
    {
        [SerializeField] private Button undoButton;
        [SerializeField] private TextMeshProUGUI errorMsg;
        [SerializeField] private float errorTime;
        
        
        private Coroutine _errorCoroutine = null;
        
        private void Awake()
        {
            undoButton.onClick.AddListener(Undo);
        }

        private void OnEnable()
        {
            GameEvents.UndoFailed += OnUndoFailed;
        }

        private void OnDisable()
        {
            GameEvents.UndoFailed -= OnUndoFailed;
        }

        private void OnUndoFailed()
        {
            if(_errorCoroutine != null)
                StopCoroutine(_errorCoroutine);
            _errorCoroutine = StartCoroutine(ShowErrorMsg());
        }

        private IEnumerator ShowErrorMsg()
        {
            print("show error msg");
            errorMsg.enabled = true;
            yield return new WaitForSeconds(errorTime);
            errorMsg.enabled = false;
            _errorCoroutine = null;
        }

        private void Undo()
        {
            GameEvents.UndoRequested?.Invoke();
        }
    }
}