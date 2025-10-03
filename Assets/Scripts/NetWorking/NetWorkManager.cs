using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;
using UnityEngine;

public class NetWorkManager : MonoBehaviour
{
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

    [SerializeField] private const byte MOVEID = 128;
    [SerializeField] private const byte MESSAGEID = 129;
    [SerializeField] private const byte CONNECTIONID = 130;
    [SerializeField] private const byte DISCONNECTIONID = 255;

    public byte GetMoveID => MOVEID;
    public byte GetMessageID => MESSAGEID;
    public byte GetConnectionID => CONNECTIONID;
    public byte GetDisconnectionID => DISCONNECTIONID;
    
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

    public void SendChatMessage(string message)
    {
        Debug.Log(message);
        
        byte[] msg = Encoding.ASCII.GetBytes(message);
        
        byte[] buffer = new byte[msg.Length + 1];
        buffer[0] = MESSAGEID;
        Array.Copy(msg, 0, buffer, 1, msg.Length);

        if (!IsHost)
        {
            client.SendToServer(buffer);
        }
        else
        {
            host.SendToClient(buffer);
        }
    }
    
    public void SendConnectionMessage()
    {
        byte[] buffer = new byte[1];
        buffer[0] = CONNECTIONID;
        
        if (!IsHost)
        {
            client.SendToServer(buffer);
        }
        else
        {
            host.SendToClient(buffer);
        }
        
        Debug.Log("Sent connection message");
    }
    
    public void SendMove(ChessGameManager.Move move)
    {
        byte[] buffer = new byte[3];
        buffer[0] = MOVEID;
        buffer[1] = (byte)move.from;
        buffer[2] = (byte)move.to;
        if (!IsHost)
        {
            client.SendToServer(buffer);
        }
        else
        {
            host.SendToClient(buffer);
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

        switch (data[0])
        {
            case MOVEID:
                if (size != 3)
                    return;

                int[] moveArray = new int[2];
                moveArray[0] = data[1];
                moveArray[1] = data[2];
                
                ProcessMoveData(moveArray);
                break;
            case MESSAGEID:
                string message = Encoding.ASCII.GetString(data, 1, size - 1);
                ProcessMessageData(message);
                break;
            case CONNECTIONID:
                if (IsHost)
                    break;
                Debug.Log("Received connection message");
                SendConnectionMessage();
                break;
            case DISCONNECTIONID:
                break;
            default:
                break;
        }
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
