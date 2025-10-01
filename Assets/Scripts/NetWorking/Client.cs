using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Text;

public class Client
{
    private IPAddress ip; // IP address
    private Socket socket; // Link to other clients / servers
    
    private string serverIp;
    private int serverPort = 11000;
    
    public Client()
    {
        ip = NetWorking.GetIPV4FromAddressList();
        Debug.Log("IP address " + ip.ToString());
        
        socket = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        socket.Blocking = false;
    }

    ~Client()
    {
        ShutDown();
        DisconnectFromServer();
    }

    public void ConnectToServer(string hostIp, int hostPort)
    {
        
        serverIp = hostIp;
        serverPort = hostPort;
        
        try
        {
            IPAddress server = IPAddress.Parse(serverIp);
            IPEndPoint serverEndPoint = new IPEndPoint(server, serverPort);
            socket.Connect(serverEndPoint);
            Debug.Log("Socket connected to server : " + server.ToString());
            byte[] buffer = new byte[1024];
            ReceiveFromServer(buffer);
            byte[] msg = Encoding.ASCII.GetBytes("Connected");
        }
        catch (ArgumentNullException ex)
        {
            Debug.Log("Argument null exception : " + ex.Message);
        }
        catch (SocketException ex)
        {
            Debug.Log("Socket exception : " + ex.Message);
        }
        catch (ObjectDisposedException ex)
        {
            Debug.Log("Object dispose exception : " + ex.Message);
        }
        catch (SecurityException ex)
        {
            Debug.Log("Security exception : " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Debug.Log("Invalid operation exception : " + ex.Message);
        }
    }
    
    public void ShutDown()
    {
        try
        {
            if (socket is { Connected: true })
            {
                socket.Shutdown(SocketShutdown.Both);
            }
        }
        catch (ArgumentNullException ex)
        {
            Debug.Log("Argument null exception : " + ex.Message);
        }
        catch (SocketException ex)
        {
            Debug.Log("Socket exception : " + ex.Message);
        }
        catch (ObjectDisposedException ex)
        {
            Debug.Log("Object dispose exception : " + ex.Message);
        }
        catch (SecurityException ex)
        {
            Debug.Log("Security exception : " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Debug.Log("Invalid operation exception : " + ex.Message);
        }
    }
    
    public void DisconnectFromServer()
    {
        try
        {
            socket.Close();
        }
        catch (ArgumentNullException ex)
        {
            Debug.Log("Argument null exception : " + ex.Message);
        }
        catch (SocketException ex)
        {
            Debug.Log("Socket exception : " + ex.Message);
        }
        catch (ObjectDisposedException ex)
        {
            Debug.Log("Object dispose exception : " + ex.Message);
        }
        catch (SecurityException ex)
        {
            Debug.Log("Security exception : " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Debug.Log("Invalid operation exception : " + ex.Message);
        }
    }
    
    public void SendToServer(byte[] buffer)
    {
        if (socket == null || !socket.Connected)
            return;
        try
        {
            socket.Send(buffer);
        }
        catch (SocketException ex)
        {
            
        }
    }

    public int ReceiveFromServer(byte[] buffer)
    {
        if (socket == null || !socket.Connected)
            return 0;
        try
        {
            int bytesRead = socket.Receive(buffer);
            return bytesRead;
        }
        catch (SocketException ex)
        {
            
        }
        return 0;
    }
    
    public bool IsConnected()
    {
        return socket.Connected;
    }
}
