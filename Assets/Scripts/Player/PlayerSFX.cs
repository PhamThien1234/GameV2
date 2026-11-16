using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerSFX : MonoBehaviour
{
    private AudioSource audioSource;
    private AudioSource skillAudioSource;

    [Header("Movement Sounds")]
    [Tooltip("Bạn có thể kéo nhiều file tiếng bước chân vào đây, game sẽ chọn ngẫu nhiên để nghe tự nhiên hơn")]
    public AudioClip[] footstepSounds; 
    public AudioClip jumpSound;

    [Header("Combat Sounds")]
    [Tooltip("Tiếng chém (có thể cho nhiều tiếng để random)")]
    public AudioClip[] attackSounds;
    [Tooltip("Tiếng khi dùng Skill đặc biệt (Skill 1)")]
    public AudioClip skillSound;
    [Tooltip("Tiếng khi dùng Skill Hồi Máu (Phím F)")]
    public AudioClip healSkillSound;
    
    [Header("Hurt & Die")]
    [Tooltip("Tiếng khi bị quái đánh trúng")]
    public AudioClip hurtSound;
    [Tooltip("Tiếng khi chết")]
    public AudioClip dieSound;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false; 

        skillAudioSource = gameObject.AddComponent<AudioSource>();
        skillAudioSource.playOnAwake = false;
    }

    public void PlayFootstep()
    {
        if (footstepSounds != null && footstepSounds.Length > 0)
        {
            AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
            audioSource.PlayOneShot(clip, 0.5f);
        }
    }

    public void PlayJumpSound()
    {
        if (jumpSound != null)
        {
            audioSource.PlayOneShot(jumpSound);
        }
    }

    public void PlayAttackSound()
    {
        if (attackSounds != null && attackSounds.Length > 0)
        {
            AudioClip clip = attackSounds[Random.Range(0, attackSounds.Length)];
            audioSource.PlayOneShot(clip);
        }
    }

    public void PlaySkillSound()
    {
        if (skillSound != null && skillAudioSource != null)
        {
            skillAudioSource.clip = skillSound;
            skillAudioSource.Play();
        }
    }

    public void StopSkillSound()
    {
        if (skillAudioSource != null && skillAudioSource.isPlaying && skillAudioSource.clip == skillSound)
        {
            skillAudioSource.Stop();
        }
    }

    public void PlayHealSkillSound()
    {
        if (healSkillSound != null && skillAudioSource != null)
        {
            skillAudioSource.clip = healSkillSound;
            skillAudioSource.Play();
        }
    }

    public void StopHealSkillSound()
    {
        if (skillAudioSource != null && skillAudioSource.isPlaying && skillAudioSource.clip == healSkillSound)
        {
            skillAudioSource.Stop();
        }
    }

    public void PlayHurtSound()
    {
        if (hurtSound != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }
    }

    public void PlayDieSound()
    {
        if (dieSound != null)
        {
            audioSource.PlayOneShot(dieSound);
        }
    }
}
