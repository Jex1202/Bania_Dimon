/*
2026-08-06 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using System;
using UnityEngine;
using Steamworks;
using System.IO;

public class LobbyManager : MonoBehaviour
{
    private CallResult<LobbyCreated_t> m_LobbyCreated;
    private CSteamID m_CurrentLobbyID;
    private string logFilePath = "debug_log.txt";

    void Start()
    {
        // Реєстрація колбеку створення лобі
        m_LobbyCreated = CallResult<LobbyCreated_t>.Create(OnLobbyCreated);
    }

    private void LogToFile(string message)
    {
        File.AppendAllText(logFilePath, $"[{DateTime.Now}] {message}{Environment.NewLine}");
    }

    // 1. Метод створення лобі
    public void CreateSteamLobby()
    {
        if (!SteamManager.Initialized)
        {
            Debug.LogError("Steam не ініціалізовано! Неможливо створити лобі.");
            LogToFile("Failed to create lobby: Steam not initialized.");
            return;
        }

        LogToFile("Attempting to create lobby...");
        SteamAPICall_t handle = SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, 4);
        m_LobbyCreated.Set(handle);
    }

    private void OnLobbyCreated(LobbyCreated_t pCallback, bool bIOFailure)
    {
        LogToFile($"OnLobbyCreated: Result={pCallback.m_eResult}, IOFailure={bIOFailure}");

        if (pCallback.m_eResult == EResult.k_EResultOK && !bIOFailure)
        {
            m_CurrentLobbyID = new CSteamID(pCallback.m_ulSteamIDLobby);
            Debug.Log($"Лоббі успішно створено! ID: {m_CurrentLobbyID}");
            LogToFile($"Lobby created successfully. ID: {m_CurrentLobbyID}");
            
            // Автоматично відкриваємо вікно запрошень після створення
            InviteFriends();
        }
        else
        {
            Debug.LogError($"Не вдалося створити лобі. Result: {pCallback.m_eResult}");
            LogToFile($"Failed to create lobby. Result: {pCallback.m_eResult}");
        }
    }

    // 2. Метод запрошення друзів через Steam Overlay
    public void InviteFriends()
    {
        if (m_CurrentLobbyID.IsValid())
        {
            SteamFriends.ActivateGameOverlayInviteDialog(m_CurrentLobbyID);
            LogToFile("Invite dialog opened.");
        }
        else
        {
            Debug.LogWarning("Лоббі ще не створено або недійсне.");
            LogToFile("Failed to open invite dialog: Invalid Lobby ID.");
        }
    }
}
