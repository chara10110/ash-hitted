using System;

[Serializable]
public class PlayerAccount
{
    public string account;
    public string password;
    public int playerId;
    public string playerName;
    public IronConfig ironConfig;

    public PlayerAccount(string account, string password, int playerId, string playerName = null)
    {
        this.account = account;
        this.password = password;
        this.playerId = playerId;
        this.playerName = string.IsNullOrEmpty(playerName) ? account : playerName;
    }
}
