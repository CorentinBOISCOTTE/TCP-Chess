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
    private int port = 6900;
    private IPEndPoint localEndPoint;
    private bool needToConnect1, needToConnect2;

    public void Awake()
    {
        //if (port is < 1024 or > 65535)
        //    port = 6900;
        
        //ipAddress = NetWorking.Instance.GetIPV4FromAddressList();
        ipAddress = IPAddress.Parse("127.0.0.1");
        //this.port = port;
        
        socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        localEndPoint = new IPEndPoint(ipAddress, port);
        
        needToConnect1 = true;
        needToConnect2 = false;
        
        socket.Bind(localEndPoint);
        socket.Listen(10);
        socket.Blocking = false;
    }
    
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
    
    //public Server(int port = 6900)
    //{
    //    //if (port is < 1024 or > 65535)
    //    //    port = 6900;
    //    
    //    ipAddress = NetWorking.Instance.GetIPV4FromAddressList();
    //    //this.port = port;
    //    
    //    socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
    //    localEndPoint = new IPEndPoint(ipAddress, port);
    //    
    //    needToConnect1 = true;
    //    needToConnect2 = false;
    //    
    //    socket.Bind(localEndPoint);
    //    socket.Listen(10);
    //    socket.Blocking = false;
    //}
    
    public void WaitForHostPlayerConnection()
    {
        try
        {
            clientSocket1 = socket.Accept();
        }
        catch (Exception e)
        {
            needToConnect1 = true;
            return;
        }
        
        needToConnect1 = false;
        needToConnect2 = true;
        Debug.Log("Accepted connection 1");
    }

    public void WaitForSecondPlayerConnection()
    {
        try
        {
            clientSocket2 = socket.Accept();
        }
        catch (Exception e)
        {
            needToConnect2 = false;
            return;
        }
        
        needToConnect2 = true;
        Debug.Log("Accepted connection 2");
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
