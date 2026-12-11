using UnityEngine;

public static class NetworkConfig
{
    private const string BaseUrlLocal      = "http://localhost:8080";
    private const string BaseUrlLan        = "http://192.168.1.12:8080";
    private const string BaseUrlProduction = "https://your-server.com";

#if UNITY_ANDROID && !UNITY_EDITOR
    public static string ApiBaseUrl => BaseUrlLan;
#else
    public static string ApiBaseUrl => BaseUrlLocal;
#endif

    public static string RegisterUrl      => $"{ApiBaseUrl}/api/auth/register";

    public static string LoginUrl         => $"{ApiBaseUrl}/api/auth/login";

    public static string PlayerMeUrl      => $"{ApiBaseUrl}/api/player/me";

    public static string GameStatsUrl     => $"{ApiBaseUrl}/api/game/stats";

    public static string StartSessionUrl  => $"{ApiBaseUrl}/api/game/start-session";

    public static string RecordWinUrl     => $"{ApiBaseUrl}/api/game/record-win";

    public static string SaveProgressUrl => $"{ApiBaseUrl}/api/game/progress/save";

    public static string LoadProgressUrl => $"{ApiBaseUrl}/api/game/progress";

    public static string ExistsProgressUrl => $"{ApiBaseUrl}/api/game/progress/exists";

    public static string ClearProgressUrl => $"{ApiBaseUrl}/api/game/progress/clear";

    public const int RequestTimeoutSeconds = 15;
}
