using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton Instance
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource catchSource;
    [SerializeField] private AudioSource congratulationSource;
    [SerializeField] private AudioSource discountSource;
    [SerializeField] private AudioSource startSource;
    public AudioSource gameplaySource;

    [Header("Settings")]
    [Range(0.1f, .5f)] public float pitchRandomness = 0.2f;

    private void Awake()
    {
        // Singleton initialization
        if (Instance == null)
        {
            Instance = this;
            // Optional: Don't destroy on load if this persists across levels
            // DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --- Public Play Methods ---

    public void PlayCatchSound()
    {
        // Forward-thinking: We reset pitch to 1 then add randomness 
        // to prevent pitch-creep or permanent offset.
        catchSource.pitch = 1f + Random.Range(-pitchRandomness, pitchRandomness);
        catchSource.PlayOneShot(catchSource.clip);
    }

    public void PlayCongratulationSound()
    {
        congratulationSource.PlayOneShot(congratulationSource.clip);
    }

    public void PlayDiscountSound()
    {
        discountSource.PlayOneShot(discountSource.clip);
    }

    public void PlayStartSound()
    {
        startSource.PlayOneShot(startSource.clip);
    }

    public void PlayGameplaySound()
    {
        // For gameplay loops, you might prefer .Play() if it's music, 
        // but here is PlayOneShot as requested.
        gameplaySource.Play();
    }
}
