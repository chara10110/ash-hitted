using System;
using System.Collections;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using UnityEngine.Networking;

public class AutoUpdater : MonoBehaviour
{
    [SerializeField] private string _versionUrl = "https://raw.githubusercontent.com/chara10110/b001-update/main/version.json";

    public event Action<VersionCheckResult> OnCheckComplete;
    public event Action<float> OnDownloadProgress;
    public event Action<string> OnDownloadComplete;
    public event Action<string> OnError;

    private bool _isChecking;
    private bool _isDownloading;

    public bool IsChecking => _isChecking;
    public bool IsDownloading => _isDownloading;
    public string VersionUrl { get => _versionUrl; set => _versionUrl = value; }

    public void CheckForClientUpdate(string currentVersion)
    {
        if (_isChecking) return;
        StartCoroutine(CheckUpdateRoutine(currentVersion, true));
    }

    public void CheckForServerUpdate(string currentVersion)
    {
        if (_isChecking) return;
        StartCoroutine(CheckUpdateRoutine(currentVersion, false));
    }

    public void DownloadUpdate(string downloadUrl, string fileName)
    {
        if (_isDownloading) return;
        string savePath = Path.Combine(Application.persistentDataPath, "updates", fileName);
        StartCoroutine(DownloadUpdateRoutine(downloadUrl, savePath));
    }

    private IEnumerator CheckUpdateRoutine(string currentVersion, bool checkClient)
    {
        _isChecking = true;
        Debug.Log($"[AutoUpdater] 正在检查更新... 当前版本: {currentVersion}");

        using (var request = UnityWebRequest.Get(_versionUrl))
        {
            request.timeout = 15;
            request.SetRequestHeader("Accept", "application/json");
            request.SetRequestHeader("User-Agent", "Unity-AutoUpdater");
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"[AutoUpdater] 检查更新失败: {request.error}");
                OnError?.Invoke($"检查更新失败: {request.error}");
                _isChecking = false;
                yield break;
            }

            string responseText = request.downloadHandler.text;
            responseText = responseText.Trim().TrimStart('\uFEFF', '\u200B', '\u00EF', '\u00BB', '\u00BF');
            Debug.Log($"[AutoUpdater] 收到响应({responseText.Length}): {responseText}");
            VersionCheckResult result = null;

            try
            {
                string jsonText = responseText;
                if (responseText.Contains("\"raw_content\""))
                {
                    var wrapper = JsonUtility.FromJson<RawContentWrapper>(responseText);
                    if (wrapper != null && !string.IsNullOrEmpty(wrapper.raw_content))
                        jsonText = wrapper.raw_content;
                }

                var remoteInfo = JsonUtility.FromJson<RemoteVersionData>(jsonText);
                VersionEntry entry = checkClient ? remoteInfo.client : remoteInfo.server;

                if (entry == null || string.IsNullOrEmpty(entry.version))
                {
                    OnError?.Invoke("版本信息格式错误");
                    _isChecking = false;
                    yield break;
                }

                bool hasUpdate = CompareVersions(entry.version, currentVersion) > 0;
                string platformUrl = GetPlatformDownloadUrl(entry);

                result = new VersionCheckResult
                {
                    HasUpdate = hasUpdate,
                    CurrentVersion = currentVersion,
                    RemoteVersion = entry.version,
                    DownloadUrl = platformUrl,
                    ReleaseNotes = entry.releaseNotes,
                    IsStoreRedirect = IsMobile() && !string.IsNullOrEmpty(GetStoreUrl(entry))
                };

                Debug.Log($"[AutoUpdater] 远程版本: {entry.version}, 本地版本: {currentVersion}, 需要更新: {hasUpdate}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[AutoUpdater] 解析版本信息失败: {e.Message}");
                OnError?.Invoke($"解析版本信息失败: {e.Message}");
                _isChecking = false;
                yield break;
            }

