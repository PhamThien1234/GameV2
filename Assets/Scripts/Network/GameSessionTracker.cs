using System.Collections;
using UnityEngine;

public class GameSessionTracker : MonoBehaviour
{
    public static GameSessionTracker Instance { get; private set; }

    private float _sessionStartTime;
    private bool  _sessionStarted = false;
    private bool  _winRecorded    = false;

    private int _previousDurationSeconds = 0;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    private void Start()
    {
        _sessionStartTime = Time.time;
        _sessionStarted = true;
        _winRecorded = false;

        _previousDurationSeconds = 0;

        // Kiểm tra Continue Game
        if (GameSaveManager.Instance != null &&
            GameSaveManager.Instance.IsRestoringGame)
        {
            PlayerProgressData data =
                GameSaveManager.Instance.LoadedProgress;

            _previousDurationSeconds =
                Mathf.Max(0, data.sessionDurationSeconds);

            Debug.Log(
                "[GameSessionTracker] Tiếp tục ván cũ. "
                + "Thời gian đã chơi: "
                + _previousDurationSeconds + "s"
            );

            // Không tăng playCount
            return;
        }

        // Chỉ gọi API khi bắt đầu ván mới
        StartCoroutine(GameNetworkService.StartSession(
            onSuccess: () =>
            {
                Debug.Log(
                    "[GameSessionTracker] Bắt đầu ván mới."
                );
            },

            onError: (err) =>
            {
                Debug.LogWarning(
                    "[GameSessionTracker] Start session lỗi: " + err
                );
            }
        ));
    }


    public void RecordVictory()
    {
        if (_winRecorded)
        {
            Debug.LogWarning("[GameSessionTracker] Chiến thắng đã được ghi rồi, bỏ qua.");
            return;
        }

        _winRecorded = true;

        int durationSeconds = Mathf.Max(30,GetCurrentSessionSeconds());

        Debug.Log($"[GameSessionTracker] Boss đã chết! Thời gian ván: {durationSeconds}s. Gửi lên server...");

        StartCoroutine(GameNetworkService.RecordWin(
            sessionDurationSeconds: durationSeconds,
            onSuccess: (isNewRecord, winCount) =>
            {
                if (isNewRecord)
                    Debug.Log($"[GameSessionTracker] 🏆 KỶ LỤC MỚI! Thắng #{winCount}");
                else
                    Debug.Log($"[GameSessionTracker] ✅ Thắng #{winCount} được ghi nhận.");
            },
            onError: (err) =>
            {
                Debug.LogWarning("[GameSessionTracker] Không ghi được chiến thắng lên server: " + err);
            }
        ));
    }


    public int GetCurrentSessionSeconds()
    {
        if (!_sessionStarted)
            return _previousDurationSeconds;

        int currentDuration = Mathf.FloorToInt(
            Time.time - _sessionStartTime
        );

        return _previousDurationSeconds + currentDuration;
    }

}
