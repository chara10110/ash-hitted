using UnityEngine;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] private AudioClip _loginMusic;
    [SerializeField] private AudioClip _mainMusic;
    [SerializeField] private AudioClip _lobbyMusic;
    [SerializeField] private AudioClip[] _gameMusicClips;
    [SerializeField] private AudioClip[] _midGameMusicClips;
    [SerializeField] private AudioClip[] _lateGameMusicClips;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip _drawCardSound;
    [SerializeField] private AudioClip _playCardSound;
    [SerializeField] private AudioClip _buttonClickSound;
    [SerializeField] private AudioClip _turnStartSound;
    [SerializeField] private AudioClip[] _lobbyEnterSfx;

    [Header("Theme Music")]
    [SerializeField] private AudioClip _ubwMusicClip;
    [SerializeField] private float _themeFadeDuration = 1.5f;

    [Header("Mix Settings")]
    [SerializeField] private float _musicVolume = 0.5f;
    [SerializeField] private float _sfxVolume = 0.7f;
    [SerializeField] private float _crossfadeDuration = 1.2f;
    [SerializeField] private float _switchDelay = 2f;

    public static float SwitchDelay => Instance != null ? Instance._switchDelay : 0f;

    public AudioClip DrawCardSound => _drawCardSound;
    public AudioClip PlayCardSound => _playCardSound;

    private static AudioManager _instance;

    private AudioSource _sourceA;
    private AudioSource _sourceB;
    private AudioSource _sfxSource;
    private AudioSource _themeSource;
    private bool _usingSourceA = true;

    private Coroutine _crossfadeCoroutine;
    private Coroutine _themeCoroutine;
    private Coroutine _fadeMusicInCoroutine;
    private int _bgmSeriesIndex;

    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindObjectOfType<AudioManager>();
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        SetupAudioSources();
    }

    private void SetupAudioSources()
    {
        _sourceA = gameObject.AddComponent<AudioSource>();
        _sourceA.loop = true;
        _sourceA.playOnAwake = false;
        _sourceA.volume = 0f;
        _sourceA.spatialBlend = 0f;

        _sourceB = gameObject.AddComponent<AudioSource>();
        _sourceB.loop = true;
        _sourceB.playOnAwake = false;
        _sourceB.volume = 0f;
        _sourceB.spatialBlend = 0f;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.playOnAwake = false;
        _sfxSource.volume = _sfxVolume;
        _sfxSource.spatialBlend = 0f;

        _themeSource = gameObject.AddComponent<AudioSource>();
        _themeSource.loop = false;
        _themeSource.playOnAwake = false;
        _themeSource.volume = 0f;
        _themeSource.spatialBlend = 0f;
    }

    private AudioSource GetInactiveSource()
    {
        return _usingSourceA ? _sourceB : _sourceA;
    }

    private AudioSource GetActiveSource()
    {
        return _usingSourceA ? _sourceA : _sourceB;
    }

    private void CrossfadeTo(AudioClip clip, float delay = 0f)
    {
        if (clip == null) return;
        if (_crossfadeCoroutine != null)
            StopCoroutine(_crossfadeCoroutine);
        if (_themeCoroutine != null)
        {
            StopCoroutine(_themeCoroutine);
            _themeCoroutine = null;
            _themeSource.Stop();
            _themeSource.volume = 0f;
        }

        _crossfadeCoroutine = StartCoroutine(delay > 0f ? DelayedCrossfadeRoutine(clip, delay) : CrossfadeRoutine(clip));
    }

    private IEnumerator DelayedCrossfadeRoutine(AudioClip clip, float delay)
    {
        yield return new WaitForSeconds(delay);
        yield return CrossfadeRoutine(clip);
    }

    private IEnumerator CrossfadeRoutine(AudioClip newClip)
    {
        var oldSource = GetActiveSource();
        var newSource = GetInactiveSource();

        newSource.clip = newClip;
        newSource.volume = 0f;
        newSource.Play();

        float elapsed = 0f;
        while (elapsed < _crossfadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _crossfadeDuration;
            oldSource.volume = Mathf.Lerp(_musicVolume, 0f, t);
            newSource.volume = Mathf.Lerp(0f, _musicVolume, t);
            yield return null;
        }

        oldSource.Stop();
        oldSource.volume = 0f;
        oldSource.clip = null;
        newSource.volume = _musicVolume;
        _usingSourceA = !_usingSourceA;
    }

    public static void PlayLoginMusic(float delay = 0f)
    {
        var inst = Instance;
        if (inst == null || inst._loginMusic == null) return;
        inst.CrossfadeTo(inst._loginMusic, delay);
    }

    public static void PlayMainMusic(float delay = 0f)
    {
        var inst = Instance;
        if (inst == null || inst._mainMusic == null) return;
        inst.CrossfadeTo(inst._mainMusic, delay);
    }

    public static void PlayLobbyMusic(float delay = 0f)
    {
        var inst = Instance;
        if (inst == null || inst._lobbyMusic == null) return;
        inst.CrossfadeTo(inst._lobbyMusic, delay);
    }

    public static void PlayGameMusic(float delay = 0f)
    {
        var inst = Instance;
        if (inst == null || inst._gameMusicClips == null || inst._gameMusicClips.Length == 0) return;
        inst._bgmSeriesIndex = Random.Range(0, inst._gameMusicClips.Length);
        var clip = inst._gameMusicClips[inst._bgmSeriesIndex];
        if (clip == null) return;
        inst.CrossfadeTo(clip, delay);
    }

    public static void PlaySituationMusic(int situation, float delay = 0f)
    {
        var inst = Instance;
        if (inst == null) return;
        AudioClip[] clips = null;
        switch (situation)
        {
            case (int)GameSituation.EarlyGame:
                clips = inst._gameMusicClips;
                break;
            case (int)GameSituation.MidGame:
                clips = inst._midGameMusicClips;
                break;
            case (int)GameSituation.LateGame:
                clips = inst._lateGameMusicClips;
                break;
        }
        if (clips == null || clips.Length == 0) return;
        int idx = inst._bgmSeriesIndex;
        if (idx < 0 || idx >= clips.Length) idx = 0;
        var clip = clips[idx];
        if (clip == null) return;
        inst.CrossfadeTo(clip, delay);
    }

    public static void PlaySFX(AudioClip clip, float volume = -1f)
    {
        var inst = Instance;
        if (inst == null || inst._sfxSource == null || clip == null) return;

        float vol = volume >= 0f ? volume : inst._sfxVolume;
        inst._sfxSource.PlayOneShot(clip, vol);
    }

    public static void PlayRandomSFX(AudioClip[] clips, float volume = -1f)
    {
        if (clips == null || clips.Length == 0) return;
        PlaySFX(clips[Random.Range(0, clips.Length)], volume);
    }

    public static void PlayLobbyEnterSFX()
    {
        PlayRandomSFX(Instance?._lobbyEnterSfx);
    }

    public static void PlayButtonClick()
    {
        PlaySFX(Instance?._buttonClickSound);
    }

    public static void PlayTurnStart()
    {
        PlaySFX(Instance?._turnStartSound);
    }

    public static void MuteMusicImmediate()
    {
        var inst = Instance;
        if (inst == null) return;
        inst._sourceA.volume = 0f;
        inst._sourceB.volume = 0f;
        if (inst._themeCoroutine != null)
        {
            inst.StopCoroutine(inst._themeCoroutine);
            inst._themeCoroutine = null;
        }
        inst._themeSource.Stop();
        inst._themeSource.volume = 0f;
    }

    public static void FadeMusicIn(float duration)
    {
        var inst = Instance;
        if (inst == null) return;
        if (inst._fadeMusicInCoroutine != null)
            inst.StopCoroutine(inst._fadeMusicInCoroutine);
        inst._fadeMusicInCoroutine = inst.StartCoroutine(inst.FadeMusicInRoutine(duration));
    }

    private IEnumerator FadeMusicInRoutine(float duration)
    {
        var active = GetActiveSource();
        float startVol = active.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            active.volume = Mathf.Lerp(startVol, _musicVolume, t);
            yield return null;
        }

        active.volume = _musicVolume;
    }

    public static void PlayUBWMusic()
    {
        var inst = Instance;
        if (inst == null || inst._ubwMusicClip == null) return;
        if (inst._themeCoroutine != null)
            inst.StopCoroutine(inst._themeCoroutine);
        inst._themeCoroutine = inst.StartCoroutine(inst.PlayThemeMusicRoutine(inst._ubwMusicClip, inst._themeFadeDuration));
    }

    private IEnumerator PlayThemeMusicRoutine(AudioClip clip, float fadeDuration)
    {
        var activeSource = GetActiveSource();

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            activeSource.volume = Mathf.Lerp(_musicVolume, 0f, t);
            yield return null;
        }
        activeSource.volume = 0f;

        _themeSource.clip = clip;
        _themeSource.volume = 0f;
        _themeSource.Play();

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            _themeSource.volume = Mathf.Lerp(0f, _musicVolume, t);
            yield return null;
        }
        _themeSource.volume = _musicVolume;

        yield return new WaitForSeconds(clip.length);

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            _themeSource.volume = Mathf.Lerp(_musicVolume, 0f, t);
            yield return null;
        }
        _themeSource.Stop();
        _themeSource.volume = 0f;

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            activeSource.volume = Mathf.Lerp(0f, _musicVolume, t);
            yield return null;
        }
        activeSource.volume = _musicVolume;
    }
}
