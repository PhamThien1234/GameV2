using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    public string Token         { get; private set; }
    public string Username      { get; private set; }
    public string CharacterName { get; private set; }

    public bool IsLoggedIn => !string.IsNullOrEmpty(Token);

    public int  PlayCount          { get; private set; }
    public int  WinCount           { get; private set; }
    public int? FastestWinSeconds  { get; private set; }
    public string FastestWinFormatted { get; private set; } = "--:--";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("[GameDataManager] Khởi tạo Singleton — DontDestroyOnLoad.");
    }

    public void SetLoginData(string token, string username, string characterName)
    {
        Token         = token;
        Username      = username;
        CharacterName = characterName;
        Debug.Log($"[GameDataManager] Đăng nhập thành công: {username} ({characterName})");
    }

    public void UpdateStats(int playCount, int winCount, int? fastestWinSeconds, string fastestWinFormatted)
    {
        PlayCount           = playCount;
        WinCount            = winCount;
        FastestWinSeconds   = fastestWinSeconds;
        FastestWinFormatted = fastestWinFormatted ?? "--:--";
    }

    public void Logout()
    {
        Token         = null;
        Username      = null;
        CharacterName = null;
        PlayCount     = 0;
        WinCount      = 0;
        FastestWinSeconds   = null;
        FastestWinFormatted = "--:--";
        Debug.Log("[GameDataManager] Đã đăng xuất.");
    }
}
