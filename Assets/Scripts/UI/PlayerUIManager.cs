using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerUIManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Thanh máu (Image kiểu Fill)")]
    public Image hpBarFill;
    [Tooltip("Thanh mana (Image kiểu Fill)")]
    public Image manaBarFill;

    [Header("Defeat UI References (Canvas UI)")]
    [Tooltip("Panel UI Thua trận trên Canvas (nếu dùng Canvas UI)")]
    public GameObject defeatPanel;
    [Tooltip("UI Image hiển thị ảnh Defeat trên Canvas")]
    public Image defeatImage;
    [Tooltip("Ảnh Sprite tùy chỉnh cho Canvas UI (Kéo thả tệp Sprite PNG/JPG vào đây)")]
    public Sprite customDefeatSprite;

    [Header("Defeat UI References (OnGUI / Nạp ảnh trực tiếp)")]
    [Tooltip("Ảnh Defeat tùy chỉnh (Kéo thả tệp ảnh Texture2D từ bên ngoài vào đây)")]
    public Texture2D defeatTexture;

    [Header("Victory UI References (Canvas UI)")]
    [Tooltip("Panel UI Chiến thắng trên Canvas (nếu dùng Canvas UI)")]
    public GameObject victoryPanel;
    [Tooltip("UI Image hiển thị ảnh Victory trên Canvas")]
    public Image victoryImage;
    [Tooltip("Ảnh Sprite tùy chỉnh cho Victory Canvas UI")]
    public Sprite customVictorySprite;

    [Header("Victory UI References (OnGUI / Nạp ảnh trực tiếp)")]
    [Tooltip("Ảnh Victory tùy chỉnh (Kéo thả tệp ảnh Texture2D từ bên ngoài vào đây)")]
    public Texture2D victoryTexture;
    [Tooltip("Thời gian chờ trước khi hiện Victory UI sau khi diệt Boss (giây)")]
    public float victoryDelay = 1.0f;

    [Header("Scene Navigation Settings")]
    [Tooltip("Tên scene Main Menu để chuyển về")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Player Reference")]
    public PlayerStats playerStats;

    private bool isDefeatShown = false;
    private bool isVictoryShown = false;
    private float defeatTimer = 0f;
    private GUIStyle titleStyle;
    private GUIStyle victoryTitleStyle;
    private GUIStyle subtitleStyle;

    private void Start()
    {
        if (defeatPanel != null)
        {
            defeatPanel.SetActive(false);
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        if (defeatImage != null && customDefeatSprite != null)
        {
            defeatImage.sprite = customDefeatSprite;
        }

        if (victoryImage != null && customVictorySprite != null)
        {
            victoryImage.sprite = customVictorySprite;
        }

        if (playerStats == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerStats = player.GetComponent<PlayerStats>();
            }
        }

        if (playerStats != null)
        {
            playerStats.OnHPChanged.AddListener(UpdateHPBar);
            playerStats.OnManaChanged.AddListener(UpdateManaBar);
            playerStats.OnPlayerDefeat.AddListener(ShowDefeatUI);

            UpdateHPBar(playerStats.currentHP, playerStats.maxHP);
            UpdateManaBar(playerStats.currentMana, playerStats.maxMana);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy PlayerStats cho UI!");
        }

#if UNITY_2023_1_OR_NEWER
        BossController boss = FindAnyObjectByType<BossController>();
#else
        BossController boss = FindObjectOfType<BossController>();
#endif
        if (boss != null)
        {
            boss.OnBossDeath.AddListener(ShowVictoryUI);
        }
    }

    private void Update()
    {
        if (isDefeatShown || isVictoryShown)
        {
            defeatTimer += Time.unscaledDeltaTime;

            if (defeatTimer < 0.2f) return;

            bool inputDetected = false;

            try
            {
                if (UnityEngine.InputSystem.Pointer.current != null && UnityEngine.InputSystem.Pointer.current.press.wasPressedThisFrame)
                {
                    inputDetected = true;
                }
                else if (UnityEngine.InputSystem.Touchscreen.current != null && UnityEngine.InputSystem.Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
                {
                    inputDetected = true;
                }
                else if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.anyKey.wasPressedThisFrame)
                {
                    inputDetected = true;
                }
            }
            catch { }

            try
            {
                if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
                {
                    inputDetected = true;
                }
            }
            catch { }

            if (inputDetected)
            {
                ReturnToMainMenu();
            }
        }
    }

    private void OnDestroy()
    {
        if (playerStats != null)
        {
            playerStats.OnHPChanged.RemoveListener(UpdateHPBar);
            playerStats.OnManaChanged.RemoveListener(UpdateManaBar);
            playerStats.OnPlayerDefeat.RemoveListener(ShowDefeatUI);
        }

#if UNITY_2023_1_OR_NEWER
        BossController bossObj = FindAnyObjectByType<BossController>();
#else
        BossController bossObj = FindObjectOfType<BossController>();
#endif
        if (bossObj != null)
        {
            bossObj.OnBossDeath.RemoveListener(ShowVictoryUI);
        }
    }

    public void UpdateHPBar(int currentHP, int maxHP)
    {
        if (hpBarFill != null)
        {
            hpBarFill.fillAmount = (float)currentHP / maxHP;
        }
    }

    public void UpdateManaBar(int currentMana, int maxMana)
    {
        if (manaBarFill != null)
        {
            manaBarFill.fillAmount = (float)currentMana / maxMana;
        }
    }

    public void ShowDefeatUI()
    {
        isDefeatShown = true;
        defeatTimer = 0f;

        if (defeatPanel != null)
        {
            defeatPanel.SetActive(true);
        }
    }

    public void ShowVictoryUI()
    {
        StartCoroutine(ShowVictoryRoutine(victoryDelay));
    }

    private IEnumerator ShowVictoryRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        isVictoryShown = true;
        defeatTimer = 0f;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    public void ReturnToMainMenu()
    {
        Debug.Log("Chuyển về Main Menu: " + mainMenuSceneName);
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnGUI()
    {
        if (isDefeatShown || isVictoryShown)
        {
            if (GUI.Button(new Rect(0, 0, Screen.width, Screen.height), GUIContent.none, GUIStyle.none))
            {
                if (defeatTimer >= 0.2f)
                {
                    ReturnToMainMenu();
                    return;
                }
            }

            if (isDefeatShown && defeatPanel == null)
            {
                GUI.color = new Color(0f, 0f, 0f, 0.8f);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;

                if (defeatTexture != null)
                {
                    float imgWidth = Mathf.Min(Screen.width * 0.7f, defeatTexture.width * 2f);
                    float imgHeight = imgWidth * ((float)defeatTexture.height / defeatTexture.width);
                    float imgX = (Screen.width - imgWidth) / 2f;
                    float imgY = (Screen.height - imgHeight) * 0.4f;

                    GUI.DrawTexture(new Rect(imgX, imgY, imgWidth, imgHeight), defeatTexture, ScaleMode.ScaleToFit);
                }
                else
                {
                    if (titleStyle == null)
                    {
                        titleStyle = new GUIStyle(GUI.skin.label)
                        {
                            fontSize = Mathf.RoundToInt(Screen.height * 0.12f),
                            fontStyle = FontStyle.Bold,
                            alignment = TextAnchor.MiddleCenter
                        };
                        titleStyle.normal.textColor = new Color(0.9f, 0.15f, 0.15f, 1f);
                    }

                    float titleHeight = Screen.height * 0.2f;
                    float titleY = (Screen.height - titleHeight) * 0.4f;
                    GUI.Label(new Rect(0, titleY, Screen.width, titleHeight), "DEFEAT", titleStyle);
                }

                DrawContinueSubtitle();
            }
            else if (isVictoryShown && victoryPanel == null)
            {
                GUI.color = new Color(0f, 0f, 0f, 0.8f);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;

                if (victoryTexture != null)
                {
                    float imgWidth = Mathf.Min(Screen.width * 0.7f, victoryTexture.width * 2f);
                    float imgHeight = imgWidth * ((float)victoryTexture.height / victoryTexture.width);
                    float imgX = (Screen.width - imgWidth) / 2f;
                    float imgY = (Screen.height - imgHeight) * 0.4f;

                    GUI.DrawTexture(new Rect(imgX, imgY, imgWidth, imgHeight), victoryTexture, ScaleMode.ScaleToFit);
                }
                else
                {
                    if (victoryTitleStyle == null)
                    {
                        victoryTitleStyle = new GUIStyle(GUI.skin.label)
                        {
                            fontSize = Mathf.RoundToInt(Screen.height * 0.12f),
                            fontStyle = FontStyle.Bold,
                            alignment = TextAnchor.MiddleCenter
                        };
                        victoryTitleStyle.normal.textColor = new Color(1f, 0.84f, 0f, 1f);
                    }

                    float titleHeight = Screen.height * 0.2f;
                    float titleY = (Screen.height - titleHeight) * 0.4f;
                    GUI.Label(new Rect(0, titleY, Screen.width, titleHeight), "VICTORY", victoryTitleStyle);
                }

                DrawContinueSubtitle();
            }
        }
    }

    private void DrawContinueSubtitle()
    {
        if (subtitleStyle == null)
        {
            subtitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.RoundToInt(Screen.height * 0.045f),
                fontStyle = FontStyle.Italic,
                alignment = TextAnchor.MiddleCenter
            };
        }

        float subY = Screen.height * 0.88f;
        float alpha = 0.4f + Mathf.PingPong(Time.unscaledTime * 2.5f, 0.6f);
        Color subColor = new Color(1f, 0.9f, 0.2f, alpha);
        subtitleStyle.normal.textColor = subColor;

        GUI.Label(new Rect(0, subY, Screen.width, Screen.height * 0.08f), "Nhấn màn hình để tiếp tục", subtitleStyle);
    }
}
