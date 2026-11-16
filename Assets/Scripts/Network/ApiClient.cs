using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Wrapper UnityWebRequest với manual timeout và try-catch toàn bộ.
/// Ngăn coroutine bị kill âm thầm trên Android khi HTTP bị chặn.
/// </summary>
public static class ApiClient
{
    // ===== POST (không cần token) =====
    public static IEnumerator Post(
        string url, string jsonBody,
        Action<string> onSuccess, Action<string> onError)
    {
        yield return SendRequest("POST", url, jsonBody, null, onSuccess, onError);
    }

    // ===== POST với JWT =====
    public static IEnumerator PostAuthenticated(
        string url, string jsonBody, string jwtToken,
        Action<string> onSuccess, Action<string> onError)
    {
        yield return SendRequest("POST", url, jsonBody, jwtToken, onSuccess, onError);
    }

    // ===== GET với JWT =====
    public static IEnumerator GetAuthenticated(
        string url, string jwtToken,
        Action<string> onSuccess, Action<string> onError)
    {
        yield return SendRequest("GET", url, null, jwtToken, onSuccess, onError);
    }

    // ===== PRIVATE: Gửi request =====
    private static IEnumerator SendRequest(
        string method, string url, string jsonBody, string jwtToken,
        Action<string> onSuccess, Action<string> onError)
    {
        Debug.Log($"[ApiClient] Bắt đầu {method} → {url}");

        UnityWebRequest request = null;

        // --- Tạo request (có thể throw exception trên Android nếu HTTP bị chặn) ---
        bool createFailed = false;
        string createError = null;
        try
        {
            if (method == "POST")
            {
                byte[] bodyBytes = jsonBody != null
                    ? Encoding.UTF8.GetBytes(jsonBody)
                    : new byte[0];

                request = new UnityWebRequest(url, "POST");
                request.uploadHandler   = new UploadHandlerRaw(bodyBytes);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
            }
            else
            {
                request = UnityWebRequest.Get(url);
            }

            if (!string.IsNullOrEmpty(jwtToken))
                request.SetRequestHeader("Authorization", $"Bearer {jwtToken}");
        }
        catch (Exception e)
        {
            createFailed = true;
            createError  = e.Message;
            Debug.LogError($"[ApiClient] ❌ Không tạo được request: {e}");
        }

        if (createFailed)
        {
            onError?.Invoke($"{{\"message\":\"Lỗi tạo kết nối: {createError}\"}}");
            yield break;
        }

        // --- Gửi request và chờ với manual timeout ---
        UnityWebRequestAsyncOperation operation = null;
        bool sendFailed = false;
        string sendError = null;
        try
        {
            operation = request.SendWebRequest();
        }
        catch (Exception e)
        {
            sendFailed = true;
            sendError  = e.Message;
            Debug.LogError($"[ApiClient] ❌ Không gửi được request: {e}");
        }

        if (sendFailed)
        {
            request.Dispose();
            onError?.Invoke($"{{\"message\":\"HTTP bị chặn. Kiểm tra AndroidManifest usesCleartextTraffic: {sendError}\"}}");
            yield break;
        }

        // --- Vòng chờ manual timeout (frame-based) ---
        float startTime = Time.realtimeSinceStartup;
        float timeoutSec = NetworkConfig.RequestTimeoutSeconds;
        float lastLogTime = 0f;

        while (!operation.isDone)
        {
            float elapsed = Time.realtimeSinceStartup - startTime;

            // Log tiến độ mỗi 3 giây để debug
            if (elapsed - lastLogTime >= 3f)
            {
                lastLogTime = elapsed;
                Debug.Log($"[ApiClient] ⏳ Đang chờ... {elapsed:F0}s / {timeoutSec}s");
            }

            if (elapsed >= timeoutSec)
            {
                Debug.LogWarning($"[ApiClient] ⏱️ TIMEOUT sau {timeoutSec}s");
                try { request.Abort(); } catch { /* ignore */ }
                request.Dispose();
                onError?.Invoke("{\"message\":\"Server không phản hồi. Kiểm tra: backend có đang chạy? Điện thoại và máy tính cùng WiFi?\"}");
                yield break;
            }

            yield return null;
        }

        // --- Xử lý kết quả ---
        try
        {
            if (request.result == UnityWebRequest.Result.Success)
            {
                string responseBody = request.downloadHandler.text;
                Debug.Log($"[ApiClient] ✅ {request.responseCode} ← {responseBody}");
                onSuccess?.Invoke(responseBody);
            }
            else
            {
                string errorBody = request.downloadHandler?.text;
                if (string.IsNullOrEmpty(errorBody)) errorBody = request.error;
                Debug.LogWarning($"[ApiClient] ❌ code={request.responseCode} result={request.result} err={errorBody}");
                onError?.Invoke(errorBody ?? "Lỗi không xác định.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[ApiClient] Exception khi xử lý response: {e}");
            onError?.Invoke($"{{\"message\":\"Lỗi xử lý phản hồi: {e.Message}\"}}");
        }
        finally
        {
            request.Dispose();
        }
    }
}
