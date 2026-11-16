using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Components")]
    public AudioSource bgmSource;

    [Header("Audio Clips")]
    public AudioClip normalBGM;
    public AudioClip bossBGM;
    
    [Header("Settings")]
    public float fadeDuration = 1.5f;

    private bool isBossMusicPlaying = false;
    private float checkInterval = 1f;
    private float checkTimer = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (bgmSource != null && normalBGM != null)
        {
            bgmSource.clip = normalBGM;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    private void Update()
    {
        if (!isBossMusicPlaying)
        {
            checkTimer -= Time.deltaTime;
            if (checkTimer <= 0f)
            {
                checkTimer = checkInterval;
                CheckBossFightCondition();
            }
        }
    }

    private void CheckBossFightCondition()
    {
#if UNITY_2023_1_OR_NEWER
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
#else
        EnemyController[] enemies = FindObjectsOfType<EnemyController>();
#endif
        
        if (enemies == null || enemies.Length == 0)
        {
#if UNITY_2023_1_OR_NEWER
            BossController boss = FindAnyObjectByType<BossController>();
#else
            BossController boss = FindObjectOfType<BossController>();
#endif
            if (boss != null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    float distanceToBoss = Vector2.Distance(playerObj.transform.position, boss.transform.position);
                    
                    if (distanceToBoss <= boss.detectionRange + 2f)
                    {
                        isBossMusicPlaying = true;
                        StartCoroutine(TransitionToBossMusic());
                    }
                }
            }
        }
    }

    private IEnumerator TransitionToBossMusic()
    {
        if (bgmSource == null || bossBGM == null) yield break;

        float startVolume = bgmSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
            yield return null;
        }

        bgmSource.volume = 0f;
        bgmSource.Stop();
        
        bgmSource.clip = bossBGM;
        bgmSource.Play();

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(0f, startVolume, elapsed / fadeDuration);
            yield return null;
        }

        bgmSource.volume = startVolume;
    }
}
