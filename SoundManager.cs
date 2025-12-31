using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioSource sfxSource;

    public AudioClip jumpClip;
    public AudioClip clickClip;
    public AudioClip dialogueStartClip;
    public AudioClip itemPickupClip; // 🎉 New field for item pickup

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, volume);
    }

    public void PlayJump()
    {
        PlaySFX(jumpClip, 0.3f); // quieter jump sound
    }

    public void PlayClick() => PlaySFX(clickClip);
    public void PlayDialogueStart() => PlaySFX(dialogueStartClip);

    public void PlayItemPickup() => PlaySFX(itemPickupClip, 0.5f); // 🧺 New method
}
