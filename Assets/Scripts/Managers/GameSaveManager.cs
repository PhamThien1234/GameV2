
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSaveManager : MonoBehaviour
{
    public static GameSaveManager Instance { get; private set; }

    public PlayerProgressData LoadedProgress { get; private set; }

    public bool IsSaving { get; private set; }

    public bool IsLoading { get; private set; }

    public bool IsRestoringGame => LoadedProgress != null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    // ===== LƯU GAME =====

    public IEnumerator SaveGame(
        PlayerStats player,
        Action onSuccess = null,
        Action<string> onError = null)
    {
        if (IsSaving || IsLoading)
        {
            onError?.Invoke("Đang xử lý tiến trình.");
            yield break;
        }

        if (player == null)
        {
            onError?.Invoke("Không tìm thấy nhân vật.");
            yield break;
        }

        if (player.IsDead || player.currentHP <= 0)
        {
            onError?.Invoke("Không thể lưu khi nhân vật đã chết.");
            yield break;
        }

        if (GameSessionTracker.Instance == null)
        {
            onError?.Invoke("Không tìm thấy GameSessionTracker.");
            yield break;
        }

        PlayerProgressData data = player.CaptureProgress();

        data.sessionDurationSeconds =
            GameSessionTracker.Instance.GetCurrentSessionSeconds();

        IsSaving = true;

        try
        {
            yield return ProgressNetworkService.SaveProgress(
                data,

                onSuccess: (result) =>
                {
                    Debug.Log(
                        "[GameSaveManager] Đã lưu Scene: "
                        + result.sceneName
                    );

                    onSuccess?.Invoke();
                },

                onError: (err) =>
                {
                    onError?.Invoke(err);
                }
            );
        }
        finally
        {
            IsSaving = false;
        }
    }

    // ===== TẢI GAME =====

    public IEnumerator LoadGame(
        Action onSuccess = null,
        Action<string> onError = null)
    {
        if (IsSaving || IsLoading)
        {
            onError?.Invoke("Đang xử lý tiến trình.");
            yield break;
        }

        IsLoading = true;
        LoadedProgress = null;

        try
        {
            yield return ProgressNetworkService.LoadProgress(
                onSuccess: (data) =>
                {
                    LoadedProgress = data;
                },

                onError: (err) =>
                {
                    onError?.Invoke(err);
                }
            );

            if (LoadedProgress == null)
                yield break;

            string sceneName = LoadedProgress.sceneName;

            if (string.IsNullOrEmpty(sceneName) ||
                !Application.CanStreamedLevelBeLoaded(sceneName))
            {
                LoadedProgress = null;

                onError?.Invoke(
                    "Scene chưa tồn tại hoặc chưa được thêm vào Build: "
                    + sceneName
                );

                yield break;
            }

            Debug.Log(
                "[GameSaveManager] Đang tải Scene: " + sceneName
            );

            yield return SceneManager.LoadSceneAsync(sceneName);

            // Đợi các script trong Scene khởi tạo.
            yield return null;

            LoadedProgress = null;

            onSuccess?.Invoke();
        }
        finally
        {
            IsLoading = false;
        }
    }

    // ===== XÓA DỮ LIỆU TẠM =====

    public void ClearLoadedProgress()
    {
        LoadedProgress = null;
    }
}
