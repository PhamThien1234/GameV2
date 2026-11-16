using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerStats))]
public class PlayerCombat : MonoBehaviour
{
    private Animator anim;
    private PlayerStats stats;

    [Header("Cài đặt tấn công")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;
    
    [Tooltip("Hệ số tăng tốc độ khi tấn công")]
    public float attackSpeedMultiplier = 2.0f;


    [Header("Hệ thống Combo")]
    public int maxCombo = 3; 
    private int currentCombo = 0;
    private float comboTimer = 0f;
    public float comboResetTime = 1f; 
    private bool isAttacking = false;
    public bool IsUsingSkill { get; private set; } = false;
    private float lockFailsafeTimer = 0f; 

  
    private UnityEngine.UI.Image screenDarkenImage;
    private SpriteRenderer playerSpriteRenderer;
    private int originalSortingOrder;

    private bool isPointerOverUI = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        stats = GetComponent<PlayerStats>();
        playerSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        CreateScreenDarkenOverlay();
        // KtC
    }

    private void Update()
    {
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            isPointerOverUI = UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
            if (!isPointerOverUI && Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                    {
                        isPointerOverUI = true;
                        break;
                        // Ql tt cd
                    }
                }
            }
        }
        else
        {
            isPointerOverUI = false; 
        }

        if (comboTimer > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0)
            {
                currentCombo = 0;
            }
        }

        if (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame)
        {
            if (!isPointerOverUI) 
            {
                PerformAttack();
            }
        }
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            PerformDamageSkill();
        }

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            PerformHealSkill();
        }

        if (lockFailsafeTimer > 0)
        {
            lockFailsafeTimer -= Time.deltaTime;
        }

        if ((isAttacking || IsUsingSkill) && lockFailsafeTimer <= 0)
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
            if (!stateInfo.IsName("Attack1") && !stateInfo.IsName("Attack2") && !stateInfo.IsName("Attack3") && !stateInfo.IsName("kong-skill-3") && !stateInfo.IsName("kong-heal-skill-2") && !stateInfo.IsName("kong-heal-skill") && !anim.IsInTransition(0))
            {
                isAttacking = false;
                IsUsingSkill = false;
                anim.speed = 1f; 
            }
        }
    }


    public void PerformDamageSkill()
    {
        if (stats != null && !stats.IsDead && stats.currentMana >= stats.maxMana && !isAttacking && !IsUsingSkill)
        {
            isAttacking = true; 
            IsUsingSkill = true; 
            lockFailsafeTimer = 2.5f; 
            
            anim.Play("kong-skill-3", 0, 0f);
            stats.UseMana(stats.maxMana); 
            
            PlayerSFX sfx = GetComponent<PlayerSFX>();
            if (sfx != null)
            {
                sfx.PlaySkillSound();
            }

            if (screenDarkenImage != null)
            {
                StartCoroutine(DarkenScreenRoutine());
            }
            
            Invoke(nameof(DealSkillDamage), 0.5f); 
            
            Invoke(nameof(EndAttack), 2.0f);
        }
        else if (stats != null && stats.currentMana < stats.maxMana)
        {
            Debug.Log($"Không đủ Mana để dùng Skill 2 (Nộ)! Cần {stats.maxMana} Mana (hiện có {stats.currentMana}).");
        }
    }

    public void OnHealSkill(InputValue value)
    {
        if (value.isPressed)
        {
            PerformHealSkill();
        }
    }

    public void PerformHealSkill()
    {
        if (stats == null || stats.IsDead) return;

        int requiredMana = Mathf.RoundToInt(stats.maxMana * 0.5f);
        if (stats.currentMana >= requiredMana && !isAttacking && !IsUsingSkill)
        {
            isAttacking = true; 
            IsUsingSkill = true;
            lockFailsafeTimer = 1.8f;
            
            
            if (anim.HasState(0, Animator.StringToHash("" +
                "kong-heal-skill-2")))
            {
                anim.Play("kong-heal-skill-2", 0, 0f);
            }
            else
            {
                anim.Play("kong-heal-skill", 0, 0f);
            }

            stats.UseMana(requiredMana); 
            stats.Heal(stats.maxHP); 
           
            PlayerSFX sfx = GetComponent<PlayerSFX>();
            if (sfx != null)
            {
                sfx.PlayHealSkillSound();
            }

            if (screenDarkenImage != null)
            {
                StartCoroutine(DarkenScreenRoutine());
            }

            Invoke(nameof(EndAttack), 1.33f);
        }
        else if (stats.currentMana < requiredMana)
        {
            Debug.Log($"Không đủ Mana để dùng Skill Hồi Máu! Cần {requiredMana} Mana (hiện có {stats.currentMana}).");
        }
    }

    public void OnAttack(InputValue value)
    {
        if (stats != null && stats.IsDead) return;
        if (IsUsingSkill) return; 
        if (isPointerOverUI) return; 

        if (value.isPressed && !isAttacking)
        {
            PerformAttack();
        }
        // nl tc
    }

    public void PerformAttack()
    {
        if (stats != null && stats.IsDead) return;
        if (IsUsingSkill) return; 
        if (isAttacking) return;

        
        currentCombo++;
        if (currentCombo > maxCombo)
        {
            currentCombo = 1;
        }
        // cbo
        
        anim.speed = attackSpeedMultiplier;

        
        
        anim.SetTrigger("Attack" + currentCombo);

        isAttacking = true;
        lockFailsafeTimer = 0.5f; 
        comboTimer = comboResetTime;
    }

    
    public void DealDamage()
    {
        if (attackPoint == null) return;

        
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("Đã chém trúng: " + enemy.name);
            EnemyController enemyController = enemy.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                enemyController.TakeDamage(stats.baseDamage);
            }

            BossController bossController = enemy.GetComponent<BossController>();
            if (bossController != null)
            {
                bossController.TakeDamage(stats.baseDamage);
            }
        }
    }

    public void DealSkillDamage()
    {
        Debug.Log("--> Đang tính toán sát thương Skill...");
        if (stats != null && stats.IsDead) return;

        Vector2 checkPos = transform.position;
        float skillRange = attackRange * 3f; 
        
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(checkPos, skillRange, enemyLayers);
        
        Debug.Log("--> Skill quét được: " + hitEnemies.Length + " mục tiêu tại tọa độ " + checkPos);
        
        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("--> Skill trúng quái: " + enemy.name);
            EnemyController enemyController = enemy.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                enemyController.TakeDamage(50); 
                Debug.Log("--> Đã trừ 50 máu của " + enemy.name);
            }

            BossController bossController = enemy.GetComponent<BossController>();
            if (bossController != null)
            {
                bossController.TakeDamage(50); 
                Debug.Log("--> Đã trừ 50 máu của Boss: " + enemy.name);
            }
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
        IsUsingSkill = false;
        anim.speed = 1f; 

        
        PlayerSFX sfx = GetComponent<PlayerSFX>();
        if (sfx != null)
        {
            sfx.StopSkillSound();
            sfx.StopHealSkillSound();
        }
    }

    
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red; // vST
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    private void CreateScreenDarkenOverlay()
    {
        
        GameObject canvasObj = new GameObject("SkillScreenDarkenCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = Camera.main;
        canvas.planeDistance = 10f; 
        canvas.sortingLayerName = "Default"; 
        canvas.sortingOrder = 30000; 
        
        
        UnityEngine.UI.CanvasScaler scaler = canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        
        GameObject imageObj = new GameObject("DarkenImage");
        imageObj.transform.SetParent(canvasObj.transform, false);
        screenDarkenImage = imageObj.AddComponent<UnityEngine.UI.Image>();
        screenDarkenImage.color = new Color(0, 0, 0, 0); 
        screenDarkenImage.raycastTarget = false; 
        
       
        RectTransform rectTransform = screenDarkenImage.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0, 0);
        rectTransform.anchorMax = new Vector2(1, 1);
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
       
        canvasObj.transform.SetParent(Camera.main.transform, false);
    }

    private IEnumerator DarkenScreenRoutine()
    {
        float fadeTime = 0.3f; 
        float targetAlpha = 0.75f;

        
        if (playerSpriteRenderer != null)
        {
            originalSortingOrder = playerSpriteRenderer.sortingOrder;
            playerSpriteRenderer.sortingOrder = 30001; 
        }

        float t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(0, targetAlpha, t / fadeTime);
            if (screenDarkenImage != null) screenDarkenImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        
        while (isAttacking)
        {
            yield return null;
        }

        
        t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(targetAlpha, 0, t / fadeTime);
            if (screenDarkenImage != null) screenDarkenImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        
        
        if (screenDarkenImage != null) screenDarkenImage.color = new Color(0, 0, 0, 0);
        
        
        if (playerSpriteRenderer != null)
        {
            playerSpriteRenderer.sortingOrder = originalSortingOrder;
        }
    }
}
