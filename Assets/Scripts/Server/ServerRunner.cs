using UnityEngine;
using System.Collections;

public class ServerRunner : MonoBehaviour
{
    [SerializeField] private int _port = 8888;
    [SerializeField] private string _updateVersionUrl = "https://raw.githubusercontent.com/chara10110/b001-update/main/version.json";

    private Server _server;
    private AutoUpdater _autoUpdater;

    private void Awake()
    {
        _server = gameObject.AddComponent<Server>();
        _server.Port = _port;
        _server.OnServerStarted += () => Debug.Log("[ServerRunner] 服务器已启动");
        _server.OnServerStopped += () => Debug.Log("[ServerRunner] 服务器已停止");
        _server.OnPlayerLogin += (id, name) => Debug.Log($"[ServerRunner] 玩家登录: {name}(id={id})");
        _server.OnPlayerLogout += (id, name) => Debug.Log($"[ServerRunner] 玩家离线: {name}(id={id})");

        _autoUpdater = gameObject.AddComponent<AutoUpdater>();
        if (!string.IsNullOrEmpty(_updateVersionUrl))
            _autoUpdater.VersionUrl = _updateVersionUrl;
    }

    private void Start()
    {
        _server.StartServer();
        StartCoroutine(CheckUpdateRoutine());
    }

    private IEnumerator CheckUpdateRoutine()
    {
        yield return new WaitForSeconds(1f);

        if (_autoUpdater == null) yield break;

        _autoUpdater.OnCheckComplete += OnUpdateCheckComplete;
        _autoUpdater.OnDownloadProgress += OnUpdateDownloadProgress;
        _autoUpdater.OnDownloadComplete += OnUpdateDownloadComplete;
        _autoUpdater.OnError += OnUpdateError;

        string currentVersion = Application.version;
        Debug.Log($"[ServerRunner] 检查服务端更新, 当前版本: {currentVersion}");
        _autoUpdater.CheckForServerUpdate(currentVersion);
    }

    private void OnUpdateCheckComplete(VersionCheckResult result)
    {
        if (!result.HasUpdate)
        {
            Debug.Log("[ServerRunner] 服务端已是最新版本");
            return;
        }

        Debug.Log($"[ServerRunner] 发现服务端新版本: {result.RemoteVersion}, 当前版本: {result.CurrentVersion}");
        if (!string.IsNullOrEmpty(result.ReleaseNotes))
            Debug.Log($"[ServerRunner] 更新说明: {result.ReleaseNotes}");

        if (!string.IsNullOrEmpty(result.DownloadUrl))
        {
            Debug.Log("[ServerRunner] 开始自动下载服务端更新...");
            string fileName = $"server_update_v{result.RemoteVersion}.zip";
            _autoUpdater.DownloadUpdate(result.DownloadUrl, fileName);
        }
    }

    private void OnUpdateDownloadProgress(float progress)
    {
        int percent = Mathf.RoundToInt(progress * 100f);
        Debug.Log($"[ServerRunner] 服务端更新下载进度: {percent}%");
    }

    private void OnUpdateDownloadComplete(string filePath)
    {
        Debug.Log($"[ServerRunner] 服务端更新下载完成: {filePath}");
        Debug.Log("[ServerRunner] 请手动替换服务端文件后重启服务器");
    }

    private void OnUpdateError(string error)
    {
        Debug.LogWarning($"[ServerRunner] 更新检查错误: {error}");
    }

    private void OnDestroy()
    {
        _server?.StopServer();
        if (_autoUpdater != null)
        {
            _autoUpdater.OnCheckComplete -= OnUpdateCheckComplete;
            _autoUpdater.OnDownloadProgress -= OnUpdateDownloadProgress;
            _autoUpdater.OnDownloadComplete -= OnUpdateDownloadComplete;
            _autoUpdater.OnError -= OnUpdateError;
        }
    }

    private void OnApplicationQuit()
    {
        _server?.StopServer();
    }
}
