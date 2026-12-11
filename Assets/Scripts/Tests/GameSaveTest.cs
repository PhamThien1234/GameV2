
using UnityEngine;

public class GameSaveTest : MonoBehaviour
{
    [SerializeField]
    private PlayerStats playerStats;

    [ContextMenu("Test Save Game")]
    public void TestSaveGame()
    {
        if (GameSaveManager.Instance == null)
        {
            Debug.LogError("Không tìm thấy GameSaveManager.");
            return;
        }

        if (playerStats == null)
        {
            Debug.LogError("Chưa gán PlayerStats.");
            return;
        }

        GameSaveManager.Instance.StartCoroutine(
            GameSaveManager.Instance.SaveGame(
                playerStats,

                onSuccess: () =>
                {
                    Debug.Log("[TEST] Save Game thành công.");
                },

                onError: (err) =>
                {
                    Debug.LogError("[TEST] " + err);
                }
            )
        );
    }

    [ContextMenu("Test Load Game")]
    public void TestLoadGame()
    {
        if (GameSaveManager.Instance == null)
        {
            Debug.LogError("Không tìm thấy GameSaveManager.");
            return;
        }

        GameSaveManager.Instance.StartCoroutine(
            GameSaveManager.Instance.LoadGame(
                onSuccess: () =>
                {
                    Debug.Log("[TEST] Đã tải lại game.");
                },

                onError: (err) =>
                {
                    Debug.LogError("[TEST] " + err);
                }
            )
        );
    }
}
