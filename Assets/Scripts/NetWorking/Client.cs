using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Net;
using System.Net.Sockets;

public class Client : MonoBehaviour
{
    private IPAddress ip; // IP address
    private Socket socket; // Link to other clients / servers
    
    [SerializeField] private string serverIp;
    [SerializeField] private int serverPort;
    
    void Start()
    {
        ip = NetWorking.Instance.GetIPV4FromAddressList();
        Debug.Log("IP address " + ip.ToString());
        
        socket = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        
        ConnectToServer();
    }
    
    void Update()
    {
        //string testText = "TestText";
        //byte[] bytes = System.Runtime.Serialization.Formatters.Binary.BinaryFormatter(testText);
    }

    void OnDestroy()
    {
        DisconnectFromServer();
    }

    public void ConnectToServer()
    {
        try
        {
            IPAddress server = IPAddress.Parse(serverIp);
            IPEndPoint serverEndPoint = new IPEndPoint(server, serverPort);
            socket.Connect(serverEndPoint);
            Debug.Log("Socket connected to server");

        }
        catch (System.Exception ex)
        {
            Debug.Log(ex.ToString());
        }
    }
    
    public void DisconnectFromServer()
    {
        try
        {
            socket.Close();

        }
        catch (System.Exception ex)
        {
            Debug.Log(ex.ToString());
        }
    }
    
    public void SendToServer(byte[] buffer)
    {
        socket.Send(buffer);
    }

    public void ReceiveFromServer()
    {
        byte[] buffer = new byte[1024];
        int bufferSize = socket.Receive(buffer);
        
        
    }

    //public string ChooseIPV4FromAddressList(IPAddress[] addressList)
    //{
    //    foreach (IPAddress ip in addressList)
    //    {
    //        if (ip.AddressFamily == AddressFamily.InterNetwork)
    //        {
    //            return ip.ToString();
    //        }
    //        //string ipAddress = ip.ToString();
    //        //Regex ipRegex = new Regex(@"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b");
    //        //MatchCollection result = ipRegex.Matches(ipAddress);
    //        //
    //        //foreach (Match match in result)
    //        //{
    //        //    
    //        //}
    //    }
    //    return "127.0.0.1";
    //}
}
