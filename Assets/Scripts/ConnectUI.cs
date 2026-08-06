using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;

public class ConnectUI : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private TMP_InputField joinCodeInput;
    
    // Нові панелі та елементи UI
    [SerializeField] private GameObject buttonsPanel;     // Панель з кнопками Host / Client і полем введення
    [SerializeField] private GameObject hostCodePanel;    // Панель, яка з'явиться у хоста з кодом
    [SerializeField] private TMP_Text codeDisplaytext;    // Текст, де буде написано код
    [SerializeField] private Button copyButton;           // Кнопка "Скопіювати код"

    void Start()
    {
        hostButton.onClick.AddListener(() => HostButtonClicked());
        clientButton.onClick.AddListener(() => ClientButtonClicked());
        
        if (copyButton != null)
        {
            copyButton.onClick.AddListener(CopyCodeToClipboard);
        }

        // При запуску хост-панель ховаємо, а панель кнопок показуємо
        if (hostCodePanel != null) hostCodePanel.SetActive(false);
        if (buttonsPanel != null) buttonsPanel.SetActive(true);
    }

    private async void HostButtonClicked()
    {
        string joinCode = await RelayManager.Instance.CreateRelay(4);
        
        if (!string.IsNullOrEmpty(joinCode))
        {
            // Ховаємо кнопки вибору
            if (buttonsPanel != null) buttonsPanel.SetActive(false);
            
            // Вмикаємо панель коду для хоста
            if (hostCodePanel != null) hostCodePanel.SetActive(true);
            
            // Виводимо код
            if (codeDisplaytext != null)
            {
                codeDisplaytext.text = joinCode;
            }
            
            Debug.Log("Код кімнати: " + joinCode);
        }
    }

    private async void ClientButtonClicked() 
    { 
        if (joinCodeInput == null) return;

        string code = joinCodeInput.text;
        
        if (string.IsNullOrEmpty(code))
        {
            Debug.LogWarning("Введіть код кімнати!");
            return;
        }

        bool success = await RelayManager.Instance.JoinRelay(code);
        if (success)
        {
            // Якщо клієнт успішно приєднався — повністю ховаємо все меню
            gameObject.SetActive(false); 
        }
        else
        {
            Debug.LogError("Не вдалося підключитися за цим кодом.");
        }
    }

    // Метод для копіювання коду в буфер обміну
    private void CopyCodeToClipboard()
    {
        if (codeDisplaytext != null)
        {
            GUIUtility.systemCopyBuffer = codeDisplaytext.text;
            Debug.Log("Код скопійовано в буфер обміну: " + codeDisplaytext.text);
        }
    }
}