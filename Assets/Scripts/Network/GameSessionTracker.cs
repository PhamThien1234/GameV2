using System.Collections;
using UnityEngine;

public class GameSessionTracker : MonoBehaviour
{
    public static GameSessionTracker Instance { get; private set; }

    private float _sessionStartTime;
    private bool  _sessionStarted = false;
    private bool  _winRecorded    = false;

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
        _sessionStarted   = true;
        _winRecorded      = false;

        StartCoroutine(GameNetworkService.StartSession(
            onSuccess: () => Debug.Log("[GameSessionTracker] Bắt đầu ván — đã ghi lên server."),
            onError:   (err) => Debug.LogWarning("[GameSessionTracker] Không ghi được start-session: " + err)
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

        int durationSeconds = _sessionStarted
            ? Mathf.Max(30, Mathf.FloorToInt(Time.time - _sessionStartTime))
            : 30;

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
        if (!_sessionStarted) return 0;
        return Mathf.FloorToInt(Time.time - _sessionStartTime);
    }
}
