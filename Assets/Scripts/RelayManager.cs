using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class RelayManager : MonoBehaviour
{
    public static RelayManager Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    async void Start()
    {
        // 1. Ініціалізація сервісів Unity та анонімний вхід (обов'язково для Relay)
        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    /// <summary>
    /// Створити кімнату (Host) та отримати унікальний код для друзів
    /// </summary>
    public async Task<string> CreateRelay(int maxPlayers = 4)
    {
        try
        {
            // Створюємо алокацію (максимальна кількість клієнтів мінус 1 для хоста)
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers - 1);
            
            // Отримуємо текстовий код кімнати
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            // Налаштовуємо транспортний рівень через Relay Data
            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));

            // Запускаємо гру як Хост
            NetworkManager.Singleton.StartHost();
            
            Debug.Log($"Relay успішно створено. Код кімнати: {joinCode}");
            return joinCode;
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Помилка створення Relay: {e.Message}");
            return null;
        }
    }

    /// <summary>
    /// Приєднатися до кімнати за текстовим кодом (Client)
    /// </summary>
    public async Task<bool> JoinRelay(string joinCode)
    {
        try
        {
            Debug.Log($"Спроба підключення за кодом: {joinCode}");
            
            // Отримуємо дані алокації за кодом кімнати
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

            // Налаштовуємо транспортний рівень для клієнта
            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetRelayServerData(AllocationUtils.ToRelayServerData(joinAllocation, "dtls"));

            // Запускаємо клієнт і підключаємося до хоста
            return NetworkManager.Singleton.StartClient();
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"Помилка підключення до Relay: {e.Message}");
            return false;
        }
    }
}