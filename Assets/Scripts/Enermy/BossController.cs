using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class BossController : MonoBehaviour
{
    private enum BossState { Idle, Patrol, Chase, Attack, Hit, Dead, Skill }
    
    [Header("Events")]
    public UnityEvent OnBossDeath;

    [Header("State")]
    [SerializeField] private BossState currentState = BossState.Patrol;

    [Header("Movement Settings")]
    public float walkSpeed = 1.5f;
    public float runSpeed = 4f;
    public float patrolRange = 5f;
    public float idleTimeAtWaypoint = 2f;

    [Header("Detection Settings")]
    public float detectionRange = 8f;
    
    [Header("Health Settings")]
    public int maxHealth = 150;
    private int currentHealth;

    [Header("Combat Settings")]
    public float attackRange = 2f;
    public int attackDamage = 20;
    public float attackCooldown = 1.2f;

    [Header("References")]
    public LayerMask playerLayer; 
    public Transform attackPoint;
    public GameObject teleportPortal; 

    private Animator animator;
    private Transform player;
    private PlayerStats playerStats;
    private Rigidbody2D rb;

    private float nextAttackTime = 0f;
    private bool isFacingRight = true;
    private float hitTimer = 0f;
    private float hitDuration = 0.5f;
    private bool hasUsedSkill = false;
    private float skillTimer = 0f;
    private int skillStateHash = 0;

    private Vector2 startPosition;
    private bool movingRightPatrol = true;
    private float idleTimer = 0f;

    private void Start()
    { // kt boss
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        
        startPosition = transform.position;
        
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerStats = playerObj.GetComponent<PlayerStats>();
        }

        if (teleportPortal != null)
        {
            teleportPortal.SetActive(false);
        }
    }

    private void Update()
    { // dk boss
        if (currentState == BossState.Dead || player == null || playerStats.IsDead) 
        {
            if (currentState != BossState.Dead) StopMoving();
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (currentState != BossState.Hit && currentState != BossState.Dead && currentState != BossState.Skill)
        {
            if (distanceToPlayer <= attackRange)
            {
                currentState = BossState.Attack;
            }
            else if (distanceToPlayer <= detectionRange)
            {
                currentState = BossState.Chase;
            }
            else
            {
                if (currentState == BossState.Chase || currentState == BossState.Attack)
                {
                    currentState = BossState.Patrol;
                }
            }
        }

        switch (currentState)
        {
            case BossState.Hit:
                HitLogic();
                break;
            case BossState.Patrol:
                PatrolLogic();
                break;
            case BossState.Chase:
                ChaseLogic();
                break;
            case BossState.Attack:
                AttackLogic();
                break;
            case BossState.Skill:
                SkillLogic();
                break;
        }
    }

    private void SkillLogic()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        skillTimer -= Time.deltaTime;

        if (stateInfo.IsName("Skill"))
        {
            if (stateInfo.normalizedTime >= 0.95f)
            {
                currentState = BossState.Chase;
            }
            return;
        }

        if (skillTimer < 1.9f)
        {
            if (skillStateHash == 0 && !animator.IsInTransition(0))
            {
                skillStateHash = stateInfo.shortNameHash;
            }
            else if (skillStateHash != 0 && stateInfo.shortNameHash != skillStateHash)
            {
                currentState = BossState.Chase;
                return;
            }
        }

        if (skillTimer <= 0)
        {
            currentState = BossState.Chase;
        }
    }

    private void HitLogic()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        
        if (stateInfo.IsName("Hit"))
        {
            if (stateInfo.normalizedTime >= 0.95f)
            {
                currentState = BossState.Chase;
                // xl hit
            }
        }
        else
        {
            hitTimer -= Time.deltaTime;
            if (hitTimer <= 0)
            {
                currentState = BossState.Chase;
            }
        }
    }

    private void PatrolLogic()
    {
        if (idleTimer > 0)
        {
            idleTimer -= Time.deltaTime;
            StopMoving();
            return;
        }

        animator.SetBool("IsWalking", true);
        animator.SetBool("IsRunning", false);

        float targetX = movingRightPatrol ? startPosition.x + patrolRange : startPosition.x - patrolRange;
        Vector2 targetPosition = new Vector2(targetX, transform.position.y);

        if (targetX < transform.position.x && isFacingRight) Flip();
        else if (targetX > transform.position.x && !isFacingRight) Flip();

        transform.position = Vector2.MoveTowards(transform.position, targetPosition, walkSpeed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x - targetX) < 0.1f)
        {
            movingRightPatrol = !movingRightPatrol;
            idleTimer = idleTimeAtWaypoint;
        }
    }

    private void ChaseLogic()
    {
        LookAtPlayer();
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", true);

        Vector2 targetPosition = new Vector2(player.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, runSpeed * Time.deltaTime);
    }

    private void AttackLogic()
    {
        StopMoving();
        LookAtPlayer();

        if (Time.time >= nextAttackTime)
        {
            animator.SetTrigger("Attack");
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void StopMoving()
    {
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    private void LookAtPlayer()
    {
        if (player.position.x < transform.position.x && isFacingRight)
            Flip();
        else if (player.position.x > transform.position.x && !isFacingRight)
            Flip();
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
        // lat sprite
    }

    public void DealDamage()
    {
        if (playerStats != null && !playerStats.IsDead)
        {
            Vector2 origin = attackPoint != null ? attackPoint.position : transform.position;
            float distance = Vector2.Distance(origin, player.position);
            
            if (distance <= attackRange + 0.5f)
            {
                playerStats.TakeDamage(attackDamage);
                Debug.Log("Boss đánh trúng Player, trừ " + attackDamage + " máu!");
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentState == BossState.Dead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (!hasUsedSkill && currentHealth <= maxHealth * 0.5f)
        {
            hasUsedSkill = true;
            
            int healAmount = Mathf.RoundToInt(maxHealth * 0.2f);
            currentHealth += healAmount;
            if (currentHealth > maxHealth) currentHealth = maxHealth;
            
            StopMoving();
            currentState = BossState.Skill;
            skillTimer = 2f; 
            skillStateHash = 0;

            if (animator != null)
            {
                animator.SetTrigger("Skill");
            }
            Debug.Log("Boss dùng kỹ năng, hồi " + healAmount + " máu!");
            return;
        }
        
        if (animator != null)
        {
            animator.SetTrigger("Hurt");
        }

        StopMoving();
        currentState = BossState.Hit;
        hitTimer = hitDuration;
    }

    private void Die()
    {
        currentState = BossState.Dead;
        StopMoving();

        if (animator != null)
        {
            animator.SetTrigger("Death");
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic; 
        }

        if (teleportPortal != null)
        {
            teleportPortal.SetActive(true);
        }

        OnBossDeath?.Invoke();

        GameSessionTracker.Instance?.RecordVictory();

#if UNITY_2023_1_OR_NEWER
        PlayerUIManager uiManager = FindAnyObjectByType<PlayerUIManager>();
#else
        PlayerUIManager uiManager = FindObjectOfType<PlayerUIManager>();
#endif
        if (uiManager != null)
        {
            uiManager.ShowVictoryUI();
        }

        Destroy(gameObject, 5f);
    }

    private void OnGUI()
    {
        if (currentState == BossState.Dead) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 worldPos = transform.position + Vector3.up * 2.5f;
        Vector3 screenPos = cam.WorldToScreenPoint(worldPos);

        if (screenPos.z > 0)
        { // t hp
            float width = 80f;
            float height = 8f;
            float healthPercent = Mathf.Clamp01((float)currentHealth / maxHealth);

            float yPos = Screen.height - screenPos.y;
            float xPos = screenPos.x - width / 2f;

            GUI.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            GUI.DrawTexture(new Rect(xPos - 1, yPos - 1, width + 2, height + 2), Texture2D.whiteTexture);

            GUI.color = Color.magenta;
            GUI.DrawTexture(new Rect(xPos, yPos, width * healthPercent, height), Texture2D.whiteTexture);

            GUI.color = Color.white;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 startPos = Application.isPlaying ? (Vector3)startPosition : transform.position;
        Gizmos.DrawLine(startPos + Vector3.left * patrolRange, startPos + Vector3.right * patrolRange);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        //pv dch
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
