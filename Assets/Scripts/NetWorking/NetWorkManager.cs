using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class NetWorkManager : MonoBehaviour
{
    static NetWorkManager instance = null;
    public static NetWorkManager Instance 
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType<NetWorkManager>();
            return instance;
        }
    }
    
    private Host host = null;
    private Client client = null;
    [SerializeField] private string ServerIP = "127.0.0.1";
    [SerializeField] private int ServerPort = 11000;
    [SerializeField] private bool IsHost = false;
    void Start()
    {
        if (IsHost)
        {
            host = new Host(ServerPort);
        }
        else
        {
            client = new Client();
            client.ConnectToServer(ServerIP, ServerPort);
        }
    }

    void Update()
    {
        if (IsHost == true && !host.IsConnected())
        {
            host.Update();
        }
    }

    void SendMessage(string message)
    {
        byte[] msg = Encoding.ASCII.GetBytes(message);

        if (!IsHost)
        {
            client.SendToServer(msg);
        }
        else
        {
            // TODO : ADD Host send to client
        }
    }
}
