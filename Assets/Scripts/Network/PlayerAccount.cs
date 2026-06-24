using System;
using System.Collections.Generic;

[Serializable]
public class PlayerAccount
{
    public string account;
    public string password;
    public int playerId;
    public string playerName;
    public List<IronConfig> ironConfigs;
    public int lastSelectedConfigIndex;
    public bool hasCompletedTutorial;

    public PlayerAccount(string account, string password, int playerId, string playerName = null)
    {
        this.account = account;
        this.password = password;
        this.playerId = playerId;
        this.playerName = string.IsNullOrEmpty(playerName) ? account : playerName;
        this.ironConfigs = new List<IronConfig> { null, null, null, null };
    }
}