            OnCheckComplete?.Invoke(result);
        }

        _isChecking = false;
    }

    private string GetPlatformDownloadUrl(VersionEntry entry)
    {
        string url;
#if UNITY_ANDROID
        url = !string.IsNullOrEmpty(entry.androidApkUrl) && entry.androidApkUrl != "none" ? entry.androidApkUrl : entry.downloadUrl;
#elif UNITY_IOS
        url = !string.IsNullOrEmpty(entry.iosStoreUrl) && entry.iosStoreUrl != "none" ? entry.iosStoreUrl : entry.downloadUrl;
#else
        url = entry.downloadUrl;
#endif
        return url;
    }

    private string GetStoreUrl(VersionEntry entry)
    {
        string url;
#if UNITY_ANDROID
        url = entry.androidApkUrl;
#elif UNITY_IOS
        url = entry.iosStoreUrl;
#else
        url = null;
#endif
        return url == "none" ? null : url;
    }

    public static bool IsMobile()
    {
#if UNITY_ANDROID || UNITY_IOS
        return true;
#else
        return false;
#endif
    }

    private IEnumerator DownloadUpdateRoutine(string downloadUrl, string savePath)
    {
        _isDownloading = true;
        Debug.Log($"[AutoUpdater] 开始下载更新: {downloadUrl}");

        using (var request = UnityWebRequest.Get(downloadUrl))
        {
            request.timeout = 600;
            var operation = request.SendWebRequest();

            while (!operation.isDone)
            {
                OnDownloadProgress?.Invoke(request.downloadProgress);
                yield return null;
            }

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[AutoUpdater] 下载失败: {request.error}");
                OnError?.Invoke($"下载失败: {request.error}");
                _isDownloading = false;
                yield break;
            }

            try
            {
                string dir = Path.GetDirectoryName(savePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllBytes(savePath, request.downloadHandler.data);
                Debug.Log($"[AutoUpdater] 下载完成: {savePath}");
                OnDownloadComplete?.Invoke(savePath);
            }
            catch (Exception e)
            {
                Debug.LogError($"[AutoUpdater] 保存文件失败: {e.Message}");
                OnError?.Invoke($"保存文件失败: {e.Message}");
            }
        }

        _isDownloading = false;
    }

    public static void InstallUpdate(string filePath)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        InstallApk(filePath);
#elif UNITY_IOS && !UNITY_EDITOR
        Debug.Log("[AutoUpdater] iOS 请通过 App Store 更新");
#else
        OpenFileLocation(filePath);
#endif
    }

    public static void OpenStoreUrl(string url)
    {
        if (string.IsNullOrEmpty(url)) return;
        try
        {
            Application.OpenURL(url);
        }
        catch (Exception e)
        {
            Debug.LogError($"[AutoUpdater] 打开商店链接失败: {e.Message}");
        }
    }

    private static void InstallApk(string apkPath)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var intent = new AndroidJavaObject("android.content.Intent"))
            {
                intent.Call<AndroidJavaObject>("setAction", "android.intent.action.VIEW");

                using (var file = new AndroidJavaObject("java.io.File", apkPath))
                using (var uriClass = new AndroidJavaClass("android.net.Uri"))
                using (var uri = uriClass.CallStatic<AndroidJavaObject>("fromFile", file))
                {
                    intent.Call<AndroidJavaObject>("setDataAndType", uri, "application/vnd.android.package-archive");
                    intent.Call<AndroidJavaObject>("setFlags", 0x10000000);
                    currentActivity.Call("startActivity", intent);
                }
            }
            Debug.Log("[AutoUpdater] 正在启动 APK 安装...");
        }
        catch (Exception e)
        {
            Debug.LogError($"[AutoUpdater] APK 安装失败: {e.Message}");
        }
