using System;
using Global;
using UnityEngine;
using UnityEngine.UI;

public class UIBackButton : UIPanel
{
    [SerializeField] Button backButton;

    public void Start()
    {
        State = UIState.BackButton;
        UIManager.Instance.DisablePanel(State);
    }

    public override void Enable()
    {
        backButton.gameObject.SetActive(true);
    }
    public override void Disable()
    {
        backButton.gameObject.SetActive(false);
    }

    public void OnBackButtonClicked()
    {
        UIManager.Instance.DisablePanel(State);
        
        UIManager.Instance.DisablePanel(UIState.LocalButton);
        UIManager.Instance.DisablePanel(UIState.JoinButton);
        UIManager.Instance.DisablePanel(UIState.HostButton);
        
        UIManager.Instance.EnablePanel(UIState.LocalButton);
        UIManager.Instance.EnablePanel(UIState.JoinButton);
        UIManager.Instance.EnablePanel(UIState.HostButton);
    }
}
