using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    private enum EnemyState { Idle, Patrol, Chase, Attack, Hit }
    
    [Header("State")]
    [SerializeField] private EnemyState currentState = EnemyState.Patrol;

    [Header("Movement Settings")]
    public float walkSpeed = 1f;
    public float runSpeed = 3f;
    public float patrolRange = 3f;
    public float idleTimeAtWaypoint = 1.5f;

    [Header("Detection Settings")]
    public float detectionRange = 5f;
    
    [Header("Health Settings")]
    public int maxHealth = 30;
    private int currentHealth;

    [Header("Combat Settings")]
    public float attackRange = 1.5f;
    public int attackDamage = 10;
    public float attackCooldown = 1.5f;

    [Header("References")]
    public LayerMask playerLayer; 
    public Transform attackPoint;

    private Animator animator;
    private Transform player;
    private PlayerStats playerStats;
    private Rigidbody2D rb;

    private float nextAttackTime = 0f;
    private bool isFacingRight = true;
    private bool isDead = false;
    private float hitTimer = 0f;
    private float hitDuration = 0.4f;

    private Vector2 startPosition;
    private bool movingRightPatrol = true;
    private float idleTimer = 0f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        
        startPosition = transform.position;
        
        maxHealth = 30;
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerStats = playerObj.GetComponent<PlayerStats>();
        }
    }

    private void Update()
    {
        if (isDead || player == null || playerStats.IsDead) 
        {
            StopMoving();
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (currentState != EnemyState.Hit)
        {
            if (distanceToPlayer <= attackRange)
            {
                currentState = EnemyState.Attack;
            }
            else if (distanceToPlayer <= detectionRange)
            {
                currentState = EnemyState.Chase;
            }
            else
            {
                if (currentState == EnemyState.Chase || currentState == EnemyState.Attack)
                {
                    currentState = EnemyState.Patrol;
                }
            }
        }

        switch (currentState)
        {
            case EnemyState.Hit:
                HitLogic();
                break;
            case EnemyState.Patrol:
                PatrolLogic();
                break;
            case EnemyState.Chase:
                ChaseLogic();
                break;
            case EnemyState.Attack:
                AttackLogic();
                break;
        }
    }

    private void HitLogic()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        
        if (stateInfo.IsName("Hit"))
        {
            if (stateInfo.normalizedTime >= 0.95f)
            {
                currentState = EnemyState.Chase;
            }
        }
        else
        {
            hitTimer -= Time.deltaTime;
            if (hitTimer <= 0)
            {
                currentState = EnemyState.Chase;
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
                Debug.Log("Kẻ địch đánh trúng Player, trừ " + attackDamage + " máu!");
            }
        }
    }

    public void EndAttack()
    {
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        
        if (animator != null)
        {
            animator.SetTrigger("Hurt");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StopMoving();
            currentState = EnemyState.Hit;
            hitTimer = hitDuration;
        }
    }

    private void Die()
    {
        isDead = true;
        StopMoving();

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic; 
        }

        StartCoroutine(FadeAndDieRoutine());
    }

    private IEnumerator FadeAndDieRoutine()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        
        float duration = 3f;
        float elapsed = 0f;

        if (sr != null)
        {
            Color originalColor = sr.color;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
                sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(duration);
        }

        gameObject.SetActive(false);
    }

    private void OnGUI()
    {
        if (isDead) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 worldPos = transform.position + Vector3.up * 1.5f;
        Vector3 screenPos = cam.WorldToScreenPoint(worldPos);

        if (screenPos.z > 0)
        {   // t hp
            float width = 50f;
            float height = 6f;
            float healthPercent = Mathf.Clamp01((float)currentHealth / maxHealth);

            float yPos = Screen.height - screenPos.y;
            float xPos = screenPos.x - width / 2f;

            GUI.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            GUI.DrawTexture(new Rect(xPos - 1, yPos - 1, width + 2, height + 2), Texture2D.whiteTexture);

            GUI.color = Color.red;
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

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
