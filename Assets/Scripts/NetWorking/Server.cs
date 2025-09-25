using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using System.Net.Sockets;

public class Server : MonoBehaviour
{
    [SerializeField] private int port = 11000;
    
    private Socket socket, clientSocket;
    private IPAddress ipAddress;
    private IPEndPoint localEndPoint;

    public void Awake()
    {
        ipAddress = NetWorking.Instance.GetIPV4FromAddressList();
        
        socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        localEndPoint = new IPEndPoint(ipAddress, port);
        
        socket.Bind(localEndPoint);
        socket.Listen(10);
        socket.Blocking = false;
    }
    
    public void Update()
    {
        try
        {
            if (clientSocket == null)
            {
                clientSocket = socket.Accept();
                Debug.Log("Accepted connection");
            }
        }
        catch(SocketException) {}
    }

    public void OnDestroy()
    {
        EndConnection();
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
}
