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
    private readonly IPAddress ip; // IP address
    private Socket socket; // Link to other clients / servers
    
    private string serverIp;
    private int serverPort = 11000;
    
    public Client()
    {
        ip = NetWorking.GetIPV4FromAddressList();
        Debug.Log("IP address " + ip.ToString());
        
        socket = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        socket.Blocking = false;
        socket.ReceiveTimeout = 100;
        socket.SendTimeout = 100;
        
        NetWorkManager.Instance.AddSystemMessage("Connecting to host...");
    }
    
    public void Destroy()
    {
        DisconnectFromServer();
        Terminate();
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
            Debug.Log("Test mes couilles Object dispose exception : " + ex.Message);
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
        Debug.Log("Disconnect from server");
        NetWorking.ShutDownSocket(socket, SocketShutdown.Both);
    }

    public void Terminate()
    {
        NetWorking.CloseSocket(socket);
        socket.Dispose();
        socket = null;
    }
    
    public void SendToServer(byte[] buffer)
    {
        if (socket == null)
            return;
        if (!socket.Connected)
            return;
        
        try
        {
            socket.Send(buffer);
        }
        catch (SocketException) {}
    }

    public int ReceiveFromServer(byte[] buffer)
    {
        if (socket == null)
            return 0;
        try
        {
            int bytesRead = socket.Receive(buffer);
            return bytesRead;
        }
        catch (SocketException) {}
        return 0;
    }
    
    public bool IsConnected()
    {
        return socket.Connected;
    }
}
