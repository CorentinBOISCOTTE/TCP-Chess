using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Global;
using UnityEngine;
using Random = UnityEngine.Random;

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
    private Queue<String> systemMessages = new Queue<String>();
    private Queue<byte[]> buffers = new Queue<byte[]>();
    private Queue<byte[]> spectatorBuffers = new Queue<byte[]>();
    private Host host = null;
    private Client client = null;
    [SerializeField] private string ServerIP = "127.0.0.1";
    [SerializeField] private int ServerPort = 11000;
    private bool IsHost = false;
    private bool IsSpectator = false;
    private bool InvertSenderName = false;
    private bool IsWhite = true;
    [SerializeField] private bool IsStarted = false;
    [SerializeField] private bool IsStop = false;

    [SerializeField] private const byte MOVEID = 128;
    [SerializeField] private const byte MESSAGEID = 129;
    [SerializeField] private const byte CONNECTIONID = 130;
    [SerializeField] private const byte GAMESTATEID = 131;
    [SerializeField] private const byte TURNID = 132;
    [SerializeField] private const byte DISCONNECTIONID = 255;

    public bool GetIsHost => IsHost;
    public bool GetIsSpectator => IsSpectator;
    public bool GetInvertSenderName => InvertSenderName;
    public bool GetIsWhite => IsWhite;
    public byte GetMoveID => MOVEID;
    public byte GetMessageID => MESSAGEID;
    public byte GetConnectionID => CONNECTIONID;
    public byte GetGameStateID => GAMESTATEID;
    public byte GetTurnID => TURNID;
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
        
        if (IsHost)
        {
            host.Update();
            if (spectatorBuffers.Count > 0)
                host.SendToSpectators(spectatorBuffers.Dequeue());
            else if (buffers.Count > 0)
                host.SendToClients(buffers.Dequeue());
        }
        else if (buffers.Count > 0)
            client.SendToServer(buffers.Dequeue());
    }

    public void SendChatMessage(string message)
    {
        Debug.Log(message);
        
        byte[] msg = Encoding.ASCII.GetBytes(message);
        
        byte[] buffer = new byte[msg.Length + 2];
        buffer[0] = MESSAGEID;
        buffer[1] = (byte)(IsHost ? 1 : 0);
        Array.Copy(msg, 0, buffer, 2, msg.Length);

        buffers.Enqueue(buffer);
    }
    
    public byte[] GetConnectionMessage()
    {
        byte[] buffer = new byte[2];
        buffer[0] = CONNECTIONID;
        return buffer;
    }
    public void SendDisconnectionMessage()
    {
        if (IsHost)
        {
            if (host == null)
                return;
            if (!host.IsConnected())
                return;
        }
        else
        {
            if (client == null)
                return;
            if (!client.IsConnected())
                return;
        }
        
        byte[] buffer = new byte[4];
        buffer[0] = DISCONNECTIONID;
        buffer[1] = (byte)(DateTime.Now.Hour);
        buffer[2] = (byte)(DateTime.Now.Minute);
        buffer[3] = (byte)(DateTime.Now.Second);
        
        buffers.Enqueue(buffer);
        
        Debug.Log("Sent disconnection message");
    }
    
    public void SendMove(ChessGameManager.Move move)
    {
        byte[] buffer = new byte[3];
        buffer[0] = MOVEID;
        buffer[1] = (byte)move.from;
        buffer[2] = (byte)move.to;
        
        buffers.Enqueue(buffer);
    }
    
    public void ResetTurn()
    {
        if (!IsHost)
            return;
        
        System.Random rng = new System.Random();
        IsWhite = rng.Next(0, 2) == 1;
         
        if (IsWhite)
            AddSystemMessage("You now play as white!");
        else
            AddSystemMessage("You now play as black!");
        
        byte[] buffer = new byte[2];
        buffer[0] = TURNID;
        buffer[1] = (byte)(IsWhite ? 1 : 0);
        
        buffers.Enqueue(buffer);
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
            host.ReceiveFromSpectators();
        }

        if (size == 0)
            return;
        
        Debug.Log(size + "; " + data[0]);

        switch (data[0])
        {
            case MOVEID:
                Debug.Log("Checking move validity...");
                if (size < 3)
                    return;
                
                Debug.Log("Move: " + data[1] + ", " + data[2]);

                int[] moveArray = new int[2];
                moveArray[0] = data[1];
                moveArray[1] = data[2];
                
                ProcessMoveData(moveArray);
                Debug.Log("Move processed");
                
                if (IsHost)
                    spectatorBuffers.Enqueue(data);
                break;
            case MESSAGEID:
                InvertSenderName = (data[1] == 1);
                if (IsHost)
                {
                    data[1] = 0;
                    spectatorBuffers.Enqueue(data);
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
                AddSystemMessage("Successfully connected to host!");
                break;
            case GAMESTATEID:
                if (!IsSpectator)
                    break;
                ProcessGameState(data);
                Debug.Log("Received game state");
                break;
            case TURNID:
                if (IsSpectator)
                    break;
                IsWhite = (data[1] == 0);
                if (IsWhite)
                    AddSystemMessage("You now play as white!");
                else
                    AddSystemMessage("You now play as black!");
                break;
            case DISCONNECTIONID:
                Debug.Log("Disconnection time: " + data[1] + ":" +  data[2] + ":" + data[3]);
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
        byte[] buffer = new byte[4];
        buffer[0] = DISCONNECTIONID;
        buffer[1] = (byte)(DateTime.Now.Hour);
        buffer[2] = (byte)(DateTime.Now.Minute);
        buffer[3] = (byte)(DateTime.Now.Second);
        
        UIInfoText infoText = FindObjectOfType<UIInfoText>();
        if (IsHost)
        {
            Debug.Log("Client requested disconnection");
            host.SendToClients(buffer);
            System.Threading.Thread.Sleep(50);
            Debug.Log("Client disconnection message send back");
            IsStop = true;
            IsStarted = false;
            host.Destroy();
            host = null;
            Debug.Log("host destroy");
            if (infoText != null)
            {
                infoText.SetText("client disconnected");
            }
            return;
        }
        Debug.Log("host requested disconnection");
        client.SendToServer(buffer);
        System.Threading.Thread.Sleep(50);
        Debug.Log("host disconnection message send back");
        client.Destroy();
        client = null;
        IsStop = true;
        IsStarted = false;
        Debug.Log("client destroy");
        if (infoText != null)
        {
            infoText.SetText("host disconnected");
        }
        
        UIManager.Instance.EnablePanel(UIState.InfoText);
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

    public string GetSystemMessage()
    {
        if (systemMessages.Count <= 0)
            return "";
        
        return systemMessages.Dequeue();
    }

    public void AddSystemMessage(string message)
    {
        systemMessages.Enqueue(message);
    }

    public void AddBufferToSend(byte[] buffer)
    {
        buffers.Enqueue(buffer);
    }
}
