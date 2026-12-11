
using UnityEngine;

public class ProgressApiTest : MonoBehaviour
{
    [ContextMenu("Test 1 - Check Progress")]
    public void TestCheckProgress()
    {
        StartCoroutine(
            ProgressNetworkService.CheckProgress(
                onSuccess: (exists) =>
                {
                    Debug.Log("[TEST] Has progress: " + exists);
                },

                onError: (err) =>
                {
                    Debug.LogError("[TEST] Error: " + err);
                }
            )
        );
    }

    [ContextMenu("Test 2 - Save Progress")]
    public void TestSaveProgress()
    {
        PlayerProgressData data = new PlayerProgressData
        {
            sceneName = "MainScene",

            positionX = 25.5f,
            positionY = 3.2f,
            positionZ = 0f,

            currentHP = 80,
            currentMana = 35,

            level = 2,
            currentEXP = 50,

            deathCount = 1,

            sessionDurationSeconds = 120
        };

        StartCoroutine(
            ProgressNetworkService.SaveProgress(
                data,

                onSuccess: (result) =>
                {
                    Debug.Log(
                        "[TEST] Save success: "
                        + JsonUtility.ToJson(result)
                    );
                },

                onError: (err) =>
                {
                    Debug.LogError("[TEST] Error: " + err);
                }
            )
        );
    }

    [ContextMenu("Test 3 - Load Progress")]
    public void TestLoadProgress()
    {
        StartCoroutine(
            ProgressNetworkService.LoadProgress(
                onSuccess: (data) =>
                {
                    Debug.Log("[TEST] Load success");

                    Debug.Log("Scene: " + data.sceneName);

                    Debug.Log(
                        "Position: "
                        + data.positionX + ", "
                        + data.positionY + ", "
                        + data.positionZ
                    );

                    Debug.Log("HP: " + data.currentHP);
                    Debug.Log("Mana: " + data.currentMana);
                    Debug.Log("Level: " + data.level);
                    Debug.Log("EXP: " + data.currentEXP);
                    Debug.Log("Death count: " + data.deathCount);

                    Debug.Log(
                        "Duration: "
                        + data.sessionDurationSeconds
                    );
                },

                onError: (err) =>
                {
                    Debug.LogError("[TEST] Error: " + err);
                }
            )
        );
    }

    [ContextMenu("Test 4 - Clear Progress")]
    public void TestClearProgress()
    {
        StartCoroutine(
            ProgressNetworkService.ClearProgress(
                onSuccess: () =>
                {
                    Debug.Log("[TEST] Clear success");
                },

                onError: (err) =>
                {
                    Debug.LogError("[TEST] Error: " + err);
                }
            )
        );
    }
}
