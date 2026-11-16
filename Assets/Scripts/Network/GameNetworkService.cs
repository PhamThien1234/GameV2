using System;
using System.Collections;
using UnityEngine;

public static class GameNetworkService
{
    [Serializable]
    private class GameStatsResponse
    {
        public int    playCount;
        public int    winCount;
        public int    fastestWinSeconds;
        public string fastestWinFormatted;
        public string lastPlayedAt;
    }

    [Serializable]
    private class RecordWinResponse
    {
        public string message;
        public int    winCount;
        public bool   isNewRecord;
        public int    fastestWinSeconds;
        public string fastestWinFormatted;
    }

    public static IEnumerator FetchStats(
        Action onSuccess = null,
        Action<string> onError = null)
    {
        if (!EnsureLoggedIn(onError)) yield break;

        yield return ApiClient.GetAuthenticated(
            url:       NetworkConfig.GameStatsUrl,
            jwtToken:  GameDataManager.Instance.Token,
            onSuccess: (responseBody) =>
            {
                GameStatsResponse stats = JsonUtility.FromJson<GameStatsResponse>(responseBody);
                if (stats != null)
                {
                    int? fastest = (stats.fastestWinSeconds > 0) ? stats.fastestWinSeconds : (int?)null;
                    GameDataManager.Instance.UpdateStats(
                        stats.playCount,
                        stats.winCount,
                        fastest,
                        stats.fastestWinFormatted
                    );
                    onSuccess?.Invoke();
                }
            },
            onError: (err) =>
            {
                Debug.LogWarning("[GameNetworkService] Lấy stats thất bại: " + err);
                onError?.Invoke(err);
            }
        );
    }

    public static IEnumerator StartSession(
        Action onSuccess = null,
        Action<string> onError = null)
    {
        if (!EnsureLoggedIn(onError)) yield break;

        yield return ApiClient.PostAuthenticated(
            url:       NetworkConfig.StartSessionUrl,
            jsonBody:  "{}",
            jwtToken:  GameDataManager.Instance.Token,
            onSuccess: (responseBody) =>
            {
                Debug.Log("[GameNetworkService] ✅ Ván chơi đã bắt đầu được ghi nhận.");
                onSuccess?.Invoke();
            },
            onError: (err) =>
            {
                Debug.LogWarning("[GameNetworkService] start-session thất bại (game vẫn chạy): " + err);
                onError?.Invoke(err);
            }
        );
    }

    public static IEnumerator RecordWin(
        int sessionDurationSeconds,
        Action<bool, int> onSuccess = null,
        Action<string> onError = null)
    {
        if (!EnsureLoggedIn(onError)) yield break;

        if (sessionDurationSeconds < 30) sessionDurationSeconds = 30;

        string json = $"{{\"sessionDurationSeconds\":{sessionDurationSeconds}}}";

        yield return ApiClient.PostAuthenticated(
            url:       NetworkConfig.RecordWinUrl,
            jsonBody:  json,
            jwtToken:  GameDataManager.Instance.Token,
            onSuccess: (responseBody) =>
            {
                RecordWinResponse result = JsonUtility.FromJson<RecordWinResponse>(responseBody);
                if (result != null)
                {
                    Debug.Log($"[GameNetworkService] ✅ Chiến thắng #{result.winCount}! " +
                              $"Kỷ lục mới: {result.isNewRecord} | " +
                              $"Thời gian nhanh nhất: {result.fastestWinFormatted}");

                    int? fastest = result.fastestWinSeconds > 0 ? result.fastestWinSeconds : (int?)null;
                    GameDataManager.Instance.UpdateStats(
                        GameDataManager.Instance.PlayCount,
                        result.winCount,
                        fastest,
                        result.fastestWinFormatted
                    );

                    onSuccess?.Invoke(result.isNewRecord, result.winCount);
                }
            },
            onError: (err) =>
            {
                Debug.LogWarning("[GameNetworkService] record-win thất bại: " + err);
                onError?.Invoke(err);
            }
        );
    }

    private static bool EnsureLoggedIn(Action<string> onError)
    {
        if (GameDataManager.Instance == null || !GameDataManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("[GameNetworkService] Chưa đăng nhập — bỏ qua API call.");
            onError?.Invoke("Chưa đăng nhập.");
            return false;
        }
        return true;
    }
}
