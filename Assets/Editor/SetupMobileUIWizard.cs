#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class SetupMobileUIWizard
{
    [MenuItem("Project Saiyan/Tạo UI Nút Bấm Điện Thoại (Mobile UI)")]
    public static void CreateMobileUI()
    {
        // 0. Kiểm tra nếu người chơi đang ở màn hình MainMenu
        var activeScene = EditorSceneManager.GetActiveScene();
        if (activeScene.name.Equals("MainMenu", System.StringComparison.OrdinalIgnoreCase))
        {
            // Tự động xóa MobileTouchUI nếu lỡ tạo lầm trong MainMenu scene
#if UNITY_2023_1_OR_NEWER
            Canvas menuCanvas = Object.FindAnyObjectByType<Canvas>();
#else
            Canvas menuCanvas = Object.FindObjectOfType<Canvas>();
#endif
            if (menuCanvas != null)
            {
                Transform wrongUI = menuCanvas.transform.Find("MobileTouchUI");
                if (wrongUI != null)
                {
                    Object.DestroyImmediate(wrongUI.gameObject);
                    EditorSceneManager.MarkSceneDirty(menuCanvas.gameObject.scene);
                }
            }

            bool openMain = EditorUtility.DisplayDialog(
                "Đang ở MainMenu Scene",
                "Bạn đang ở màn hình Trang Chủ (MainMenu). Nút bấm chơi game cần được cài đặt vào Màn chơi chính ('MainScene').\n\nBạn có muốn tự động chuyển sang 'MainScene' và tạo UI nút bấm tại đó không?",
                "Chuyển sang MainScene & Tạo UI",
                "Hủy"
            );

            if (openMain)
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorSceneManager.OpenScene("Assets/Scenes/MainScene.unity");
                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }
        }

        // 1. Tìm hoặc tạo Canvas trong MainScene
#if UNITY_2023_1_OR_NEWER
        Canvas targetCanvas = Object.FindAnyObjectByType<Canvas>();
#else
        Canvas targetCanvas = Object.FindObjectOfType<Canvas>();
#endif
        GameObject canvasObj;

        if (targetCanvas == null)
        {
            canvasObj = new GameObject("PlayerUICanvas");
            targetCanvas = canvasObj.AddComponent<Canvas>();
            targetCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();
        }
        else
        {
            canvasObj = targetCanvas.gameObject;
            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                scaler.matchWidthOrHeight = 0.5f;
            }
        }

        // Đảm bảo EventSystem tồn tại
