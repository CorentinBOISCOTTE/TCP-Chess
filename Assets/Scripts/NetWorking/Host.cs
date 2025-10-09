using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Text;

public class Host
{
    private readonly int port;
    private Socket socket, clientSocket;
    private readonly List<Socket> spectatorSockets = new List<Socket>();
    private readonly List<int> spectatorsToSetup =  new List<int>();
    private readonly IPAddress ipAddress;
    private readonly IPEndPoint localEndPoint;

    public Host(int port)
    {
        this.port = port;
        ipAddress = NetWorking.GetIPV4FromAddressList();
        
        socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        
        localEndPoint = new IPEndPoint(ipAddress, this.port);
        
        socket.Bind(localEndPoint);
        socket.Listen(10);
        socket.Blocking = false;
        socket.ReceiveTimeout = 100;
        socket.SendTimeout = 100;
        NetWorkManager.Instance.AddSystemMessage("Waiting for player...");
    }

    public void Destroy()
    {
        DisconnectFromClients();
        CloseServer();
        Terminate();
    }
    
    public void Update()
    {
        try
        {
            if (clientSocket == null)
            {
                clientSocket = socket.Accept();
                Debug.Log("Accepted connection");
                byte[] connectionMessage = NetWorkManager.Instance.GetConnectionMessage();
                connectionMessage[1] = 0;
                NetWorkManager.Instance.AddBufferToSend(connectionMessage);
                ChessGameManager.Instance.LaunchGame(false);
                NetWorkManager.Instance.AddSystemMessage("Player connected!");
            }
            else
            {
                if (spectatorsToSetup.Count > 0)
                {
                    for (int i = 0; i < spectatorsToSetup.Count; i++)
                    {
                        SendBoardState(spectatorsToSetup[i]);
                    }
                    spectatorsToSetup.Clear();
                }
                
                Socket spectatorSocket = socket.Accept();
                Debug.Log("Accepted new spectator connection");
                byte[] connectionMessage = NetWorkManager.Instance.GetConnectionMessage();
                connectionMessage[1] = 1;
                spectatorSocket.Send(connectionMessage);
                spectatorSockets.Add(spectatorSocket);
                spectatorsToSetup.Add(spectatorSockets.Count - 1);
                Debug.Log("Spectators: " +  spectatorSockets.Count);
            }
        }
        catch (SocketException) {}
    }
    
    public void DisconnectFromClients()
    {
        Debug.Log("Disconnect from clients");
        NetWorking.CloseSocket(clientSocket);
        foreach (Socket spectatorSocket in spectatorSockets)
        {
            NetWorking.CloseSocket(spectatorSocket);
        }
        clientSocket = null;
        spectatorSockets.Clear();
        spectatorsToSetup.Clear();
    }

    public void CloseServer()
    {
        NetWorking.ShutDownSocket(socket, SocketShutdown.Both);
    }
    public void Terminate()
    {
        NetWorking.CloseSocket(socket);
        socket.Dispose();
        socket = null;
    }
    
    public void SendToClients(byte[] buffer)
    {
        try
        {
            if (clientSocket != null)
            {
                if (clientSocket.Connected)
                    clientSocket.Send(buffer);
            }
        }
        catch (SocketException) {}
        
        if (spectatorSockets.Count <= 0)
            return;

        foreach (Socket spectatorSocket in spectatorSockets.Where(spectatorSocket => spectatorSocket != null).Where(spectatorSocket => spectatorSocket.Connected))
        {
            try
            {
                spectatorSocket.Send(buffer);
            }
            catch (SocketException) {}
        }
    }

    public void SendToSpectators(byte[] buffer)
    {
        if (spectatorSockets.Count <= 0)
            return;

        foreach (Socket spectatorSocket in spectatorSockets.Where(spectatorSocket => spectatorSocket != null).Where(spectatorSocket => spectatorSocket.Connected))
        {
            try
            {
                spectatorSocket.Send(buffer);
            }
            catch (SocketException) {}
        }
    }

    public int ReceiveFromClient(byte[] buffer)
    {
        if (clientSocket == null)
            return 0;
        if (!clientSocket.Connected)
            return 0;
        
        try
        {
            int bytesRead = clientSocket.Receive(buffer);
            return bytesRead;
        }
        catch (SocketException) {}
        return 0;
    }

    public void ReceiveFromSpectators()
    {
        for (int i =  0; i < spectatorSockets.Count; ++i)
        {
            Socket spectatorSocket = spectatorSockets[i];
            byte[] buffer = new byte[1024];
            int bytesRead = 0;
            try
            {
                bytesRead = spectatorSocket.Receive(buffer);
            }
            catch (SocketException) {}
            if (bytesRead <= 0)
                continue;
            if (buffer[0] == NetWorkManager.Instance.GetDisconnectionID)
                DisconnectSpectator(spectatorSocket);
        }
    }

    public void DisconnectSpectator(Socket spectatorSocket)
    {
        NetWorking.CloseSocket(spectatorSocket);
        spectatorSockets.Remove(spectatorSocket);
        Debug.Log("Spectators: " +  spectatorSockets.Count);
    }
    
    public bool IsConnected()
    {
        return socket.Connected;
    }

    private void SendBoardState(int index)
    {
        ChessGameManager.BoardState boardState = ChessGameManager.Instance.GetBoardState();
        int boardSize = ChessGameManager.Instance.GetBoardSize;
        int totalSquares = boardSize * boardSize;
        int turn = ChessGameManager.Instance.GetTeamTurn;
        
        byte id = NetWorkManager.Instance.GetGameStateID;
        
        byte[] buffer = new byte[totalSquares * 2 + 4];
        
        buffer[0] = id;
        buffer[1] = (byte)turn;
        buffer[2] = (byte)ChessGameManager.Instance.GetScore(ChessGameManager.EChessTeam.White);
        buffer[3] = (byte)ChessGameManager.Instance.GetScore(ChessGameManager.EChessTeam.Black);
        
        int offset = 4;
        for (int i = 0; i < totalSquares; ++i)
        {
            buffer[offset++] = (byte)boardState.squares[i].piece;
            buffer[offset++] = (byte)boardState.squares[i].team;
        }

        try
        {
            spectatorSockets[index].Send(buffer);
        }
        catch (SocketException) {}
    }
}
