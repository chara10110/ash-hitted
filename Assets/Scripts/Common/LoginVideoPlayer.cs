using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

public class LoginVideoPlayer : MonoBehaviour
{
    [SerializeField] private VideoPlayer _videoPlayer;
    [SerializeField] private RawImage _targetRawImage;
    [SerializeField] private VideoClip[] _videoClips;
    [SerializeField] private Vector2 _resolution = new Vector2(1920, 1080);

    private bool _initialized;

    private void Awake()
    {
        SetupPlayer();
    }

    private void OnEnable()
    {
        if (!_initialized) return;
        PlayRandom();
    }

    private void SetupPlayer()
    {
        if (_videoPlayer == null)
            _videoPlayer = GetComponent<VideoPlayer>();

        if (_videoPlayer == null || _videoClips == null || _videoClips.Length == 0)
            return;

        if (_targetRawImage != null)
        {
            _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            _videoPlayer.audioOutputMode = VideoAudioOutputMode.None;

            var rt = new RenderTexture((int)_resolution.x, (int)_resolution.y, 0);
            _videoPlayer.targetTexture = rt;
            _targetRawImage.texture = rt;
        }

        _initialized = true;
        PlayRandom();
    }

    private void PlayRandom()
    {
        if (_videoClips == null || _videoClips.Length == 0) return;

        var clip = _videoClips[Random.Range(0, _videoClips.Length)];
        _videoPlayer.clip = clip;
        _videoPlayer.Play();
    }

    private void OnDestroy()
    {
        if (_videoPlayer != null && _videoPlayer.targetTexture != null)
            _videoPlayer.targetTexture.Release();
    }
}
