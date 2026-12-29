using UnityEngine;
using System;

[RequireComponent(typeof(Client))]
public class LoginController : MonoBehaviour
{
    [SerializeField] private bool _startServer = false;
    [SerializeField] private string _defaultIp = "175.27.167.249";
    [SerializeField] private int _defaultPort = 8888;

    private Client _client;
    private Server _server;

    public Client Client => _client;
    public Server Server => _server;

    public event Action OnConnectionReady;
    public event Action<bool, string, string> OnRegisterResult;
    public event Action<bool, string> OnAuthResult;
    public event Action<string> OnKickedIdle;

    private void Awake()
    {
        _client = GetComponent<Client>();

        if (_startServer)
        {
            _server = gameObject.AddComponent<Server>();
        }
    }

    private void Start()
    {
        if (_server != null)
        {
            _server.OnServerStarted += () => Debug.Log("[Login] 服务器已启动");
            _server.OnServerStopped += () => Debug.Log("[Login] 服务器已停止");
            _server.OnPlayerLogin += (id, name) => Debug.Log($"[Login] 玩家登录: {name}({id})");
            _server.OnPlayerLogout += (id, name) => Debug.Log($"[Login] 玩家离线: {name}({id})");
            _server.StartServer();
        }

        _client.OnConnected += HandleConnected;
        _client.OnDisconnected += HandleDisconnected;
        _client.OnRegisterResult += HandleRegisterResult;
        _client.OnLoginResult += HandleLoginResult;
        _client.OnKickedIdle += HandleKickedIdle;
    }

    private void OnDestroy()
    {
        if (_client != null)
        {
            _client.OnConnected -= HandleConnected;
            _client.OnDisconnected -= HandleDisconnected;
            _client.OnRegisterResult -= HandleRegisterResult;
            _client.OnLoginResult -= HandleLoginResult;
            _client.OnKickedIdle -= HandleKickedIdle;
        }
    }

    public void ConnectToServer(string ip, int port)
    {
        if (_client.IsConnected || _client.Connecting)
        {
            _client.Disconnect();
        }
        _client.Connect(ip, port);
    }

    public void ConnectToServer()
    {
        ConnectToServer(_defaultIp, _defaultPort);
    }

    public void RegisterAccount(string account, string password, string playerName)
    {
        _client.Register(account, password, playerName);
    }

    public void LoginAccount(string account, string password)
    {
        _client.Login(account, password);
    }

    private void HandleRegisterResult(bool success, string msg)
    {
        if (success)
        {
            Debug.Log($"[Login] 注册成功: {msg}");
        }
        else
        {
            Debug.Log($"[Login] 注册失败: {msg}");
        }
        OnRegisterResult?.Invoke(success, msg, "");
    }

    private void HandleLoginResult(bool success, int playerId, string playerName, string msg)
    {
        if (success)
        {
            Debug.Log($"[Login] 登录成功: {playerName}(id={playerId})");
            OnAuthResult?.Invoke(true, msg);
        }
        else
        {
            Debug.Log($"[Login] 登录失败: {msg}");
            OnAuthResult?.Invoke(false, msg);
        }
    }

    private void HandleConnected()
    {
        Debug.Log("[Login] 已连接服务器");
        OnConnectionReady?.Invoke();
    }

    private void HandleDisconnected()
    {
        Debug.Log("[Login] 已断开连接");
    }

    private void HandleKickedIdle(string reason)
    {
        Debug.Log($"[Login] 被踢出: {reason}");
        OnKickedIdle?.Invoke(reason);
    }

    public bool IsConnected => _client != null && _client.IsConnected;
    public bool IsLoggedIn => _client != null && _client.IsLoggedIn;
    public int PlayerId => _client != null ? _client.PlayerId : 0;
    public string PlayerName => _client != null ? _client.PlayerName : null;
}
