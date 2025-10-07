using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using Global;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIJoinButton : UIPanel
{
    [SerializeField] Button joinButton;
    
    
    [SerializeField] Button connectButton;
    [SerializeField] private TMP_InputField ipInputField;
    [SerializeField] private TMP_InputField portInputField;
    //[SerializeField] GameObject joinPanel;
    private void Start()
    {
        State = UIState.JoinButton;
        UIManager.Instance.EnablePanel(State);
        
    }
    
    public override void Enable()
    {
        joinButton.gameObject.SetActive(true);
    }

    public override void Disable()
    {
        joinButton.gameObject.SetActive(false);
        connectButton.gameObject.SetActive(false);
        ipInputField.gameObject.SetActive(false);
        portInputField.gameObject.SetActive(false);
        
    }

    public void OnJoinButtonClicked()
    {
        joinButton.gameObject.SetActive(false);
        UIManager.Instance.DisablePanel(UIState.LocalButton);
        UIManager.Instance.DisablePanel(UIState.HostButton);
        UIManager.Instance.EnablePanel(UIState.BackButton);
        
        connectButton.gameObject.SetActive(true);
        ipInputField.gameObject.SetActive(true);
        portInputField.gameObject.SetActive(true);
    }
    
    public void OnConnectButtonClicked()
    {
        if (!IPAddress.TryParse(ipInputField.text, out IPAddress ipAddress))
        {
            Debug.Log("IP is invalid");
            return;
        }
        
        if (!int.TryParse(portInputField.text, out int port))
        {
            Debug.Log("Port is invalid");
            return;
        }
        UIManager.Instance.DisablePanel(State);
        UIManager.Instance.DisablePanel(UIState.BackButton);
        UIManager.Instance.EnablePanel(UIState.ChatButton);
        UIManager.Instance.EnablePanel(UIState.DisconnectButton);
        
        Debug.Log(ipAddress);
        Debug.Log(port);
        
        // Send data to network
        NetWorkManager.Instance.StartNetworking(false, port, ipAddress.ToString());
        ChessGameManager.Instance.LaunchGame(false);
    }
}
