using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;

public class Host
{
    private int port = 11000;
    private Socket socket, clientSocket;
    private IPAddress ipAddress;
    private IPEndPoint localEndPoint;

    public Host(int Port)
    {
        port = Port;
        ipAddress = NetWorking.GetIPV4FromAddressList();
        
        socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        localEndPoint = new IPEndPoint(ipAddress, port);
        
        socket.Bind(localEndPoint);
        socket.Listen(10);
        socket.Blocking = false;
        socket.ReceiveTimeout = 100;
        socket.SendTimeout = 100;
    }

    ~Host()
    {
        EndConnection();
    }
    
    public void Update()
    {
        try
        {
            if (clientSocket == null)
            {
                clientSocket = socket.Accept();
                Debug.Log("Accepted connection");
                byte[] msg = Encoding.ASCII.GetBytes("Connected");
                SendToClient(msg);
                byte[] buffer = new byte[1024];
                ReceiveFromClient(buffer);
            }
        }
        catch (SocketException) {}
    }
    
    public void EndConnection()
    {
        if (clientSocket is { Connected: true })
        {
            clientSocket.Shutdown(SocketShutdown.Both);
            clientSocket.Close();
        }
        
        socket.Close();
    }

    public bool IsConnected()
    {
        return socket.Connected;
    }

    public void SendToClient(byte[] buffer)
    {
        try
        {
            if (clientSocket != null && clientSocket.Connected)
            {
                clientSocket.Send(buffer);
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

    public void SendMove(ChessGameManager.Move move)
    {
        byte[] buffer = { (byte)move.from, (byte)move.to };
        
        try
        {
            if (clientSocket != null && clientSocket.Connected)
            {
                clientSocket.Send(buffer);
            }
        }
        catch (SocketException) {}
    }

    public ChessGameManager.Move ReceiveMoveFromClient()
    {
        ChessGameManager.Move move = new ChessGameManager.Move(); 
        
        if (socket == null)
            return move;
        
        byte[] buffer = new byte[2];
        
        try
        {
            int bytesRead = clientSocket.Receive(buffer);

            if (bytesRead != 2)
            {
                Debug.LogError("Error, not a valid move !!!");
                return move;
            }
            
            int[] moveArray = Array.ConvertAll(buffer, b => (int)b);
            move.from = moveArray[0];
            move.to = moveArray[1];
            return move;
        }
        catch (SocketException) {}
        return move;
    }
}
