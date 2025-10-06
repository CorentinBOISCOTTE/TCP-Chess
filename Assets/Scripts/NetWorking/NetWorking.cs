using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;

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

    public static void CloseSocket(Socket socket)
    {
        if (socket == null) return;
        
        try
        {
            socket.Close();
        }
        catch (ArgumentNullException ex)
        {
            Debug.Log("Argument null exception : " + ex.Message);
        }
        catch (SocketException ex)
        {
            Debug.Log("Socket exception : " + ex.Message);
        }
        catch (ObjectDisposedException ex)
        {
            Debug.Log("Object dispose exception : " + ex.Message);
        }
        catch (SecurityException ex)
        {
            Debug.Log("Security exception : " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Debug.Log("Invalid operation exception : " + ex.Message);
        }
    }

    public static void ShutDownSocket(Socket socket, SocketShutdown shutdown)
    {
        if (socket == null) return;
        
        try
        {
            if (socket is { Connected: true })
            {
                socket.Shutdown(shutdown);
            }
        }
        catch (ArgumentNullException ex)
        {
            Debug.Log("Argument null exception : " + ex.Message);
        }
        catch (SocketException ex)
        {
            Debug.Log("Socket exception : " + ex.Message);
        }
        catch (ObjectDisposedException ex)
        {
            Debug.Log("Object dispose exception : " + ex.Message);
        }
        catch (SecurityException ex)
        {
            Debug.Log("Security exception : " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Debug.Log("Invalid operation exception : " + ex.Message);
        }
        
    }
}
