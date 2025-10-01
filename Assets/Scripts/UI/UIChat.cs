using Global;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIChat : UIPanel
{
    [SerializeField] private Button OpenChatButton;
    [SerializeField] private Button CloseChatButton;
    
    [SerializeField] private TMP_InputField messageInputField;
    [SerializeField] private Button sendMessageButton;
    void Start()
    {
        State = UIState.ChatButton;
        UIManager.Instance.DisablePanel(State);
    }

    public override void Enable()
    {
        OpenChatButton.gameObject.SetActive(true);
        
        messageInputField.gameObject.SetActive(false);
        sendMessageButton.gameObject.SetActive(false);
    }

    public override void Disable()
    {
        OpenChatButton.gameObject.SetActive(false);
        messageInputField.gameObject.SetActive(false);
        sendMessageButton.gameObject.SetActive(false);
    }
    
    public void OnOpenChatButtonClicked()
    {
        OpenChatButton.gameObject.SetActive(false);
        
        CloseChatButton.gameObject.SetActive(true);
        sendMessageButton.gameObject.SetActive(true);
        messageInputField.gameObject.SetActive(true);
    }

    public void OnSendMessageButtonClicked()
    {
        Debug.Log("Message send : " + messageInputField.text);
        
        NetWorkManager.Instance.SendTestMessage(messageInputField.text);
        // Send data to network
    }

    public void OnCloseChatButtonClicked()
    {
        OpenChatButton.gameObject.SetActive(true);
        
        sendMessageButton.gameObject.SetActive(false);
        messageInputField.gameObject.SetActive(false);
        CloseChatButton.gameObject.SetActive(false);
    }
    
}
