using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using System.Net.Sockets;

public class Server : MonoBehaviour
{
    private Socket socket, clientSocket1, clientSocket2;
    private IPAddress ipAddress;
    private int port;
    private IPEndPoint localEndPoint;
    private bool needToConnect1, needToConnect2;

    public void Update()
    {
        if (needToConnect1)
            WaitForHostPlayerConnection();
        else if (needToConnect2)
            WaitForSecondPlayerConnection();
    }

    public void OnDestroy()
    {
        EndConnection();
    }
    
    public Server(int port = 6900)
    {
        if (port is < 1024 or > 65535)
            port = 6900;
        
        ipAddress = NetWorking.Instance.GetIPV4FromAddressList();
        this.port = port;
        
        socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        localEndPoint = new IPEndPoint(ipAddress, port);
        
        needToConnect1 = true;
        needToConnect2 = false;
    }
    
    public void WaitForHostPlayerConnection()
    {
        socket.Bind(localEndPoint);
        socket.Listen(10);
        socket.Blocking = false;

        try
        {
            clientSocket1 = socket.Accept();
            needToConnect1 = true;
        }
        catch (Exception e)
        {
            needToConnect1 = false;
            needToConnect2 = true;
        }
    }

    public void WaitForSecondPlayerConnection()
    {
        socket.Bind(localEndPoint);
        socket.Listen(10);
        socket.Blocking = false;

        try
        {
            clientSocket2 = socket.Accept();
            needToConnect2 = true;
        }
        catch (Exception e)
        {
            needToConnect2 = false;
        }
    }
    
    public void EndConnection()
    {
        clientSocket2.Shutdown(SocketShutdown.Both);
        clientSocket2.Close();
        
        clientSocket1.Shutdown(SocketShutdown.Both);
        clientSocket1.Close();
        
        socket.Close();
    }
}
