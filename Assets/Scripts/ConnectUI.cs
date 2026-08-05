using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class ConnectUI : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private GameObject uiMenu;

    void Start()
    {
        if (hostButton) hostButton.onClick.AddListener(HostButtonClicked);
        if (clientButton) clientButton.onClick.AddListener(ClientButtonClicked);
    }

    private void HostButtonClicked()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.StartHost();
            if (uiMenu) uiMenu.SetActive(false);
        }
    }

    private void ClientButtonClicked()
    {   
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.StartClient();
            if (uiMenu) uiMenu.SetActive(false);
        }
    }
}
