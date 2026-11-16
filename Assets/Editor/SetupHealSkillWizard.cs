#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;

public class SetupHealSkillWizard
{
    [MenuItem("Project Saiyan/Cài đặt Skill Hồi Máu (F)")]
    public static void SetupHealSkill()
    {
        string texturePath = "Assets/Art/Characters/Player/kong-heal-skill-2.png";
        string animPath = "Assets/Animations/Player/kong-heal-skill-2.anim";
        
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(texturePath);
        Sprite[] sprites = assets.OfType<Sprite>().OrderBy(s => GetSpriteIndex(s.name)).ToArray();
        
        if (sprites != null && sprites.Length > 0)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(animPath);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, animPath);
            }

            clip.frameRate = 12;
            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[sprites.Length];
            for (int i = 0; i < sprites.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i / 12f,
                    value = sprites[i]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
            EditorUtility.SetDirty(clip);
            Debug.Log($"Đã tự động tạo/cập nhật AnimationClip '{animPath}' với {sprites.Length} frames từ sprite sheet mới!");
        }

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/Player/PlayerController.controller");
        AnimationClip healClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(animPath);
        
        if (controller != null)
        {
            AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;
            
            bool stateExists = false;
            foreach (var childState in rootStateMachine.states)
            {
                if (childState.state.name == "kong-heal-skill-2" || childState.state.name == "kong-heal-skill")
                {
                    stateExists = true;
                    childState.state.name = "kong-heal-skill-2";
                    if (healClip != null) childState.state.motion = healClip;
                    break;
                }
            }
            
            if (!stateExists)
            {
                AnimatorState newState = rootStateMachine.AddState("kong-heal-skill-2");
                if (healClip != null) newState.motion = healClip;
                Debug.Log("Đã thêm Animator State 'kong-heal-skill-2' vào PlayerController.controller!");
            }
            
            EditorUtility.SetDirty(controller);
        }

        InputActionAsset inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        if (inputAsset != null && inputAsset.actionMaps.Count > 0)
        {
            InputActionMap map = inputAsset.actionMaps[0];
            if (map.FindAction("HealSkill") == null)
            {
                InputAction healAction = map.AddAction("HealSkill", InputActionType.Button);
                healAction.AddBinding("<Keyboard>/f");
                EditorUtility.SetDirty(inputAsset);
            }
        }
        
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Thành công", "Đã tự động tạo lại Animation Clip và cập nhật Animator State 'kong-heal-skill-2' theo Sprite Sheet vừa slice!", "OK");
    }

    private static int GetSpriteIndex(string name)
    {
        int underscore = name.LastIndexOf('_');
        if (underscore >= 0 && int.TryParse(name.Substring(underscore + 1), out int index))
        {
            return index;
        }
        return 0;
    }
}
#endif
