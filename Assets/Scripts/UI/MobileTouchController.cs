using UnityEngine;
using UnityEngine.SceneManagement;

public class MobileTouchController : MonoBehaviour
{
    [Header("Cấu hình Tự động ẩn/hiện")]
    [Tooltip("Nếu tích chọn, UI nút cảm ứng sẽ ẩn đi khi chạy trên PC (Windows/Mac) ngoại trừ khi test trong Unity Editor")]
    public bool hideOnDesktopBuilds = true;

    [Tooltip("Luôn hiển thị trong Gameplay ngay cả khi test trong Unity Editor")]
    public bool forceShowInEditor = true;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void Start()
    {
        UpdateVisibility();
    }

    private void Update()
    {
        UpdateVisibility();
    }

    public void UpdateVisibility()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        
        if (currentScene.Equals("MainMenu", System.StringComparison.OrdinalIgnoreCase))
        {
            SetVisible(false);
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            PlayerController pc = Object.FindFirstObjectByType<PlayerController>();
            if (pc == null)
            {
                SetVisible(false);
                return;
            }
        }

        bool show = true;

#if UNITY_EDITOR
        show = forceShowInEditor;
#else
        if (hideOnDesktopBuilds)
        {
#if UNITY_STANDALONE || UNITY_WEBGL
            show = false;
#elif UNITY_ANDROID || UNITY_IOS
            show = true;
#endif
        }
#endif

        SetVisible(show);
    }

    private void SetVisible(bool visible)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
            canvasGroup.interactable = visible;
            canvasGroup.blocksRaycasts = visible;
        }
    }
}
