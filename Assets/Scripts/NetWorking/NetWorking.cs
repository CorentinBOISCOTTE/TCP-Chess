using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;

public class NetWorking
{
    public static IPAddress GetIPV4FromAddressList()
    {
        string myHostName = Dns.GetHostName();
        
        foreach (IPAddress ip in Dns.Resolve(myHostName).AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                return ip;
            }
        }
        return IPAddress.Any;
    }
}
