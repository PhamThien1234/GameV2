#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;

public class SetupPlayerWizard
{
    [MenuItem("Project Saiyan/Tự động cài đặt Player")]
    public static void SetupPlayer()
    {
        GameObject player = Selection.activeGameObject;
        
        if (player == null)
        {
            EditorUtility.DisplayDialog("Lỗi", "Vui lòng click chọn nhân vật trong cửa sổ Hierarchy trước khi chạy công cụ này!", "Đã hiểu");
            return;
        }

        player.name = "Player";
        player.tag = "Player";

        // Vật lý
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null) rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CapsuleCollider2D col = player.GetComponent<CapsuleCollider2D>();
        if (col == null) col = player.AddComponent<CapsuleCollider2D>();

        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            Vector2 spriteSize = sr.sprite.bounds.size;
            Vector2 spriteCenter = sr.sprite.bounds.center;
            col.size = new Vector2(spriteSize.x * 0.6f, spriteSize.y);
            col.offset = spriteCenter;
        }

        // Animation
        Animator anim = player.GetComponent<Animator>();
        if (anim == null) anim = player.AddComponent<Animator>();
        
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/PlayerController.controller");
        if (controller != null)
        {
            anim.runtimeAnimatorController = controller;
            SetupAnimatorParameters(controller);
        }

        // Input
        PlayerInput playerInput = player.GetComponent<PlayerInput>();
        if (playerInput == null) playerInput = player.AddComponent<PlayerInput>();
        
        InputActionAsset inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        if (inputAsset != null)
        {
            SetupInputActions(inputAsset);
            playerInput.actions = inputAsset;
            playerInput.notificationBehavior = PlayerNotifications.SendMessages;
        }

        // Scripts Di chuyển
        PlayerController controllerScript = player.GetComponent<PlayerController>();
        if (controllerScript == null) controllerScript = player.AddComponent<PlayerController>();

        Transform groundCheck = player.transform.Find("GroundCheck");
        if (groundCheck == null)
        {
            GameObject gcObj = new GameObject("GroundCheck");
            gcObj.transform.SetParent(player.transform);
            groundCheck = gcObj.transform;
        }
        
        if (sr != null && sr.sprite != null)
        {
            float bottomY = sr.sprite.bounds.center.y - sr.sprite.bounds.extents.y;
            groundCheck.localPosition = new Vector3(sr.sprite.bounds.center.x, bottomY, 0);
        }
        
        controllerScript.groundCheck = groundCheck;

        int groundLayerIndex = LayerMask.NameToLayer("Ground");
        if (groundLayerIndex != -1)
        {
            controllerScript.groundLayer = 1 << groundLayerIndex;
        }

        // ----------------------------------------------------
        // TỰ ĐỘNG CÀI ĐẶT CHIẾN ĐẤU (COMBAT) & CHỈ SỐ (STATS)
        // ----------------------------------------------------
        
        PlayerStats statsScript = player.GetComponent<PlayerStats>();
        if (statsScript == null) statsScript = player.AddComponent<PlayerStats>();

        PlayerCombat combatScript = player.GetComponent<PlayerCombat>();
        if (combatScript == null) combatScript = player.AddComponent<PlayerCombat>();

        Transform attackPoint = player.transform.Find("AttackPoint");
        if (attackPoint == null)
        {
            GameObject apObj = new GameObject("AttackPoint");
            apObj.transform.SetParent(player.transform);
            
            // Căn chỉnh AttackPoint nằm ở tay/phía trước nhân vật
            float forwardX = (sr != null && sr.sprite != null) ? sr.sprite.bounds.extents.x : 0.5f;
            apObj.transform.localPosition = new Vector3(forwardX + 0.3f, 0, 0); // Đưa ra trước 0.3 đơn vị
            attackPoint = apObj.transform;
        }
        combatScript.attackPoint = attackPoint;

        EditorUtility.SetDirty(player);
        EditorUtility.DisplayDialog("Tuyệt vời!", "Đã TỰ ĐỘNG GẮN TẤT CẢ: Di Chuyển, Chỉ Số (Stats), Combo Chiến Đấu (Combat) và cài phím đánh (J) cho bạn!", "OK");
    }

    private static void SetupAnimatorParameters(AnimatorController controller)
    {
        // Tham số di chuyển
        AddParameterIfNotExists(controller, "Speed", AnimatorControllerParameterType.Float);
        AddParameterIfNotExists(controller, "yVelocity", AnimatorControllerParameterType.Float);
        AddParameterIfNotExists(controller, "IsGrounded", AnimatorControllerParameterType.Bool);
        
        // Tham số chiến đấu
        AddParameterIfNotExists(controller, "Attack1", AnimatorControllerParameterType.Trigger);
        AddParameterIfNotExists(controller, "Attack2", AnimatorControllerParameterType.Trigger);
        AddParameterIfNotExists(controller, "Attack3", AnimatorControllerParameterType.Trigger);
        AddParameterIfNotExists(controller, "Hurt", AnimatorControllerParameterType.Trigger);
        AddParameterIfNotExists(controller, "IsDead", AnimatorControllerParameterType.Bool);
        EditorUtility.SetDirty(controller);
    }

    private static void AddParameterIfNotExists(AnimatorController controller, string name, AnimatorControllerParameterType type)
    {
        foreach (var param in controller.parameters)
        {
            if (param.name == name) return;
        }
        controller.AddParameter(name, type);
    }

    private static void SetupInputActions(InputActionAsset asset)
    {
        if (asset.actionMaps.Count == 0) return;
        
        InputActionMap map = asset.actionMaps[0]; 
        
        if (map.FindAction("Attack") == null)
        {
            InputAction attackAction = map.AddAction("Attack", InputActionType.Button);
            attackAction.AddBinding("<Keyboard>/j"); // Thêm phím J để chém
            attackAction.AddBinding("<Mouse>/leftButton"); // Hoặc chuột trái
            
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets(); // Lưu thẳng vào file
            Debug.Log("Đã tự động thêm nút Attack (Phím J / Chuột trái) vào Input System!");
        }
    }
}
#endif
