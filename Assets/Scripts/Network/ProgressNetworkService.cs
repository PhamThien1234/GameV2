
using System;
using System.Collections;
using UnityEngine;

public static class ProgressNetworkService
{
    [Serializable]
    private class ProgressExistsResponse
    {
        public bool hasProgress;
    }

    // ===== LƯU TIẾN TRÌNH =====

    public static IEnumerator SaveProgress(
        PlayerProgressData data,
        Action<PlayerProgressData> onSuccess = null,
        Action<string> onError = null)
    {
        if (!EnsureLoggedIn(onError))
            yield break;

        if (data == null)
        {
            onError?.Invoke("Dữ liệu tiến trình rỗng.");
            yield break;
        }

        string json = JsonUtility.ToJson(data);

        yield return ApiClient.PostAuthenticated(
            url: NetworkConfig.SaveProgressUrl,
            jsonBody: json,
            jwtToken: GameDataManager.Instance.Token,

            onSuccess: (responseBody) =>
            {
                PlayerProgressData result =
                    JsonUtility.FromJson<PlayerProgressData>(
                        responseBody
                    );

                if (result == null)
                {
                    onError?.Invoke("Phản hồi lưu game không hợp lệ.");
                    return;
                }

                Debug.Log(
                    "[ProgressNetworkService] Lưu tiến trình thành công."
                );

                onSuccess?.Invoke(result);
            },

            onError: (err) =>
            {
                Debug.LogWarning(
                    "[ProgressNetworkService] Lưu thất bại: " + err
                );

                onError?.Invoke(err);
            }
        );
    }

    // ===== TẢI TIẾN TRÌNH =====

    public static IEnumerator LoadProgress(
        Action<PlayerProgressData> onSuccess = null,
        Action<string> onError = null)
    {
        if (!EnsureLoggedIn(onError))
            yield break;

        yield return ApiClient.GetAuthenticated(
            url: NetworkConfig.LoadProgressUrl,
            jwtToken: GameDataManager.Instance.Token,

            onSuccess: (responseBody) =>
            {
                PlayerProgressData data =
                    JsonUtility.FromJson<PlayerProgressData>(
                        responseBody
                    );

                if (data == null)
                {
                    onError?.Invoke("Dữ liệu tiến trình không hợp lệ.");
                    return;
                }

                Debug.Log(
                    "[ProgressNetworkService] Tải tiến trình thành công."
                );

                onSuccess?.Invoke(data);
            },

            onError: (err) =>
            {
                Debug.LogWarning(
                    "[ProgressNetworkService] Tải thất bại: " + err
                );

                onError?.Invoke(err);
            }
        );
    }

    // ===== KIỂM TRA BẢN LƯU =====

    public static IEnumerator CheckProgress(
        Action<bool> onSuccess = null,
        Action<string> onError = null)
    {
        if (!EnsureLoggedIn(onError))
            yield break;

        yield return ApiClient.GetAuthenticated(
            url: NetworkConfig.ExistsProgressUrl,
            jwtToken: GameDataManager.Instance.Token,

            onSuccess: (responseBody) =>
            {
                ProgressExistsResponse result =
                    JsonUtility.FromJson<ProgressExistsResponse>(
                        responseBody
                    );

                if (result == null)
                {
                    onError?.Invoke("Phản hồi không hợp lệ.");
                    return;
                }

                Debug.Log(
                    "[ProgressNetworkService] Có bản lưu: "
                    + result.hasProgress
                );

                onSuccess?.Invoke(result.hasProgress);
            },

            onError: (err) =>
            {
                Debug.LogWarning(
                    "[ProgressNetworkService] Kiểm tra thất bại: " + err
                );

                onError?.Invoke(err);
            }
        );
    }

    // ===== XÓA TIẾN TRÌNH =====

    public static IEnumerator ClearProgress(
        Action onSuccess = null,
        Action<string> onError = null)
    {
        if (!EnsureLoggedIn(onError))
            yield break;

        yield return ApiClient.PostAuthenticated(
            url: NetworkConfig.ClearProgressUrl,
            jsonBody: "{}",
            jwtToken: GameDataManager.Instance.Token,

            onSuccess: (responseBody) =>
            {
                Debug.Log(
                    "[ProgressNetworkService] Đã xóa tiến trình."
                );

                onSuccess?.Invoke();
            },

            onError: (err) =>
            {
                Debug.LogWarning(
                    "[ProgressNetworkService] Xóa thất bại: " + err
                );

                onError?.Invoke(err);
            }
        );
    }

    // ===== KIỂM TRA ĐĂNG NHẬP =====

    private static bool EnsureLoggedIn(
        Action<string> onError)
    {
        if (GameDataManager.Instance == null
            || !GameDataManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning(
                "[ProgressNetworkService] Chưa đăng nhập."
            );

            onError?.Invoke("Chưa đăng nhập.");

            return false;
        }

        return true;
    }
}
