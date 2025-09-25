using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using System.Net.Sockets;

public class Server : MonoBehaviour
{
    [SerializeField] private int port = 11000;
    
    private Socket socket, clientSocket1, clientSocket2;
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
            if (clientSocket1 == null)
            {
                clientSocket1 = socket.Accept();
                Debug.Log("Accepted connection 1");
            }
            else if (clientSocket2 == null)
            {
                clientSocket2 = socket.Accept();
                Debug.Log("Accepted connection 2");
            }
        }
        catch(SocketException){}
    }

    public void OnDestroy()
    {
        EndConnection();
    }
    
    public void EndConnection()
    {
        if (clientSocket2 != null)
        {
            clientSocket2.Shutdown(SocketShutdown.Both);
            clientSocket2.Close();
        }

        if (clientSocket1 != null)
        {
            clientSocket1.Shutdown(SocketShutdown.Both);
            clientSocket1.Close();
        }
        
        socket.Close();
    }
}
