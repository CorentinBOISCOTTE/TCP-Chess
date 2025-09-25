using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;

public class NetWorking : MonoBehaviour
{
    static NetWorking m_instance;
    
    public static NetWorking Instance 
    {
        get
        {
            if (m_instance == null)
                m_instance = FindObjectOfType<NetWorking>();
            return m_instance;
        }
    }
    
    
    public IPAddress GetIPV4FromAddressList()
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
