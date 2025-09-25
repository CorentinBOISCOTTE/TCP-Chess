using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;


public class Client : MonoBehaviour
{
    private IPAddress ip; // IP address
    private Socket socket; // Link to other clients / servers
    
    // Start is called before the first frame update
    void Start()
    {
        ip = NetWorking.Instance.GetIPV4FromAddressList();
        Debug.Log("IP address " + ip.ToString());

        //entry = Dns.GetHostEntry();
        //ip = entry.AddressList[0];
        //
        //socket = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
    }

    // Update is called once per frame
    void Update()
    {
        //string testText = "TestText";
        //byte[] bytes = System.Runtime.Serialization.Formatters.Binary.BinaryFormatter(testText);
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
