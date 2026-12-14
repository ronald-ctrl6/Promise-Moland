using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Efectos de sonido")]
    public AudioClip digDirt;
    public AudioClip breakRock;
    public AudioClip collectGem;
    public AudioClip footstep;
    public AudioClip openChest;
    public AudioClip playerDamage;
    public AudioClip gameOver;

    private AudioSource audioSource;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}