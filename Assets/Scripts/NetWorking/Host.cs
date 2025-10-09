using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Text;

public class Host
{
    private int port = 11000;
    private Socket socket, clientSocket;
    private List<Socket> spectatorSockets = new List<Socket>();
    private List<int> spectatorsToSetup =  new List<int>();
    private IPAddress ipAddress;
    private IPEndPoint localEndPoint;

    public Host(int Port)
    {
        port = Port;
        ipAddress = NetWorking.GetIPV4FromAddressList();
        
        socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        
        localEndPoint = new IPEndPoint(ipAddress, port);
        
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
        Debug.Log("Disconnect from client");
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
            if (clientSocket != null && clientSocket.Connected)
            {
                clientSocket.Send(buffer);
            }

            if (spectatorSockets.Count <= 0)
                return;

            foreach (Socket spectatorSocket in spectatorSockets)
            {
                if (spectatorSocket == null)
                    continue;

                if (!spectatorSocket.Connected)
                    continue;
                spectatorSocket.Send(buffer);
            }
        }
        catch (SocketException) {}
    }

    public void SendToSpectators(byte[] buffer)
    {
        try
        {
            if (spectatorSockets.Count <= 0)
                return;

            foreach (Socket spectatorSocket in spectatorSockets)
            {
                if (spectatorSocket == null)
                    continue;

                if (!spectatorSocket.Connected)
                    continue;
                spectatorSocket.Send(buffer);
            }
        }
        catch (SocketException) {}
    }

    public int ReceiveFromClient(byte[] buffer)
    {
        try
        {
            if (clientSocket != null && clientSocket.Connected)
            {
                int bytesRead = clientSocket.Receive(buffer);
                return bytesRead;
            }
        }
        catch (SocketException) {}
        return 0;
    }

    public void ReceiveFromSpectators()
    {
        //Dictionary<int, Tuple<int, byte[]>> received = new Dictionary<int, Tuple<int, byte[]>>();
        
        for (int i =  0; i < spectatorSockets.Count; ++i)
        {
            try
            {
                Socket spectatorSocket = spectatorSockets[i];
                byte[] buffer = new byte[1024];
                int bytesRead = spectatorSocket.Receive(buffer);
                if (bytesRead < 0)
                    continue;
                if (buffer[0] == NetWorkManager.Instance.GetDisconnectionID)
                    DisconnectSpectator(spectatorSocket);
            }
            catch (SocketException) {}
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
            Debug.Log("Board state");
        }
        catch (SocketException) {}
    }
}
