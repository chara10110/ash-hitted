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
    [SerializeField] private AudioClip[] _hitSounds;
    [SerializeField] private AudioClip _scoreTickSound;
    [SerializeField] private AudioClip[] _lobbyEnterSfx;
    [SerializeField] private AudioClip _stanceCardSound;
    [SerializeField] private AudioClip _shieldBlockSound;
    [SerializeField] private AudioClip _cursorClickSound;

    [Header("Theme Music")]
    [SerializeField] private AudioClip _ubwMusicClip;
    [SerializeField] private float _themeFadeDuration = 1.5f;

    [Header("Mix Settings")]
    [SerializeField] private float _musicVolume = 0.5f;
    [SerializeField] private float _sfxVolume = 0.7f;
    [SerializeField] private float _crossfadeDuration = 1.2f;
    [SerializeField] private float _switchDelay = 2f;

    public static float SwitchDelay => Instance != null ? Instance._switchDelay : 0f;

    /// <summary>新曲目开始播放时触发，参数为正在播放的 AudioClip。</summary>
    public static event System.Action<AudioClip> TrackChanged;

    private AudioClip _currentClip;

    /// <summary>当前曲目（最近一次开始播放的 AudioClip）。</summary>
    public AudioClip CurrentClip => _currentClip;

    public AudioClip DrawCardSound => _drawCardSound;
    public AudioClip PlayCardSound => _playCardSound;
    public AudioClip StanceCardSound => _stanceCardSound;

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
    private bool _bgmEnabled = true;

    private const string BGMEnabledKey = "BGMEnabled";
    private const string FullscreenKey = "Fullscreen";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    public static bool IsBGMEnabled
    {
        get => PlayerPrefs.GetInt(BGMEnabledKey, 1) == 1;
    }

    public static bool IsFullscreen
    {
        get => PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
    }

    public static float MusicVolume
    {
        get => Instance != null ? Instance._musicVolume : PlayerPrefs.GetFloat(MusicVolumeKey, 0.5f);
    }

    public static float SFXVolume
    {
        get => Instance != null ? Instance._sfxVolume : PlayerPrefs.GetFloat(SFXVolumeKey, 0.7f);
    }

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
        _musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, _musicVolume);
        if (_musicVolume <= 0f)
        {
            _musicVolume = 0.5f;
            PlayerPrefs.SetFloat(MusicVolumeKey, _musicVolume);
        }
        _sfxVolume = PlayerPrefs.GetFloat(SFXVolumeKey, _sfxVolume);
        SetupAudioSources();
        ApplyBGMState();
        ApplyFullscreenState();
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
        NotifyTrackChanged(newClip);

        float elapsed = 0f;
        while (elapsed < _crossfadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _crossfadeDuration;
            float vol = _bgmEnabled ? _musicVolume : 0f;
            oldSource.volume = Mathf.Lerp(vol, 0f, t);
            newSource.volume = Mathf.Lerp(0f, vol, t);
            yield return null;
        }

        float finalVol = _bgmEnabled ? _musicVolume : 0f;
        oldSource.Stop();
        oldSource.volume = 0f;
        oldSource.clip = null;
        newSource.volume = finalVol;
        _usingSourceA = !_usingSourceA;
    }

    private void NotifyTrackChanged(AudioClip clip)
    {
        if (clip == null) return;
        _currentClip = clip;
        TrackChanged?.Invoke(clip);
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

    public static void PlayHitSFX(float volume = -1f)
    {
        PlayRandomSFX(Instance?._hitSounds, volume);
    }

    public static void PlayScoreTick()
    {
        PlaySFX(Instance?._scoreTickSound);
    }

    public static void PlayStanceCardSFX()
    {
        PlaySFX(Instance?._stanceCardSound);
    }

    public static void PlayShieldBlockSFX()
    {
        PlaySFX(Instance?._shieldBlockSound);
    }

    public static void PlayCursorClick()
    {
        PlaySFX(Instance?._cursorClickSound);
    }

    public static void SetBGMEnabled(bool enabled)
    {
        var inst = Instance;
        if (inst == null) return;
        PlayerPrefs.SetInt(BGMEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
        inst._bgmEnabled = enabled;
        inst.StopAudioCoroutines();
        inst.ApplyBGMVolume();
    }

    public static void SetFullscreen(bool fullscreen)
    {
        Screen.fullScreen = fullscreen;
        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetMusicVolume(float volume)
    {
        var inst = Instance;
        if (inst == null) return;
        volume = Mathf.Clamp01(volume);
        inst._musicVolume = volume;
        PlayerPrefs.SetFloat(MusicVolumeKey, volume);
        PlayerPrefs.Save();
        inst.StopAudioCoroutines();
        inst.ApplyBGMVolume();
    }

    public static void SetSFXVolume(float volume)
    {
        var inst = Instance;
        if (inst == null) return;
        volume = Mathf.Clamp01(volume);
        inst._sfxVolume = volume;
        PlayerPrefs.SetFloat(SFXVolumeKey, volume);
        PlayerPrefs.Save();
        if (inst._sfxSource != null)
            inst._sfxSource.volume = volume;
    }

    private void StopAudioCoroutines()
    {
        if (_crossfadeCoroutine != null)
        {
            StopCoroutine(_crossfadeCoroutine);
            _crossfadeCoroutine = null;
        }
        if (_themeCoroutine != null)
        {
            StopCoroutine(_themeCoroutine);
            _themeCoroutine = null;
        }
        if (_fadeMusicInCoroutine != null)
        {
            StopCoroutine(_fadeMusicInCoroutine);
            _fadeMusicInCoroutine = null;
        }
    }

    private void ApplyBGMState()
    {
        _bgmEnabled = IsBGMEnabled;
        ApplyBGMVolume();
    }

    private void ApplyFullscreenState()
    {
        Screen.fullScreen = IsFullscreen;
    }

    private void ApplyBGMVolume()
    {
        float vol = _bgmEnabled ? _musicVolume : 0f;
        _sourceA.volume = _sourceA.isPlaying ? vol : 0f;
        _sourceB.volume = _sourceB.isPlaying ? vol : 0f;
        _themeSource.volume = _themeSource.isPlaying ? vol : 0f;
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

    public static void StopAllMusic()
    {
        var inst = Instance;
        if (inst == null) return;
        if (inst._crossfadeCoroutine != null)
        {
            inst.StopCoroutine(inst._crossfadeCoroutine);
            inst._crossfadeCoroutine = null;
        }
        if (inst._themeCoroutine != null)
        {
            inst.StopCoroutine(inst._themeCoroutine);
            inst._themeCoroutine = null;
        }
        if (inst._fadeMusicInCoroutine != null)
        {
            inst.StopCoroutine(inst._fadeMusicInCoroutine);
            inst._fadeMusicInCoroutine = null;
        }
        inst._sourceA.Stop();
        inst._sourceA.volume = 0f;
        inst._sourceA.clip = null;
        inst._sourceB.Stop();
        inst._sourceB.volume = 0f;
        inst._sourceB.clip = null;
        inst._themeSource.Stop();
        inst._themeSource.volume = 0f;
        inst._themeSource.clip = null;
        inst._currentClip = null;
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
            float targetVol = _bgmEnabled ? _musicVolume : 0f;
            active.volume = Mathf.Lerp(startVol, targetVol, t);
            yield return null;
        }

        active.volume = _bgmEnabled ? _musicVolume : 0f;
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
            float vol = _bgmEnabled ? _musicVolume : 0f;
            activeSource.volume = Mathf.Lerp(vol, 0f, t);
            yield return null;
        }
        activeSource.volume = 0f;

        _themeSource.clip = clip;
        _themeSource.volume = 0f;
        _themeSource.Play();
        NotifyTrackChanged(clip);

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            _themeSource.volume = Mathf.Lerp(0f, _bgmEnabled ? _musicVolume : 0f, t);
            yield return null;
        }
        _themeSource.volume = _bgmEnabled ? _musicVolume : 0f;

        yield return new WaitForSeconds(clip.length);

        float themeVol = _bgmEnabled ? _musicVolume : 0f;
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            _themeSource.volume = Mathf.Lerp(themeVol, 0f, t);
            yield return null;
        }
        _themeSource.Stop();
        _themeSource.volume = 0f;

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            activeSource.volume = Mathf.Lerp(0f, _bgmEnabled ? _musicVolume : 0f, t);
            yield return null;
        }
        activeSource.volume = _bgmEnabled ? _musicVolume : 0f;
        if (activeSource.clip != null)
            NotifyTrackChanged(activeSource.clip);
    }
}
