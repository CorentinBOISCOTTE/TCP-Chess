using Global;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIDisconnectButton : UIPanel
{
    [SerializeField] Button disconnectButton;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        State = UIState.DisconnectButton;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Enable()
    {
        disconnectButton.gameObject.SetActive(true);
    }
    public override void Disable()
    {
        disconnectButton.gameObject.SetActive(false);
    }

    public void OnDisconnectButtonClicked()
    {
        Debug.Log("Disconnect Button Clicked");
        NetWorkManager.Instance.SendDisconnectionMessage();
        ChessGameManager.Instance.DestroyPieces();
        
        UIManager.Instance.DisablePanel(State);
        UIManager.Instance.DisablePanel(UIState.InfoText);
        
        UIManager.Instance.EnablePanel(UIState.LocalButton);
        UIManager.Instance.EnablePanel(UIState.JoinButton);
        UIManager.Instance.EnablePanel(UIState.HostButton);
        
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
