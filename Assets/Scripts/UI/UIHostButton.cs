using System.Collections;
using System.Collections.Generic;
using System.Collections;
using System.Collections.Generic;
using Global;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHostButton : UIPanel
{
    [SerializeField] private Button hostButton;
    
    [SerializeField] private TMP_InputField portInputField;
    [SerializeField] private Button startServerButton;
    private void Start()
    {
        State = UIState.HostButton;
        UIManager.Instance.EnablePanel(State);
        
    }
    
    public override void Enable()
    {
        hostButton.gameObject.SetActive(true);
    }

    public override void Disable()
    {
        hostButton.gameObject.SetActive(false);
        portInputField.gameObject.SetActive(false);
        startServerButton.gameObject.SetActive(false);
    }

    public void OnHostButtonClicked()
    {
        hostButton.gameObject.SetActive(false);
        UIManager.Instance.DisablePanel(UIState.LocalButton);
        UIManager.Instance.DisablePanel(UIState.JoinButton);
        UIManager.Instance.EnablePanel(UIState.BackButton);
        
        startServerButton.gameObject.SetActive(true);
        portInputField.gameObject.SetActive(true);
    }

    public void OnStartServerButtonClicked()
    {
        if (!int.TryParse(portInputField.text, out int port))
        {
            Debug.Log("Port is invalid");
            return;
        }
        Debug.Log(port);
        
        NetWorkManager.Instance.StartNetworking(true, port, "");
        ChessGameManager.Instance.LaunchGame(false);
        
        UIManager.Instance.DisablePanel(State);
        UIManager.Instance.DisablePanel(UIState.BackButton);
        UIManager.Instance.EnablePanel(UIState.ChatButton);
        UIManager.Instance.EnablePanel(UIState.DisconnectButton);
        // Send data to network
    }
}
