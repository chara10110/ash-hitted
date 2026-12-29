using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class AccountManager
{
    private readonly Dictionary<string, PlayerAccount> _accounts = new Dictionary<string, PlayerAccount>();
    private readonly Dictionary<int, PlayerAccount> _idToAccount = new Dictionary<int, PlayerAccount>();
    private readonly Dictionary<string, Server.ClientConnection> _loggedIn = new Dictionary<string, Server.ClientConnection>();
    private int _nextPlayerId = 1000;

    private readonly string _savePath;

    public AccountManager(string savePath = null)
    {
        _savePath = savePath ?? Path.Combine(Application.persistentDataPath, "accounts.json");
        LoadFromFile();
    }

    public bool Register(string account, string password, string playerName, out string error)
    {
        if (string.IsNullOrWhiteSpace(account) || account.Length < 2)
        {
            error = "账号至少需要2个字符";
            return false;
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 3)
        {
            error = "密码至少需要3个字符";
            return false;
        }

        if (_accounts.ContainsKey(account))
        {
            error = "账号已存在";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(playerName))
        {
            foreach (var existing in _accounts.Values)
            {
                if (existing.playerName == playerName)
                {
                    error = "昵称已存在";
                    return false;
                }
            }
        }

        var playerAccount = new PlayerAccount(account, password, _nextPlayerId++, playerName);
        _accounts[account] = playerAccount;
        _idToAccount[playerAccount.playerId] = playerAccount;

        SaveToFile();
        Debug.Log($"[AccountManager] Registered: {account} (id={playerAccount.playerId})");
        error = null;
        return true;
    }

    public bool Login(string account, string password, Server.ClientConnection connection, out PlayerAccount playerAccount, out string error)
    {
        playerAccount = null;

        if (!_accounts.TryGetValue(account, out playerAccount))
        {
            error = "账号不存在";
            return false;
        }

        if (playerAccount.password != password)
        {
            error = "密码错误";
            return false;
        }

        if (_loggedIn.ContainsKey(account))
        {
            KickOldConnection(account);
        }

        _loggedIn[account] = connection;
        connection.BindAccount(account, playerAccount.playerId);

        Debug.Log($"[AccountManager] Login: {account} (id={playerAccount.playerId})");
        error = null;
        return true;
    }

    public void Logout(string account)
    {
        if (_loggedIn.TryGetValue(account, out var conn))
        {
            conn.UnbindAccount();
            _loggedIn.Remove(account);
            Debug.Log($"[AccountManager] Logout: {account}");
        }
    }

    public void LogoutByConnection(Server.ClientConnection connection)
    {
        if (string.IsNullOrEmpty(connection.AccountName)) return;
        var accountName = connection.AccountName;
        _loggedIn.Remove(connection.AccountName);
        connection.UnbindAccount();
        Debug.Log($"[AccountManager] Logout by disconnect: {accountName}");
    }

    public bool IsLoggedIn(string account)
    {
        return _loggedIn.ContainsKey(account);
    }

    public PlayerAccount GetAccount(string account)
    {
        _accounts.TryGetValue(account, out var pa);
        return pa;
    }

    public PlayerAccount GetAccountById(int playerId)
    {
        _idToAccount.TryGetValue(playerId, out var pa);
        return pa;
    }

    public Server.ClientConnection GetConnection(string account)
    {
        _loggedIn.TryGetValue(account, out var conn);
        return conn;
    }

    public Server.ClientConnection GetConnectionById(int playerId)
    {
        var pa = GetAccountById(playerId);
        if (pa == null) return null;
        _loggedIn.TryGetValue(pa.account, out var conn);
        return conn;
    }

    public IEnumerable<PlayerAccount> AllAccounts => _accounts.Values;

    public void MarkTutorialComplete(string account)
    {
        if (!_accounts.TryGetValue(account, out var pa)) return;
        if (pa.hasCompletedTutorial) return;
        pa.hasCompletedTutorial = true;
        SaveToFile();
        Debug.Log($"[AccountManager] Tutorial completed: {account}");
    }

    public bool ChangePlayerName(string account, string newName, out string error)
    {
        if (string.IsNullOrWhiteSpace(newName) || newName.Length < 1)
        {
            error = "昵称不能为空";
            return false;
        }

        if (newName.Length > 12)
        {
            error = "昵称最多12个字符";
            return false;
        }

        if (!_accounts.TryGetValue(account, out var pa))
        {
            error = "账号不存在";
            return false;
        }

        pa.playerName = newName;
        SaveToFile();
        Debug.Log($"[AccountManager] Name changed: {account} -> {newName}");
        error = null;
        return true;
    }

    private void KickOldConnection(string account)
    {
        if (_loggedIn.TryGetValue(account, out var oldConn))
        {
            oldConn.UnbindAccount();
            Debug.Log($"[AccountManager] Kicked old session for: {account}");
        }
    }

    public void SaveToFile()
    {
        var list = new List<PlayerAccount>(_accounts.Values);
        var json = JsonUtility.ToJson(new AccountListWrapper { accounts = list }, true);
        File.WriteAllText(_savePath, json);
    }

    private void LoadFromFile()
    {
        if (!File.Exists(_savePath)) return;

        try
        {
            var json = File.ReadAllText(_savePath);
            var wrapper = JsonUtility.FromJson<AccountListWrapper>(json);
            if (wrapper?.accounts == null) return;

            foreach (var acc in wrapper.accounts)
            {
                if (acc.ironConfigs == null || acc.ironConfigs.Count == 0)
                    acc.ironConfigs = new List<IronConfig> { null, null, null, null };
                while (acc.ironConfigs.Count < 4)
                    acc.ironConfigs.Add(null);

                _accounts[acc.account] = acc;
                _idToAccount[acc.playerId] = acc;
                if (acc.playerId >= _nextPlayerId)
                {
                    _nextPlayerId = acc.playerId + 1;
                }
            }

            Debug.Log($"[AccountManager] Loaded {_accounts.Count} accounts from file");
        }
        catch
        {
            Debug.LogWarning("[AccountManager] Failed to load accounts file, starting fresh");
        }
    }

    [System.Serializable]
    private class AccountListWrapper
    {
        public List<PlayerAccount> accounts;
    }
}
