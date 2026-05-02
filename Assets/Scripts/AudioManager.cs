using System.Collections.Generic;
using UnityEngine;

public enum SfxId
{
    UiHover, UiClick, UiPopup, UiDragPickup, UiDragDrop,
    HitPhysical, HitMagic, HitHeavy, HitBlock,
    Buff, Debuff, Heal,
    TurnPlayer, EnemySpawn, EnemyDeath, PlayerDeath,
    StageClear, Victory, LevelUp, MoveUnlocked, XpTick,
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public struct SfxEntry
    {
        public SfxId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume;
    }

    [Header("Mixer Volumes")]
    [Range(0f, 1f)][SerializeField] private float masterVolume = 1f;
    [Range(0f, 1f)][SerializeField] private float sfxVolume = 1f;
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.5f;

    [Header("Pool")]
    [SerializeField] private int sfxSourcePoolSize = 8;

    [Header("Library")]
    [SerializeField] private List<SfxEntry> sfxLibrary = new();

    [Header("Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip battleMusic;
    [SerializeField] private float musicFadeDuration = 0.6f;

    private readonly Dictionary<SfxId, SfxEntry> _lookup = new();
    private AudioSource[] _sfxSources;
    private int _nextSource;
    private AudioSource _musicSource;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (var e in sfxLibrary) _lookup[e.id] = e;

        _sfxSources = new AudioSource[sfxSourcePoolSize];
        for (int i = 0; i < sfxSourcePoolSize; i++)
        {
            var go = new GameObject($"SfxSource_{i}");
            go.transform.SetParent(transform);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            _sfxSources[i] = src;
        }

        var musicGo = new GameObject("MusicSource");
        musicGo.transform.SetParent(transform);
        _musicSource = musicGo.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
    }

    public static void Play(SfxId id, float volumeScale = 1f)
        => Instance?.PlaySfx(id, volumeScale);

    private void PlaySfx(SfxId id, float volumeScale)
    {
        if (!_lookup.TryGetValue(id, out var entry) || entry.clip == null) return;

        var src = _sfxSources[_nextSource];
        _nextSource = (_nextSource + 1) % _sfxSources.Length;

        float vol = masterVolume * sfxVolume * (entry.volume <= 0f ? 1f : entry.volume) * volumeScale;
        src.PlayOneShot(entry.clip, vol);
    }

    public static void PlayMenuMusic() => Instance?.SwitchMusic(Instance.menuMusic);
    public static void PlayBattleMusic() => Instance?.SwitchMusic(Instance.battleMusic);
    public static void StopMusic() => Instance?.SwitchMusic(null);

    private Coroutine _musicFade;
    private void SwitchMusic(AudioClip clip)
    {
        if (_musicSource.clip == clip) return;
        if (_musicFade != null) StopCoroutine(_musicFade);
        _musicFade = StartCoroutine(FadeMusic(clip));
    }

    private System.Collections.IEnumerator FadeMusic(AudioClip newClip)
    {
        float startVol = _musicSource.volume;
        for (float t = 0f; t < musicFadeDuration; t += Time.unscaledDeltaTime)
        {
            _musicSource.volume = Mathf.Lerp(startVol, 0f, t / musicFadeDuration);
            yield return null;
        }
        _musicSource.Stop();
        _musicSource.clip = newClip;

        if (newClip == null) { _musicSource.volume = 0f; yield break; }

        _musicSource.Play();
        float target = masterVolume * musicVolume;
        for (float t = 0f; t < musicFadeDuration; t += Time.unscaledDeltaTime)
        {
            _musicSource.volume = Mathf.Lerp(0f, target, t / musicFadeDuration);
            yield return null;
        }
        _musicSource.volume = target;
    }
}