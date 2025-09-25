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
    
    public Server(IPAddress ip, int port = 6900)
    {
        if (port is < 1024 or > 65535)
            port = 6900;
        
        ipAddress = ip;
        this.port = port;
        
        socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        localEndPoint = new IPEndPoint(ipAddress, port);
    }
    
    public void WaitForHostPlayerConnection()
    {
        socket.Bind(localEndPoint);
        socket.Listen(10);
        socket.Blocking = true;

        clientSocket1 = socket.Accept();
    }

    public void WaitForSecondPlayerConnection()
    {
        socket.Bind(localEndPoint);
        socket.Listen(10);
        socket.Blocking = true;

        clientSocket2 = socket.Accept();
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
