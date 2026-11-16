#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class AutoAnimatorCreator
{
    [MenuItem("Project Saiyan/Tự động Tạo & Nối Animation")]
    public static void CreateAndLinkAnimations()
    {
        string artFolder = "Assets/Art/Characters/Player";
        string animFolder = "Assets/Animations/Player";

        // Tự động tạo thư mục nếu chưa có
        if (!AssetDatabase.IsValidFolder(animFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Animations");
        }

        // Lấy Animator Controller
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(animFolder + "/PlayerController.controller");
        if (controller == null)
        {
            EditorUtility.DisplayDialog("Lỗi", "Không tìm thấy PlayerController.controller!", "OK");
            return;
        }

        // Tạo các Animation Clips
        AnimationClip idleClip = CreateClip(artFolder + "/kong-idle.png", animFolder + "/Idle.anim", true);
        AnimationClip walkClip = CreateClip(artFolder + "/kong-walk.png", animFolder + "/Walk.anim", true);
        AnimationClip runClip = CreateClip(artFolder + "/kong-run.png", animFolder + "/Run.anim", true);
        AnimationClip jumpClip = CreateClip(artFolder + "/kong-jump.png", animFolder + "/Jump.anim", false);
        AnimationClip attackClip = CreateClip(artFolder + "/kong-attack.png", animFolder + "/Attack1.anim", false);
        AnimationClip victoryClip = CreateClip(artFolder + "/kong-victory.png", animFolder + "/Victory.anim", false);
        AnimationClip dieClip = CreateClip(artFolder + "/kong-die-fix.png", animFolder + "/Die.anim", false);
        AnimationClip hitClip = CreateClip(artFolder + "/kong-hurt.png", animFolder + "/Hit.anim", false);
        AnimationClip skillClip = CreateClip(artFolder + "/kong-skill-fix.png", animFolder + "/kong-skill-fix.anim", false);
        
        // Tải hoặc tạo clip Skill Hồi Máu (kong-heal-skill-2)
        AnimationClip healClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(animFolder + "/kong-heal-skill-2.anim");
        if (healClip == null)
        {
            healClip = CreateClip(artFolder + "/kong-heal-skill-2.png", animFolder + "/kong-heal-skill-2.anim", false);
        }

        if (idleClip == null)
        {
            EditorUtility.DisplayDialog("Lỗi", "Bạn chưa cắt (Slice) file kong-idle.png! Hãy chọn file ảnh đó, chuyển sang Multiple và dùng Sprite Editor để Slice trước.", "Đã hiểu");
            return;
        }

        // --- THÊM PARAMETERS NẾU CHƯA CÓ ---
        AddParameter(controller, "Speed", AnimatorControllerParameterType.Float);
        AddParameter(controller, "IsGrounded", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "yVelocity", AnimatorControllerParameterType.Float);
        AddParameter(controller, "Attack1", AnimatorControllerParameterType.Trigger);
        AddParameter(controller, "Victory", AnimatorControllerParameterType.Trigger);
        AddParameter(controller, "IsDead", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "Hurt", AnimatorControllerParameterType.Trigger);

        // --- CÀI ĐẶT STATE MACHINE ---
        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

        // Xoá các state cũ (nếu có) để làm lại cho sạch
        rootStateMachine.states = new ChildAnimatorState[0];
        rootStateMachine.anyStateTransitions = new AnimatorStateTransition[0];

        // Tạo State mới
        AnimatorState idleState = rootStateMachine.AddState("Idle");
        idleState.motion = idleClip;
        
        AnimatorState walkState = rootStateMachine.AddState("Walk");
        walkState.motion = walkClip;

        AnimatorState runState = rootStateMachine.AddState("Run");
        runState.motion = runClip != null ? runClip : walkClip; // Nếu ko có run thì xài walk
        
        AnimatorState jumpState = rootStateMachine.AddState("Jump");
        jumpState.motion = jumpClip;

        AnimatorState attack1State = rootStateMachine.AddState("Attack1");
        attack1State.motion = attackClip;

        AnimatorState victoryState = rootStateMachine.AddState("Victory");
        victoryState.motion = victoryClip;

        AnimatorState dieState = rootStateMachine.AddState("Die");
        dieState.motion = dieClip;

        AnimatorState hitState = rootStateMachine.AddState("Hit");
        hitState.motion = hitClip;

        AnimatorState skillState = rootStateMachine.AddState("kong-skill-3");
        skillState.motion = skillClip;

        AnimatorState healState = rootStateMachine.AddState("kong-heal-skill-2");
        if (healClip != null) healState.motion = healClip;

        // Đặt Idle làm mặc định
        rootStateMachine.defaultState = idleState;

        // --- TẠO TRANSITIONS ---
        // 1. Idle -> Walk
        AnimatorStateTransition idleToWalk = idleState.AddTransition(walkState);
        idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        idleToWalk.hasExitTime = false;
        idleToWalk.duration = 0;

        // 2. Walk -> Idle
        AnimatorStateTransition walkToIdle = walkState.AddTransition(idleState);
        walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        walkToIdle.hasExitTime = false;
        walkToIdle.duration = 0;

        // 3. Walk -> Run
        AnimatorStateTransition walkToRun = walkState.AddTransition(runState);
        walkToRun.AddCondition(AnimatorConditionMode.Greater, 1.5f, "Speed");
        walkToRun.hasExitTime = false;
        walkToRun.duration = 0;

        // 4. Run -> Walk
        AnimatorStateTransition runToWalk = runState.AddTransition(walkState);
        runToWalk.AddCondition(AnimatorConditionMode.Less, 1.5f, "Speed");
        runToWalk.hasExitTime = false;
        runToWalk.duration = 0;

        // 5. Run -> Idle
        AnimatorStateTransition runToIdle = runState.AddTransition(idleState);
        runToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        runToIdle.hasExitTime = false;
        runToIdle.duration = 0;

        // 6. Bất kỳ -> Jump
        AnimatorStateTransition anyToJump = rootStateMachine.AddAnyStateTransition(jumpState);
        anyToJump.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
        anyToJump.hasExitTime = false;
        anyToJump.duration = 0;
        anyToJump.canTransitionToSelf = false;

        // 7. Jump -> Idle (khi chạm đất)
        AnimatorStateTransition jumpToIdle = jumpState.AddTransition(idleState);
        jumpToIdle.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        jumpToIdle.hasExitTime = false;
        jumpToIdle.duration = 0;

        // 8. Bất kỳ -> Attack1
        AnimatorStateTransition anyToAttack = rootStateMachine.AddAnyStateTransition(attack1State);
        anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack1");
        anyToAttack.hasExitTime = false;
        anyToAttack.duration = 0;
        anyToAttack.canTransitionToSelf = false;

        // 9. Attack1 -> Idle
        AnimatorStateTransition attackToIdle = attack1State.AddTransition(idleState);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 1f; 
        attackToIdle.duration = 0;

        // 10. Bất kỳ -> Victory
        AnimatorStateTransition anyToVictory = rootStateMachine.AddAnyStateTransition(victoryState);
        anyToVictory.AddCondition(AnimatorConditionMode.If, 0, "Victory");
        anyToVictory.hasExitTime = false;
        anyToVictory.duration = 0;
        anyToVictory.canTransitionToSelf = false;

        // 11. Bất kỳ -> Die
        AnimatorStateTransition anyToDie = rootStateMachine.AddAnyStateTransition(dieState);
        anyToDie.AddCondition(AnimatorConditionMode.If, 0, "IsDead");
        anyToDie.hasExitTime = false;
        anyToDie.duration = 0;
        anyToDie.canTransitionToSelf = false;

        // 12. Bất kỳ -> Hit
        AnimatorStateTransition anyToHit = rootStateMachine.AddAnyStateTransition(hitState);
        anyToHit.AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        anyToHit.hasExitTime = false;
        anyToHit.duration = 0;
        anyToHit.canTransitionToSelf = false;

        // 13. Hit -> Idle
        AnimatorStateTransition hitToIdle = hitState.AddTransition(idleState);
        hitToIdle.hasExitTime = true;
        hitToIdle.exitTime = 1f; 
        hitToIdle.duration = 0;

        // 14. kong-skill -> Idle
        AnimatorStateTransition skillToIdle = skillState.AddTransition(idleState);
        skillToIdle.hasExitTime = true;
        skillToIdle.exitTime = 1f; 
        skillToIdle.duration = 0;

        // 15. kong-heal-skill-2 -> Idle
        AnimatorStateTransition healToIdle = healState.AddTransition(idleState);
        healToIdle.hasExitTime = true;
        healToIdle.exitTime = 1f;
        healToIdle.duration = 0;

        // THÊM SỰ KIỆN GÂY SÁT THƯƠNG (Animation Events)
        if (attackClip != null)
        {
            AnimationEvent dealDamageEvent = new AnimationEvent();
            dealDamageEvent.time = attackClip.length * 0.5f; // Chém ở giữa frame
            dealDamageEvent.functionName = "DealDamage";

            AnimationEvent endAttackEvent = new AnimationEvent();
            endAttackEvent.time = attackClip.length; // Kết thúc đòn
            endAttackEvent.functionName = "EndAttack";

            AnimationUtility.SetAnimationEvents(attackClip, new AnimationEvent[] { dealDamageEvent, endAttackEvent });
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog("Thành công!", "Đã tự động tạo các file .anim, tự động nối dây trong Animator Controller và tự động cấu hình Animation Event cho đòn Attack!", "Tuyệt vời");
    }

    private static AnimationClip CreateClip(string spritePath, string clipPath, bool isLooping)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(spritePath);
        if (assets == null || assets.Length <= 1) return null; // Chưa Slice hoặc không có file

        AnimationClip clip = new AnimationClip();
        clip.frameRate = 12; // 12 FPS chuẩn game Pixel

        EditorCurveBinding curveBinding = new EditorCurveBinding();
        curveBinding.type = typeof(SpriteRenderer);
        curveBinding.path = "";
        curveBinding.propertyName = "m_Sprite";

        // Lọc ra các Object là Sprite (bỏ qua Texture2D ở index 0)
        System.Collections.Generic.List<Sprite> sprites = new System.Collections.Generic.List<Sprite>();
        foreach (Object obj in assets)
        {
            if (obj is Sprite)
            {
                Sprite s = (Sprite)obj;
                // SỬA LỖI: Lọc bỏ các mảnh cắt rác quá nhỏ (ví dụ bụi, bóng) do chế độ Slice Automatic
                if (s.rect.width > 30 && s.rect.height > 30)
                {
                    sprites.Add(s);
                }
            }
        }

        if (sprites.Count == 0) return null;

        // SỬA LỖI: Sắp xếp sprites theo số cuối cùng trong tên (vd: kong_1, kong_2... kong_10) 
        // để tránh lỗi Unity sắp xếp theo alphabet (kong_1, kong_10, kong_2) làm giật hình.
        sprites.Sort((a, b) => 
        {
            int numA = 0, numB = 0;
            int indexA = a.name.LastIndexOf('_');
            int indexB = b.name.LastIndexOf('_');
            if (indexA != -1) int.TryParse(a.name.Substring(indexA + 1), out numA);
            if (indexB != -1) int.TryParse(b.name.Substring(indexB + 1), out numB);
            return numA.CompareTo(numB);
        });

        ObjectReferenceKeyframe[] keyFrames = new ObjectReferenceKeyframe[sprites.Count + 1];
        for (int i = 0; i < sprites.Count; i++)
        {
            keyFrames[i] = new ObjectReferenceKeyframe();
            keyFrames[i].time = i / clip.frameRate;
            keyFrames[i].value = sprites[i];
        }
        
        // SỬA LỖI NHẤP NHÁY: Cần 1 keyframe chốt ở cuối để frame cuối cùng có thời lượng (duration) hiển thị
        keyFrames[sprites.Count] = new ObjectReferenceKeyframe();
        keyFrames[sprites.Count].time = sprites.Count / clip.frameRate;
        keyFrames[sprites.Count].value = sprites[sprites.Count - 1];

        AnimationUtility.SetObjectReferenceCurve(clip, curveBinding, keyFrames);

        if (isLooping)
        {
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        // Xoá file cũ nếu tồn tại
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath) != null)
        {
            AssetDatabase.DeleteAsset(clipPath);
        }

        AssetDatabase.CreateAsset(clip, clipPath);
        return clip;
    }

    private static void AddParameter(AnimatorController controller, string paramName, AnimatorControllerParameterType type)
    {
        foreach (var param in controller.parameters)
        {
            if (param.name == paramName) return; // Already exists
        }
        controller.AddParameter(paramName, type);
    }


    [MenuItem("Project Saiyan/Tự động Tạo & Nối Animation cho Enemy")]
    public static void CreateAndLinkEnemyAnimations()
    {
        string artFolder = "Assets/Art/Characters/Enemy";
        string animFolder = "Assets/Animations/Enemy";

        if (!AssetDatabase.IsValidFolder(animFolder))
        {
            AssetDatabase.CreateFolder("Assets/Animations", "Enemy");
        }

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(animFolder + "/EnemyController.controller");
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(animFolder + "/EnemyController.controller");
        }

        AnimationClip idleClip = CreateClip(artFolder + "/err-idle.png", animFolder + "/enemy-idle.anim", true);
        AnimationClip walkClip = CreateClip(artFolder + "/err-walk.png", animFolder + "/enemy-walk.anim", true);
        AnimationClip runClip = CreateClip(artFolder + "/err-run.png", animFolder + "/enemy-run.anim", true);
        AnimationClip attackClip = CreateClip(artFolder + "/err-attack-3.png", animFolder + "/enemy-attack.anim", false);
        AnimationClip hitClip = CreateClip(artFolder + "/err-hit-react.png", animFolder + "/enemy-hit.anim", false);

        if (idleClip == null)
        {
            EditorUtility.DisplayDialog("Lỗi", "Bạn chưa cắt (Slice) file err-idle.png! Hãy chọn file ảnh đó, chuyển sang Multiple và dùng Sprite Editor để Slice trước.", "Đã hiểu");
            return;
        }

        // Parameters - Xóa các tham số cũ để tránh rác
        controller.parameters = new AnimatorControllerParameter[0];
        
        AddParameter(controller, "IsWalking", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "IsRunning", AnimatorControllerParameterType.Bool);
        AddParameter(controller, "Attack", AnimatorControllerParameterType.Trigger);
        AddParameter(controller, "Hurt", AnimatorControllerParameterType.Trigger);
        AddParameter(controller, "IsDead", AnimatorControllerParameterType.Bool);

        // State Machine
        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;
        rootStateMachine.states = new ChildAnimatorState[0];
        rootStateMachine.anyStateTransitions = new AnimatorStateTransition[0];

        AnimatorState idleState = rootStateMachine.AddState("Idle");
        idleState.motion = idleClip;

        AnimatorState walkState = rootStateMachine.AddState("Walk");
        walkState.motion = walkClip;

        AnimatorState runState = rootStateMachine.AddState("Run");
        runState.motion = runClip;

        AnimatorState attackState = rootStateMachine.AddState("Attack");
        attackState.motion = attackClip;

        AnimatorState hitState = rootStateMachine.AddState("Hit");
        hitState.motion = hitClip;

        rootStateMachine.defaultState = idleState;

        // Transitions
        // Idle -> Walk
        AnimatorStateTransition idleToWalk = idleState.AddTransition(walkState);
        idleToWalk.AddCondition(AnimatorConditionMode.If, 0, "IsWalking");
        idleToWalk.hasExitTime = false;
        idleToWalk.duration = 0;

        // Walk -> Idle
        AnimatorStateTransition walkToIdle = walkState.AddTransition(idleState);
        walkToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");
        walkToIdle.hasExitTime = false;
        walkToIdle.duration = 0;

        // Idle -> Run
        AnimatorStateTransition idleToRun = idleState.AddTransition(runState);
        idleToRun.AddCondition(AnimatorConditionMode.If, 0, "IsRunning");
        idleToRun.hasExitTime = false;
        idleToRun.duration = 0;

        // Run -> Idle
        AnimatorStateTransition runToIdle = runState.AddTransition(idleState);
        runToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsRunning");
        runToIdle.hasExitTime = false;
        runToIdle.duration = 0;

        // Walk -> Run
        AnimatorStateTransition walkToRun = walkState.AddTransition(runState);
        walkToRun.AddCondition(AnimatorConditionMode.If, 0, "IsRunning");
        walkToRun.hasExitTime = false;
        walkToRun.duration = 0;

        // Run -> Walk
        AnimatorStateTransition runToWalk = runState.AddTransition(walkState);
        runToWalk.AddCondition(AnimatorConditionMode.IfNot, 0, "IsRunning");
        runToWalk.hasExitTime = false;
        runToWalk.duration = 0;
        AnimatorStateTransition anyToAttack = rootStateMachine.AddAnyStateTransition(attackState);
        anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        anyToAttack.hasExitTime = false;
        anyToAttack.duration = 0;
        anyToAttack.canTransitionToSelf = false;

        AnimatorStateTransition attackToIdle = attackState.AddTransition(idleState);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 1f;
        attackToIdle.duration = 0;

        AnimatorStateTransition anyToHit = rootStateMachine.AddAnyStateTransition(hitState);
        anyToHit.AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        anyToHit.hasExitTime = false;
        anyToHit.duration = 0;
        anyToHit.canTransitionToSelf = false;

        AnimatorStateTransition hitToIdle = hitState.AddTransition(idleState);
        hitToIdle.hasExitTime = true;
        hitToIdle.exitTime = 1f;
        hitToIdle.duration = 0;

        // THÊM SỰ KIỆN GÂY SÁT THƯƠNG (Animation Events)
        if (attackClip != null)
        {
            AnimationEvent dealDamageEvent = new AnimationEvent();
            dealDamageEvent.time = attackClip.length * 0.5f; // Đánh ở giữa frame
            dealDamageEvent.functionName = "DealDamage";

            AnimationEvent endAttackEvent = new AnimationEvent();
            endAttackEvent.time = attackClip.length; // Kết thúc đòn
            endAttackEvent.functionName = "EndAttack";

            AnimationUtility.SetAnimationEvents(attackClip, new AnimationEvent[] { dealDamageEvent, endAttackEvent });
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog("Thành công!", "Đã tự động tạo các file .anim và nối dây Animator Controller cho Enemy chuẩn xác!", "Tuyệt vời");
    }
}
#endif
