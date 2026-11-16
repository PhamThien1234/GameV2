using UnityEngine;
using UnityEngine.EventSystems;

public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ActionButtonType
    {
        Attack,
        Jump,
        Skill1_Heal,
        Skill2_Damage
    }

    [Header("Loại Hành Động")]
    public ActionButtonType actionType = ActionButtonType.Attack;

    [Header("Tham chiếu Player")]
    public PlayerController playerController;
    public PlayerCombat playerCombat;

    private RectTransform rectTransform;
    private Vector3 originalScale;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            originalScale = rectTransform.localScale;
        }
    }

    private void Start()
    {
        FindPlayerReferencesIfNeeded();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        FindPlayerReferencesIfNeeded();

        if (rectTransform != null)
        {
            rectTransform.localScale = originalScale * 0.9f;
        }

        ExecuteAction();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (rectTransform != null)
        {
            rectTransform.localScale = originalScale;
        }
    }

    private void ExecuteAction()
    {
        switch (actionType)
        {
            case ActionButtonType.Attack:
                if (playerCombat != null)
                {
                    playerCombat.PerformAttack();
                }
                break;

            case ActionButtonType.Jump:
                if (playerController != null)
                {
                    playerController.PerformJump();
                }
                break;

            case ActionButtonType.Skill1_Heal:
                if (playerCombat != null)
                {
                    playerCombat.PerformHealSkill();
                }
                break;

            case ActionButtonType.Skill2_Damage:
                if (playerCombat != null)
                {
                    playerCombat.PerformDamageSkill();
                }
                break;
        }
    }

    private void FindPlayerReferencesIfNeeded()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if (playerController == null)
            {
                playerController = player.GetComponent<PlayerController>();
            }
            if (playerCombat == null)
            {
                playerCombat = player.GetComponent<PlayerCombat>();
            }
        }
    }
}
