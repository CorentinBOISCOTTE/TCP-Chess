using System.Collections.Generic;
using Global;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using WebSocketSharp;
using Button = UnityEngine.UI.Button;

public class UIChat : UIPanel
{
    [SerializeField] private Button OpenChatButton;
    [SerializeField] private Button CloseChatButton;
    
    [SerializeField] private TMP_InputField messageInputField;
    [SerializeField] private Button sendMessageButton;
    [SerializeField] private GameObject scrollContent;
    [SerializeField] private GameObject textObject;
    [SerializeField] private uint maxMessages = 20;
    
    private List<ChatMessage> messageList = new List<ChatMessage>();
    void Start()
    {
        State = UIState.ChatButton;
        UIManager.Instance.DisablePanel(State);
    }

    void Update()
    {
        if (messageList.Count >= maxMessages)
        {
            Destroy(messageList[0].text.gameObject);
            messageList.RemoveAt(0);
        }

        string lastMessage = NetWorkManager.Instance.GetLastMessage();

        if (lastMessage.IsNullOrEmpty())
            return;
        
        if (!NetWorkManager.Instance.GetIsSpectator)
            DisplayMessage(lastMessage, true);
        else
            DisplayMessage(lastMessage, NetWorkManager.Instance.GetInvertSenderName);
    }

    public override void Enable()
    {
        OpenChatButton.gameObject.SetActive(true);
        
        messageInputField.gameObject.SetActive(false);
        sendMessageButton.gameObject.SetActive(false);
        scrollContent.transform.parent.parent.gameObject.SetActive(false);
    }

    public override void Disable()
    {
        OpenChatButton.gameObject.SetActive(false);
        messageInputField.gameObject.SetActive(false);
        sendMessageButton.gameObject.SetActive(false);
        scrollContent.transform.parent.parent.gameObject.SetActive(false);
    }
    
    public void OnOpenChatButtonClicked()
    {
        OpenChatButton.gameObject.SetActive(false);
        
        CloseChatButton.gameObject.SetActive(true);
        sendMessageButton.gameObject.SetActive(true);
        messageInputField.gameObject.SetActive(true);
        scrollContent.transform.parent.parent.gameObject.SetActive(true);
    }

    public void OnSendMessageButtonClicked()
    {
        if (NetWorkManager.Instance.GetIsSpectator)
            return;
        
        if (messageInputField.text.IsNullOrEmpty())
            return;
        
        Debug.Log("Message send : " + messageInputField.text);
        
        NetWorkManager.Instance.SendChatMessage(messageInputField.text);
        // Send data to network
        
        DisplayMessage(messageInputField.text);
    }

    public void OnCloseChatButtonClicked()
    {
        OpenChatButton.gameObject.SetActive(true);
        
        sendMessageButton.gameObject.SetActive(false);
        messageInputField.gameObject.SetActive(false);
        CloseChatButton.gameObject.SetActive(false);
        scrollContent.transform.parent.parent.gameObject.SetActive(false);
    }

    private void DisplayMessage(string message, bool invertSenderName = false)
    {
        bool isHost = NetWorkManager.Instance.GetIsHost;

        string messageHeader = (isHost ^ invertSenderName) ? "Host: " : "Client: ";

        ChatMessage chatMessage = new ChatMessage();
        chatMessage.message = messageHeader + message;
        GameObject newTextObject = Instantiate(textObject, scrollContent.transform);
        chatMessage.text = newTextObject.GetComponent<Text>();
        chatMessage.text.text = chatMessage.message;
        
        messageList.Add(chatMessage);
    }
}

[System.Serializable]
public class ChatMessage
{
    public string message;
    public Text text;
}