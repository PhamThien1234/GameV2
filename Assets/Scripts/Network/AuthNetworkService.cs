using System;
using System.Collections;
using UnityEngine;

public static class AuthNetworkService
{
    [Serializable]
    private class LoginResponse
    {
        public string token;
        public long   expiresIn;
        public string username;
        public string characterName;
    }

    [Serializable]
    private class ErrorResponse
    {
        public string error;
        public string message;
    }

    public static IEnumerator Login(
        string username,
        string password,
        Action onSuccess,
        Action<string> onError)
    {
        string json = $"{{\"username\":\"{EscapeJson(username)}\",\"password\":\"{EscapeJson(password)}\"}}";

        yield return ApiClient.Post(
            url:       NetworkConfig.LoginUrl,
            jsonBody:  json,
            onSuccess: (responseBody) =>
            {
                LoginResponse data = JsonUtility.FromJson<LoginResponse>(responseBody);

                if (data != null && !string.IsNullOrEmpty(data.token))
                {
                    GameDataManager.Instance.SetLoginData(data.token, data.username, data.characterName);
                    onSuccess?.Invoke();
                }
                else
                {
                    onError?.Invoke("Phản hồi từ server không hợp lệ.");
                }
            },
            onError: (errorBody) =>
            {
                string message = ParseErrorMessage(errorBody);
                onError?.Invoke(message);
            }
        );
    }

    public static IEnumerator Register(
        string username,
        string email,
        string password,
        string characterName,
        Action onSuccess,
        Action<string> onError)
    {
        string charNameClean = string.IsNullOrEmpty(characterName) ? "Warrior" : characterName;
        string json = $"{{" +
            $"\"username\":\"{EscapeJson(username)}\"," +
            $"\"email\":\"{EscapeJson(email)}\"," +
            $"\"password\":\"{EscapeJson(password)}\"," +
            $"\"characterName\":\"{EscapeJson(charNameClean)}\"" +
            $"}}";

        yield return ApiClient.Post(
            url:       NetworkConfig.RegisterUrl,
            jsonBody:  json,
            onSuccess: (_) => { onSuccess?.Invoke(); },
            onError:   (errorBody) =>
            {
                string message = ParseErrorMessage(errorBody);
                onError?.Invoke(message);
            }
        );
    }

    private static string ParseErrorMessage(string errorBody)
    {
        if (string.IsNullOrEmpty(errorBody))
            return "Không kết nối được tới server.";

        try
        {
            ErrorResponse err = JsonUtility.FromJson<ErrorResponse>(errorBody);
            if (err != null && !string.IsNullOrEmpty(err.message))
                return err.message;
        }
        catch { }

        if (errorBody.Contains("Unable to connect") || errorBody.Contains("Cannot connect"))
            return "Không kết nối được tới server. Kiểm tra backend đã chạy chưa?";

        return "Đăng nhập thất bại. Vui lòng thử lại.";
    }

    private static string EscapeJson(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        return input.Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}