#if UNITY_2023_1_OR_NEWER
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
#else
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
#endif
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // 2. Tạo Root Object "MobileTouchUI"
        Transform existingUI = canvasObj.transform.Find("MobileTouchUI");
        if (existingUI != null)
        {
            Object.DestroyImmediate(existingUI.gameObject);
        }

        GameObject mobileUIRoot = new GameObject("MobileTouchUI");
        mobileUIRoot.transform.SetParent(canvasObj.transform, false);
        
        RectTransform rootRect = mobileUIRoot.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        // Gắn MobileTouchController qua Reflection để tránh lỗi compile order
        AddScriptComponent(mobileUIRoot, "MobileTouchController");

        // Lấy Sprite nút mặc định của Unity UI
        Sprite defaultBtnSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        // ----------------------------------------------------
        // 3. CỤM DI CHUYỂN (BOTTOM-LEFT)
        // ----------------------------------------------------
        GameObject leftCluster = new GameObject("LeftMoveCluster");
        leftCluster.transform.SetParent(mobileUIRoot.transform, false);
        RectTransform leftClusterRect = leftCluster.AddComponent<RectTransform>();
        leftClusterRect.anchorMin = new Vector2(0, 0);
        leftClusterRect.anchorMax = new Vector2(0, 0);
        leftClusterRect.pivot = new Vector2(0, 0);
        leftClusterRect.anchoredPosition = new Vector2(80, 80);
        leftClusterRect.sizeDelta = new Vector2(320, 140);

        // Nút Trái (Left) -> Direction = Left (-1)
        CreateMovementButton(
            leftCluster.transform,
            "Btn_MoveLeft",
            "◄",
            new Vector2(0, 0),
            new Vector2(140, 140),
            new Color(0.1f, 0.35f, 0.65f, 0.75f),
            -1,
            defaultBtnSprite
        );

        // Nút Phải (Right) -> Direction = Right (1)
        CreateMovementButton(
            leftCluster.transform,
            "Btn_MoveRight",
            "►",
            new Vector2(160, 0),
            new Vector2(140, 140),
            new Color(0.1f, 0.35f, 0.65f, 0.75f),
            1,
            defaultBtnSprite
        );

        // ----------------------------------------------------
        // 4. CỤM HÀNH ĐỘNG (BOTTOM-RIGHT)
        // ----------------------------------------------------
        GameObject rightCluster = new GameObject("RightActionCluster");
        rightCluster.transform.SetParent(mobileUIRoot.transform, false);
        RectTransform rightClusterRect = rightCluster.AddComponent<RectTransform>();
        rightClusterRect.anchorMin = new Vector2(1, 0);
        rightClusterRect.anchorMax = new Vector2(1, 0);
        rightClusterRect.pivot = new Vector2(1, 0);
        rightClusterRect.anchoredPosition = new Vector2(-80, 80);
        rightClusterRect.sizeDelta = new Vector2(450, 450);

        // Nút Tấn Công (Attack = 0)
        CreateActionButton(
            rightCluster.transform,
            "Btn_Attack",
            "⚔️\nĐÁNH",
            new Vector2(-75, 75),
            new Vector2(150, 150),
            new Color(0.85f, 0.2f, 0.2f, 0.85f),
            0,
            defaultBtnSprite,
            32
        );

        // Nút Nhảy (Jump = 1)
        CreateActionButton(
            rightCluster.transform,
            "Btn_Jump",
            "▲\nNHẢY",
            new Vector2(-235, 60),
            new Vector2(125, 125),
            new Color(0.15f, 0.65f, 0.85f, 0.85f),
            1,
            defaultBtnSprite,
            26
        );

        // Nút Skill 1 - Hồi Máu (Skill1_Heal = 2)
        CreateActionButton(
            rightCluster.transform,
            "Btn_Skill1_Heal",
            "💚\nHỒI MÁU",
            new Vector2(-100, 235),
            new Vector2(115, 115),
            new Color(0.2f, 0.75f, 0.35f, 0.85f),
            2,
            defaultBtnSprite,
            22
        );

        // Nút Skill 2 - Sát Thương (Skill2_Damage = 3)
        CreateActionButton(
            rightCluster.transform,
            "Btn_Skill2_Damage",
            "🔥\nNỘ",
            new Vector2(-235, 205),
            new Vector2(115, 115),
            new Color(0.95f, 0.5f, 0.1f, 0.85f),
            3,
            defaultBtnSprite,
            22
        );

        // Lưu cảnh hiện tại
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        EditorUtility.DisplayDialog(
            "Thành Công!",
            "Đã tự động tạo Canvas Nút Bấm Điện Thoại (Mobile UI) trong 'MainScene' thành công!\n\n" +
            "• Cụm di chuyển Trái/Phải (Bottom-Left) với cơ chế nhấn Walk, giữ >0.5s Run.\n" +
            "• Cụm hành động Đánh, Nhảy, Hồi Máu, Skill Nộ (Bottom-Right).\n\n" +
            "Bạn có thể chạy thử trong Play Mode ngay lập tức!",
            "Tuyệt vời"
        );
    }

    private static void CreateMovementButton(
        Transform parent,
        string name,
        string labelText,
        Vector2 pos,
        Vector2 size,
        Color color,
        int dirValue,
        Sprite bgSprite
    )
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(0, 0);
        rect.pivot = new Vector2(0, 0);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        img.sprite = bgSprite;
        img.type = Image.Type.Sliced;
        img.color = color;

        Component moveScript = AddScriptComponent(btnObj, "MobileMovementButton");
        if (moveScript != null)
        {
            var dirField = moveScript.GetType().GetField("moveDirection");
            if (dirField != null)
            {
                dirField.SetValue(moveScript, System.Enum.ToObject(dirField.FieldType, dirValue));
            }
            var durationField = moveScript.GetType().GetField("runHoldDuration");
            if (durationField != null)
            {
                durationField.SetValue(moveScript, 0.5f);
            }
        }

        CreateButtonLabel(btnObj.transform, labelText, 46);
    }

    private static void CreateActionButton(
        Transform parent,
        string name,
        string labelText,
        Vector2 pos,
        Vector2 size,
        Color color,
        int actionTypeValue,
        Sprite bgSprite,
        int fontSize
    )
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        img.sprite = bgSprite;
        img.type = Image.Type.Sliced;
        img.color = color;

        Component actionScript = AddScriptComponent(btnObj, "MobileActionButton");
        if (actionScript != null)
        {
            var typeField = actionScript.GetType().GetField("actionType");
            if (typeField != null)
            {
                typeField.SetValue(actionScript, System.Enum.ToObject(typeField.FieldType, actionTypeValue));
            }
        }

        CreateButtonLabel(btnObj.transform, labelText, fontSize);
    }

    private static Component AddScriptComponent(GameObject obj, string className)
    {
        System.Type type = System.Type.GetType(className);
        if (type == null)
        {
            type = System.Type.GetType($"{className}, Assembly-CSharp");
        }
        if (type == null)
        {
            foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                type = asm.GetType(className);
                if (type != null) break;
            }
        }

        if (type != null)
        {
            return obj.AddComponent(type);
        }
        else
        {
            Debug.LogWarning($"Chưa tìm thấy Component '{className}'. Tệp script sẽ tự động gán khi Unity biên dịch xong.");
            return null;
        }
    }

    private static void CreateButtonLabel(Transform parent, string text, int fontSize)
    {
        GameObject labelObj = new GameObject("Text");
        labelObj.transform.SetParent(parent, false);

        RectTransform rect = labelObj.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text txt = labelObj.AddComponent<Text>();
        txt.text = text;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.fontSize = fontSize;
        txt.color = Color.white;
        txt.fontStyle = FontStyle.Bold;

        // Load Arial hoặc Legacy Runtime Font
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font != null) txt.font = font;

        Outline outline = labelObj.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.8f);
        outline.effectDistance = new Vector2(2, -2);
    }
}
#endif
