using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;

public class Host : MonoBehaviour
{
    [SerializeField] private int port = 11000;
    
    private Socket socket, clientSocket;
    private IPAddress ipAddress;
    private IPEndPoint localEndPoint;
    
    private bool needToConnect1;

    public void Awake()
    {
        ipAddress = NetWorking.Instance.GetIPV4FromAddressList();
        
        socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        localEndPoint = new IPEndPoint(ipAddress, port);
        
        needToConnect1 = true;
        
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
        catch (SocketException)
        {
            // no pending connection yet → ignore
        }
    }

    public void OnDestroy()
    {
        EndConnection();
    }

    public void WaitForPlayerConnection()
    {
        try
        {
            clientSocket = socket.Accept();
        }
        catch (System.Exception e)
        {
            return;
        }
        Debug.Log("Accepted connection");
    }
    
    public void EndConnection()
    {
        if (clientSocket != null)
        {
            clientSocket.Shutdown(SocketShutdown.Both);
            clientSocket.Close();
        }
        
        socket.Close();
    }
}
