using System.Collections;
using System.Collections.Generic;
using Global;
using UnityEngine;
using UnityEngine.UI;

public class UILocalButton : UIPanel
{
    [SerializeField] Button localbutton;
    
    //[SerializeField] GameObject joinPanel;
    private void Start()
    {
        State = UIState.LocalButton;
        UIManager.Instance.EnablePanel(State);
        
    }
    
    public override void Enable()
    {
        localbutton.gameObject.SetActive(true);
    }

    public override void Disable()
    {
        localbutton.gameObject.SetActive(false);
    }

    public void OnLocalButtonClicked()
    {
        UIManager.Instance.DisablePanel(State);
        UIManager.Instance.DisablePanel(UIState.JoinButton);
        UIManager.Instance.DisablePanel(UIState.HostButton);

        ChessGameManager.Instance.LaunchGame(true);
    }
}
