using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    [Header("Chỉ số cơ bản")]
    public int maxHP = 100;
    public int currentHP;
    public int maxMana = 50;
    public int currentMana;
    public int baseDamage = 10;
    
    [Header("Cấp độ")]
    public int level = 1;
    public int currentEXP = 0;

    [Header("Hồi sinh")]
    public int maxRevives = 1;
    public int deathCount = 0;

    public bool IsDead { get; private set; }
    private Vector3 startPosition;

    public UnityEvent<int, int> OnHPChanged;
    public UnityEvent<int, int> OnManaChanged;
    public UnityEvent OnPlayerDeath;
    public UnityEvent OnPlayerRespawn;
    public UnityEvent OnPlayerDefeat;

    private void Start()
    {
        startPosition = transform.position;
        currentHP = maxHP;
        currentMana = maxMana;
        IsDead = false;
        deathCount = 0;
        OnHPChanged?.Invoke(currentHP, maxHP);
        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    private float manaRegenTimer = 0f;
    private float manaRegenInterval = 5f;

    private void Update()
    {
        if (!IsDead && currentMana < maxMana)
        {
            manaRegenTimer += Time.deltaTime;
            if (manaRegenTimer >= manaRegenInterval)
            {
                int regenAmount = Mathf.RoundToInt(maxMana * 0.1f);
                RestoreMana(regenAmount);
                manaRegenTimer = 0f;
            }
        }

        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            if (UnityEngine.InputSystem.Keyboard.current.uKey.wasPressedThisFrame)
            {
                TakeDamage(20);
            }
            if (UnityEngine.InputSystem.Keyboard.current.iKey.wasPressedThisFrame)
            {
                Heal(10);
            }
            if (UnityEngine.InputSystem.Keyboard.current.oKey.wasPressedThisFrame)
            {
                UseMana(10);
            }
            if (UnityEngine.InputSystem.Keyboard.current.pKey.wasPressedThisFrame)
            {
                RestoreMana(10);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        PlayerCombat combat = GetComponent<PlayerCombat>();
        if (combat != null && combat.IsUsingSkill)
        {
            Debug.Log("Miễn nhiễm sát thương khi đang dùng skill!");
            return;
        }

        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        
        OnHPChanged?.Invoke(currentHP, maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            GetComponent<Animator>()?.SetTrigger("Hurt");
        }
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        currentHP += amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        OnHPChanged?.Invoke(currentHP, maxHP);
    }

    public void UseMana(int amount)
    {
        if (IsDead) return;
        currentMana -= amount;
        currentMana = Mathf.Clamp(currentMana, 0, maxMana);
        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    public void RestoreMana(int amount)
    {
        if (IsDead) return;
        currentMana += amount;
        currentMana = Mathf.Clamp(currentMana, 0, maxMana);
        OnManaChanged?.Invoke(currentMana, maxMana);
    }

    private void Die()
    {
        IsDead = true;
        GetComponent<Animator>()?.SetBool("IsDead", true);
        OnPlayerDeath?.Invoke();

        deathCount++;
        if (deathCount <= maxRevives)
        {
            Debug.Log($"Nhân vật đã chết lần {deathCount}! Hồi sinh sau 5 giây...");
            StartCoroutine(RespawnCoroutine());
        }
        else
        {
            Debug.Log($"Nhân vật đã chết lần {deathCount}! Thua trận (Defeat)...");
            OnPlayerDefeat?.Invoke();
        }
    }

    private System.Collections.IEnumerator RespawnCoroutine()
    {
        yield return new WaitForSeconds(5f);

        currentHP = maxHP;
        currentMana = maxMana;
        IsDead = false;

        GetComponent<Animator>()?.SetBool("IsDead", false);
        GetComponent<Animator>()?.Play("Idle", 0, 0f);

        transform.position = startPosition;

        OnHPChanged?.Invoke(currentHP, maxHP);
        OnManaChanged?.Invoke(currentMana, maxMana);
        OnPlayerRespawn?.Invoke();

        Debug.Log("Nhân vật đã hồi sinh!");
    }
}
