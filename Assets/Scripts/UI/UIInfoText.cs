using System;
using Global;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIInfoText : UIPanel
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Button button;
    
    private bool IsButtonEnabled = true;
    void Start()
    {
        State = UIState.InfoText;
        UIManager.Instance.DisablePanel(State);
    }


    public override void Enable()
    {
        text.gameObject.SetActive(true);
        if (NetWorkManager.Instance.GetIsHost && IsButtonEnabled)
            button.gameObject.SetActive(true);
    }

    public override void Disable()
    {
        text.gameObject.SetActive(false);
        button.gameObject.SetActive(false);
    }
    public void SetText(string inputText)
    {
        text.text = inputText;
    }

    public void EnableButton(bool enable)
    {
        IsButtonEnabled = enable;
    }

    public void OnRestartButtonClick()
    {
        UIManager.Instance.DisablePanel(State);
        ChessGameManager.Instance.Restart();
    }
}
