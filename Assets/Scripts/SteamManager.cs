using UnityEngine;
using Steamworks;

// Скрипт має бути ЄДИНИМ на весь проєкт, ставиться на порожній GameObject у першій сцені
[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour
{
    protected static bool s_EverInitialized = false;

    protected static SteamManager s_instance;
    protected static SteamManager Instance
    {
        get
        {
            if (s_instance == null)
                return new GameObject("SteamManager").AddComponent<SteamManager>();
            return s_instance;
        }
    }

    protected bool m_bInitialized = false;
    public static bool Initialized => Instance.m_bInitialized;

    protected virtual void Awake()
    {
        // Скрипт має жити між сценами
        if (s_instance != null)
        {
            Destroy(gameObject);
            return;
        }
        s_instance = this;
        DontDestroyOnLoad(gameObject);

        if (s_EverInitialized)
        {
            throw new System.Exception("Спроба повторно ініціалізувати SteamAPI. Це заборонено.");
        }

        // Перевірка, чи запущено через steam_appid.txt / Steam клієнт
        if (!Packsize.Test())
        {
            Debug.LogError("[Steamworks.NET] Помилка Packsize.Test(), розмір структур неправильний.");
        }

        if (!DllCheck.Test())
        {
            Debug.LogError("[Steamworks.NET] Помилка DllCheck.Test()");
        }

        try
        {
            // Якщо гра запущена не через Steam - переспаунить її через Steam і закриє поточний процес
            if (SteamAPI.RestartAppIfNecessary(AppId_t.Invalid))
            {
                Application.Quit();
                return;
            }
        }
        catch (System.DllNotFoundException e)
        {
            Debug.LogError("[Steamworks.NET] Не вдалось завантажити native-бібліотеки. " + e);
            Application.Quit();
            return;
        }

        m_bInitialized = SteamAPI.Init();
        if (!m_bInitialized)
        {
            Debug.LogError("[Steamworks.NET] SteamAPI.Init() не вдався. Переконайтесь, що Steam клієнт запущений.");
        }

        s_EverInitialized = true;
    }

    protected virtual void OnEnable()
    {
        if (s_instance == null)
        {
            s_instance = this;
        }
    }

    protected virtual void OnDestroy()
    {
        if (s_instance != this) return;
        s_instance = null;

        if (!m_bInitialized) return;
        SteamAPI.Shutdown();
    }

    protected virtual void Update()
    {
        if (!m_bInitialized) return;
        SteamAPI.RunCallbacks();
    }
}