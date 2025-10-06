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
    private bool IsHost = false;
    private bool IsSpectator = false;
    [SerializeField] private bool IsStarted = false;

    [SerializeField] private const byte MOVEID = 128;
    [SerializeField] private const byte MESSAGEID = 129;
    [SerializeField] private const byte CONNECTIONID = 130;
    [SerializeField] private const byte GAMESTATEID = 131;
    [SerializeField] private const byte DISCONNECTIONID = 255;

    public bool GetIsHost => IsHost;
    public bool GetIsSpectator => IsSpectator;
    public byte GetMoveID => MOVEID;
    public byte GetMessageID => MESSAGEID;
    public byte GetConnectionID => CONNECTIONID;
    public byte GetGameStateID => GAMESTATEID;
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
            Debug.Log("Host created");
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
    public void SendDisconnectionMessage()
    {
        byte[] buffer = new byte[1];
        buffer[0] = DISCONNECTIONID;
        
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
                HandleDisconnection();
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

    private void HandleDisconnection()
    {
        if (IsHost)
        {
            client.DisconnectFromServer();
            host.DisconnectFromClient();
            return;
        }
        // Seem useless but no because we will have multiple client later
        client.DisconnectFromServer();
        host.DisconnectFromClient();
        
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