#endif
    }

    public static int CompareVersions(string remote, string local)
    {
        int[] r = ParseVersion(remote);
        int[] l = ParseVersion(local);
        for (int i = 0; i < 4; i++)
        {
            if (r[i] > l[i]) return 1;
            if (r[i] < l[i]) return -1;
        }
        return 0;
    }

    private static int[] ParseVersion(string version)
    {
        int[] result = new int[4];
        if (string.IsNullOrEmpty(version)) return result;
        string[] parts = version.Split('.');
        for (int i = 0; i < 4 && i < parts.Length; i++)
            int.TryParse(parts[i], out result[i]);
        return result;
    }

    public static void OpenFileLocation(string filePath)
    {
        try
        {
#if UNITY_STANDALONE_WIN
            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
            {
                System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{filePath}\"");
            }
#elif UNITY_STANDALONE_OSX
            System.Diagnostics.Process.Start("open", $"-R \"{filePath}\"");
#else
            Debug.Log($"[AutoUpdater] 文件已保存到: {filePath}");
#endif
        }
        catch (Exception e)
        {
            Debug.LogError($"[AutoUpdater] 打开文件位置失败: {e.Message}");
        }
    }

    public static void RunInstaller(string filePath)
    {
        try
        {
            if (!File.Exists(filePath)) return;

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            if (ext == ".zip")
            {
                ExtractAndApplyUpdate(filePath);
                return;
            }
            System.Diagnostics.Process.Start(filePath);
            Application.Quit();
#elif UNITY_STANDALONE_OSX && !UNITY_EDITOR
            System.Diagnostics.Process.Start(filePath);
            Application.Quit();
#else
            InstallUpdate(filePath);
#endif
        }
        catch (Exception e)
        {
            Debug.LogError($"[AutoUpdater] 运行安装程序失败: {e.Message}");
        }
    }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    private static void ExtractAndApplyUpdate(string zipPath)
    {
        string gameRoot = Path.GetDirectoryName(Application.dataPath);
        string gameExe = Path.Combine(gameRoot, Application.productName + ".exe");
        string stagingDir = Path.Combine(Application.persistentDataPath, "updates", "staging");

        Debug.Log($"[AutoUpdater] 正在解压更新包...");

        try
        {
            if (Directory.Exists(stagingDir))
                Directory.Delete(stagingDir, true);
            ZipFile.ExtractToDirectory(zipPath, stagingDir);
        }
        catch (Exception e)
        {
            Debug.LogError($"[AutoUpdater] 解压失败: {e.Message}");
            return;
        }

        Debug.Log($"[AutoUpdater] 解压完成，创建安装脚本...");

        string batPath = Path.Combine(Path.GetTempPath(), "b001_update.bat");
        string batContent =
            "@echo off\r\n" +
            "chcp 65001 >nul\r\n" +
            "echo 正在安装更新...\r\n" +
            "timeout /t 2 /nobreak >nul\r\n" +
            $"xcopy /Y /E /Q \"{stagingDir}\\*\" \"{gameRoot}\\\" >nul\r\n" +
            "if errorlevel 1 (\r\n" +
            "  echo 安装失败，请手动解压更新包。\r\n" +
            "  pause\r\n" +
            "  exit /b 1\r\n" +
            ")\r\n" +
            $"rmdir /S /Q \"{stagingDir}\"\r\n" +
            $"del /F /Q \"{zipPath}\"\r\n" +
            $"echo 更新完成，正在启动游戏...\r\n" +
            $"start \"\" \"{gameExe}\"\r\n" +
            "del \"%~f0\"\r\n";

        File.WriteAllText(batPath, batContent, System.Text.Encoding.UTF8);

        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = batPath,
                UseShellExecute = true,
                CreateNoWindow = true
            });
        }
        catch (Exception e)
        {
            Debug.LogError($"[AutoUpdater] 启动安装脚本失败: {e.Message}");
            return;
        }

        Debug.Log("[AutoUpdater] 安装脚本已启动");
        Application.Quit();
    }
#endif
}

[Serializable]
public class RemoteVersionData
{
    public VersionEntry client;
    public VersionEntry server;
}

[Serializable]
public class VersionEntry
{
    public string version;
    public string downloadUrl;
    public string androidApkUrl;
    public string iosStoreUrl;
    public string releaseNotes;
}

public class VersionCheckResult
{
    public bool HasUpdate;
    public string CurrentVersion;
    public string RemoteVersion;
    public string DownloadUrl;
    public string ReleaseNotes;
    public bool IsStoreRedirect;
}

[Serializable]
public class RawContentWrapper
{
    public string raw_content;
}