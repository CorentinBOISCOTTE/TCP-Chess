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
    private bool InvertSenderName = false;
    [SerializeField] private bool IsStarted = false;
    [SerializeField] private bool IsStop = false;

    [SerializeField] private const byte MOVEID = 128;
    [SerializeField] private const byte MESSAGEID = 129;
    [SerializeField] private const byte CONNECTIONID = 130;
    [SerializeField] private const byte GAMESTATEID = 131;
    [SerializeField] private const byte DISCONNECTIONID = 255;

    public bool GetIsHost => IsHost;
    public bool GetIsSpectator => IsSpectator;
    public bool GetInvertSenderName => InvertSenderName;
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
        IsStop = false;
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
        if (!IsStarted || IsStop)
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
        
        byte[] buffer = new byte[msg.Length + 2];
        buffer[0] = MESSAGEID;
        buffer[1] = (byte)(IsHost ? 1 : 0);
        Array.Copy(msg, 0, buffer, 2, msg.Length);

        if (IsHost)
        {
            host.SendToClients(buffer);
        }
        else if (!IsSpectator)
        {
            client.SendToServer(buffer);
        }
    }
    
    public byte[] GetConnectionMessage()
    {
        byte[] buffer = new byte[2];
        buffer[0] = CONNECTIONID;
        return buffer;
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
            host.SendToClients(buffer);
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
            host.SendToClients(buffer);
        }
    }

    public void ReceiveData()
    {
        if (!IsStarted || IsStop)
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
        
        Debug.Log(size + "; " + data[0]);

        switch (data[0])
        {
            case MOVEID:
                if (size < 3)
                    return;

                int[] moveArray = new int[2];
                moveArray[0] = data[1];
                moveArray[1] = data[2];
                
                ProcessMoveData(moveArray);
                
                if (IsHost)
                    host.SendToSpectators(data);
                break;
            case MESSAGEID:
                InvertSenderName = (data[1] == 1);
                if (IsHost)
                {
                    data[1] = 0;
                    host.SendToSpectators(data);
                }
                string message = Encoding.ASCII.GetString(data, 2, size - 2);
                ProcessMessageData(message);
                break;
            case CONNECTIONID:
                if (IsHost)
                    break;
                IsSpectator = (data[1] == 1);
                Debug.Log("Received connection message");
                byte[] connectionMessage = GetConnectionMessage();
                client.SendToServer(connectionMessage);
                break;
            case GAMESTATEID:
                if (!IsSpectator)
                    break;
                ProcessGameState(data);
                Debug.Log("Received game state");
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

    private void ProcessGameState(byte[] buffer)
    {
        ChessGameManager.Instance.SetTeamTurn((int)buffer[1]);
        ChessGameManager.Instance.SetScore(0, buffer[2]);
        ChessGameManager.Instance.SetScore((ChessGameManager.EChessTeam)1, buffer[3]);
        ChessGameManager.BoardState boardState = new ChessGameManager.BoardState();
        boardState.Reset();

        int boardSize = ChessGameManager.Instance.GetBoardSize;
        int totalSquares = boardSize * boardSize;
        int offset = 4;
        for (int i = 0; i < totalSquares; i++)
        {
            ChessGameManager.BoardSquare square = boardState.squares[i];
            square.piece = (ChessGameManager.EPieceType)buffer[offset++];
            square.team = (ChessGameManager.EChessTeam)buffer[offset++];
            boardState.squares[i] = square;
        }
        
        ChessGameManager.Instance.SetBoardState(boardState);
    }

    private void HandleDisconnection()
    {
        byte[] buffer = new byte[1];
        buffer[0] = DISCONNECTIONID;
        if (IsHost)
        {
            host.SendToClients(buffer);
            System.Threading.Thread.Sleep(50);
            IsStop = true;
            host.DisconnectFromClient();
            return;
        }
        client.DisconnectFromServer();
        client.Terminate();
        IsStop = true;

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
