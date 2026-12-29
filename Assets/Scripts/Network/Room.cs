using System;
using System.Collections.Generic;

public partial class Server
{
    [Serializable]
    public class RoomListWrapper
    {
        public List<RoomInfo> rooms;
    }

    [Serializable]
    private class RoomUpdateData
    {
        public List<string> playerNames;
        public List<string> spectatorNames;
    }

    [Serializable]
    private class ReadyStatusData
    {
        public List<string> playerNames;
        public List<bool> readyStates;
    }

    public class Room
    {
        public int roomId;
        public string roomName;
        public string hostName;
        public int maxPlayers = 4;
        private readonly List<ClientConnection> _players = new List<ClientConnection>();
        private readonly List<ClientConnection> _spectators = new List<ClientConnection>();
        private readonly Dictionary<string, bool> _readyStatus = new Dictionary<string, bool>();

        public Room(int roomId, string roomName, ClientConnection host)
        {
            this.roomId = roomId;
            this.roomName = roomName;
            this.hostName = host.AccountName;
            _players.Add(host);
        }

        public bool AddPlayer(ClientConnection connection)
        {
            if (_players.Count >= maxPlayers) return false;
            _players.RemoveAll(p => p == null || p.AccountName == connection.AccountName);
            _players.Add(connection);
            return true;
        }

        public void RemovePlayer(ClientConnection connection)
        {
            _players.RemoveAll(p => p.AccountName == connection.AccountName);
            _readyStatus.Remove(connection.AccountName);
        }

        public void AddSpectator(ClientConnection connection)
        {
            _spectators.RemoveAll(s => s == null || s.AccountName == connection.AccountName);
            _spectators.Add(connection);
        }

        public void RemoveSpectator(ClientConnection connection)
        {
            _spectators.RemoveAll(s => s.AccountName == connection.AccountName);
        }

        public int GetPlayerCount() => _players.Count;
        public int GetSpectatorCount() => _spectators.Count;

        public bool HasPlayer(int playerId)
        {
            foreach (var p in _players)
            {
                if (p != null && p.PlayerId == playerId) return true;
            }
            return false;
        }

        public List<int> GetPlayerIds()
        {
            var ids = new List<int>();
            foreach (var p in _players)
            {
                if (p != null && p.IsLoggedIn) ids.Add(p.PlayerId);
            }
            return ids;
        }

        public List<int> GetSpectatorIds()
        {
            var ids = new List<int>();
            foreach (var s in _spectators)
            {
                if (s != null && s.IsLoggedIn) ids.Add(s.PlayerId);
            }
            return ids;
        }

        public List<string> GetPlayerNames()
        {
            var names = new List<string>();
            foreach (var p in _players)
            {
                if (p != null) names.Add(p.AccountName);
            }
            return names;
        }

        public void SendToPlayers(string jsonMessage, ClientConnection exclude = null)
        {
            foreach (var p in _players)
            {
                if (p != null && p != exclude && p.IsLoggedIn)
                    p.Send(jsonMessage);
            }
        }

        public void AssignNewHost()
        {
            if (_players.Count > 0)
            {
                hostName = _players[0].AccountName;
            }
        }

        public void ResetReady() => _readyStatus.Clear();

        public void SetReady(string playerName, bool ready)
        {
            _readyStatus[playerName] = ready;
        }

        public Dictionary<string, bool> GetReadyStatus()
        {
            return new Dictionary<string, bool>(_readyStatus);
        }

        public bool AreAllPlayersReady()
        {
            if (_players.Count < 2) return false;
            foreach (var p in _players)
            {
                if (p == null) return false;
                if (!_readyStatus.TryGetValue(p.AccountName, out bool ready) || !ready)
                    return false;
            }
            return true;
        }

        public RoomInfo ToInfo()
        {
            var playerNames = new List<string>();
            foreach (var p in _players)
            {
                if (p != null) playerNames.Add(p.AccountName);
            }

            var spectatorNames = new List<string>();
            foreach (var s in _spectators)
            {
                if (s != null) spectatorNames.Add(s.AccountName);
            }

            return new RoomInfo
            {
                roomId = roomId,
                roomName = roomName,
                hostName = hostName,
                playerCount = _players.Count,
                maxPlayers = maxPlayers,
                playerNames = playerNames,
                spectatorNames = spectatorNames
            };
        }
    }
}
