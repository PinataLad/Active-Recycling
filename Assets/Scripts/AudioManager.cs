using System.Collections.Generic;
using UnityEngine;

// Add new sounds at the END of this list, so existing Inspector entries don't shift
public enum Sfx
{
    Drop,
    Grab,
    Release,
    Sell,
    TabClick,
    ButtonClick,
    Purchase, 
    BonusSpawn, 
    BonusWarning, 
    BonusExpire, 
    Ascend, 
    Hover, 
    StarReady
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public class Sound
    {
        public Sfx id;
        [Tooltip("Add several clips for variety. One is picked at random each time.")]
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume = 1f;
        [Tooltip("Random pitch shift, so repeated sounds don't feel identical")]
        [Range(0f, 0.3f)] public float pitchVariation = 0.05f;
    }

    [SerializeField] private Sound[] sounds;
    [SerializeField] private int poolSize = 12;
    [Tooltip("Stops the same sound from firing twice almost instantly")]
    [SerializeField] private float minGap = 0.04f;

    private const string VolumeKey = "SfxVolume";

    private readonly Dictionary<Sfx, Sound> lookup = new Dictionary<Sfx, Sound>();
    private readonly Dictionary<Sfx, float> lastPlayed = new Dictionary<Sfx, float>();
    private AudioSource[] pool;
    private int nextSource;

    public float SfxVolume { get; private set; } = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        foreach (Sound s in sounds) lookup[s.id] = s;

        // A pool of AudioSources lets several sounds overlap
        pool = new AudioSource[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            pool[i] = gameObject.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;
        }

        SfxVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
    }

    // Safe to call from anywhere, even if there's no AudioManager in the scene
    public static void PlaySfx(Sfx id)
    {
        if (Instance != null) Instance.Play(id);
    }

    public void Play(Sfx id)
    {
        if (!lookup.TryGetValue(id, out Sound sound)) return;
        if (sound.clips == null || sound.clips.Length == 0) return;

        if (lastPlayed.TryGetValue(id, out float last) && Time.unscaledTime - last < minGap) return;
        lastPlayed[id] = Time.unscaledTime;

        AudioClip clip = sound.clips[Random.Range(0, sound.clips.Length)];
        if (clip == null) return;

        // Round-robin through the pool; the oldest source gets reused
        AudioSource source = pool[nextSource];
        nextSource = (nextSource + 1) % pool.Length;

        source.clip = clip;
        source.volume = sound.volume * SfxVolume;
        source.pitch = 1f + Random.Range(-sound.pitchVariation, sound.pitchVariation);
        source.Play();
    }

    // For the settings menu later
    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, SfxVolume);
    }
}
