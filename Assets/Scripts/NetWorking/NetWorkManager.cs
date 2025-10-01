using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;
using UnityEngine;

public class NetWorkManager : MonoBehaviour
{
    // TODO : Send ping pong data at connextion to test
    static NetWorkManager instance = null;
    public static NetWorkManager Instance 
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType<NetWorkManager>();
            return instance;
        }
    }
    
    private Host host = null;
    private Client client = null;
    [SerializeField] private string ServerIP = "127.0.0.1";
    [SerializeField] private int ServerPort = 11000;
    [SerializeField] private bool IsHost = false;
    [SerializeField] private bool IsStarted = false;
    void Start()
    {
        
    }

    public void StartNetworking(bool isHosting, int port, string serverIPAddress)
    {
        IsStarted = true;
        
        IsHost = isHosting;
        ServerPort = port;
        ServerIP = serverIPAddress;
        
        if (IsHost)
        {
            host = new Host(ServerPort);
        }
        else
        {
            client = new Client();
            client.ConnectToServer(ServerIP, ServerPort);
        }
        
    }

    void Update()
    {
        if (!IsStarted)
            return;
        
        if (!IsHost && !client.IsConnected())
        {
            client.ConnectToServer(ServerIP, ServerPort);
        }
        
        if (IsHost && !host.IsConnected())
        {
            host.Update();
        }
    }

    public void SendTestMessage(string message)
    {
        byte[] msg = Encoding.ASCII.GetBytes(message);

        if (!IsHost)
        {
            client.SendToServer(msg);
        }
        else
        {
            host.SendToClient(msg);
        }
    }
    
    public void ReceiveTestMessage()
    {
        if (!IsStarted)
            return;
        
        byte[] msg = new byte[1024];
        int size = 0;
        
        if (!IsHost)
        {
            size = client.ReceiveFromServer(msg);
        }
        else
        {
            size = host.ReceiveFromClient(msg);
        }

        if (size != 0)
        {
            string message = Encoding.ASCII.GetString(msg, 0, size);
            Debug.Log(message);
        }
    }
}
