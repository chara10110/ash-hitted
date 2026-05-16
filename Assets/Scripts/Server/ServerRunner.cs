using UnityEngine;

public class ServerRunner : MonoBehaviour
{
    [SerializeField] private int _port = 8888;

    private Server _server;

    private void Awake()
    {
        _server = gameObject.AddComponent<Server>();
        _server.Port = _port;
        _server.OnServerStarted += () => Debug.Log("[ServerRunner] 服务器已启动");
        _server.OnServerStopped += () => Debug.Log("[ServerRunner] 服务器已停止");
        _server.OnPlayerLogin += (id, name) => Debug.Log($"[ServerRunner] 玩家登录: {name}(id={id})");
        _server.OnPlayerLogout += (id, name) => Debug.Log($"[ServerRunner] 玩家离线: {name}(id={id})");
    }

    private void Start()
    {
        _server.StartServer();
    }

    private void OnDestroy()
    {
        _server?.StopServer();
    }

    private void OnApplicationQuit()
    {
        _server?.StopServer();
    }
}
