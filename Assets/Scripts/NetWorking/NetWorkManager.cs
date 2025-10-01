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
    
    private int[] processedMove = {255, 255};
    private string lastMessage = "";
    private Host host = null;
    private Client client = null;
    [SerializeField] private string ServerIP = "127.0.0.1";
    [SerializeField] private int ServerPort = 11000;
    public bool IsHost = false;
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
        if (Encoding.ASCII.GetByteCount(message) == 2)
            message += " ";
        
        Debug.Log(message);
        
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
    
    public void SendMove(ChessGameManager.Move move)
    {
        if (!IsHost)
        {
            client.SendMove(move);
        }
        else
        {
            host.SendMove(move);
        }
    }

    public void ReceiveData()
    {
        if (!IsStarted)
            return;
        
        byte[] data = new byte[1024];
        int size = 0;
        
        if (!IsHost)
        {
            size = client.ReceiveFromServer(data);
        }
        else
        {
            size = host.ReceiveFromClient(data);
        }

        if (size == 0)
            return;

        if (size == 2)
        {
            int[] moveArray = Array.ConvertAll(data, b => (int)b);
            ProcessMoveData(moveArray);
            return;
        }
        
        string message = Encoding.ASCII.GetString(data, 0, size);
        ProcessMessageData(message);
    }

    private void ProcessMoveData(int[] buffer)
    {
        processedMove[0] = buffer[0];
        processedMove[1] = buffer[1];
    }

    private void ProcessMessageData(string message)
    {
        Debug.Log(message);
        lastMessage = message;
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

    public int[] GetLastProcessedMove()
    {
        int[] newMove = {processedMove[0], processedMove[1]};
        processedMove[0] = 255;
        processedMove[1] = 255;
        return newMove;
    }

    public string GetLastMessage()
    {
        string message = lastMessage;
        lastMessage = "";
        return message;
    }
}
