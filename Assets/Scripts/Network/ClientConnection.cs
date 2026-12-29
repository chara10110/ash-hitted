using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public partial class Server
{
    public class ClientConnection
    {
        public int Id { get; }
        public string AccountName { get; private set; }
        public int PlayerId { get; private set; }
        public bool IsLoggedIn { get; private set; }
        public int RoomId { get; private set; }
        public bool HasRoomId { get; private set; }
        public DateTime LastActivityTime { get; private set; }
        public DateTime LastUserActivityTime { get; private set; }

        private readonly TcpClient _tcpClient;
        private NetworkStream _stream;
        private Thread _receiveThread;
        private volatile bool _running;
        public ReplayWindow Window;
        public ClientConnection Wire;
        public DateTime? ResumeUntil;
        public bool Connected => (Wire ?? this)._running;
        private readonly object _sendLock = new object();

        public event Action<int, string> OnMessageReceived;
        public event Action<int> OnDisconnected;

        private readonly NetworkStreamReader _reader;

        public ClientConnection(int id, TcpClient tcpClient)
        {
            Id = id;
            _tcpClient = tcpClient;
            _tcpClient.NoDelay = true;
            _tcpClient.SendTimeout = 3000;
            _stream = tcpClient.GetStream();
            _reader = new NetworkStreamReader(_stream);
            LastActivityTime = DateTime.UtcNow;
            LastUserActivityTime = DateTime.UtcNow;
        }

        public void BindAccount(string accountName, int playerId)
        {
            AccountName = accountName;
            PlayerId = playerId;
            IsLoggedIn = true;
        }

        public void UnbindAccount()
        {
            AccountName = null;
            PlayerId = 0;
            IsLoggedIn = false;
        }

        public void SetRoomId(int roomId)
        {
            RoomId = roomId;
            HasRoomId = true;
        }

        public void ClearRoomId()
        {
            RoomId = 0;
            HasRoomId = false;
        }

        public void UpdateUserActivity()
        {
            LastUserActivityTime = DateTime.UtcNow;
        }

        public void UpdateLastActivityTime()
        {
            LastActivityTime = DateTime.UtcNow;
        }

        public void StartReceive()
        {
            _running = true;
            _receiveThread = new Thread(ReceiveLoop)
            {
                IsBackground = true
            };
            _receiveThread.Start();
        }

        private void ReceiveLoop()
        {
            while (_running)
            {
                string message = _reader.ReadNextLine();
                if (message == null)
                    break;
                if (!string.IsNullOrEmpty(message))
                {
                    LastActivityTime = DateTime.UtcNow;
                    try
                    {
                        OnMessageReceived?.Invoke(Id, message);
                    }
                    catch (System.Exception ex)
                    {
                        UnityEngine.Debug.LogError($"[Server] Unhandled exception in ReceiveLoop for client {Id}: {ex.Message}");
                    }
                }
            }

            CloseWire();
        }

        public void Send(string message)
        {
            string frame = Window == null ? message : Window.Pack(message);
            if (ResumeUntil == null) (Wire ?? this).WriteFrame(frame);
        }

        public void WriteFrame(string message)
        {
            try
            {
                if (!_running) return;
                var data = Encoding.UTF8.GetBytes(message + "\n");
                lock (_sendLock)
                {
                    _stream.Write(data, 0, data.Length);
                    _stream.Flush();
                }
            }
            catch
            {
                CloseWire();
            }
        }

        public void Disconnect() => (Wire ?? this).CloseWire();

        public void CloseWire()
        {
            if (!_running) return;
            _running = false;

            try
            {
                _stream?.Close();
                _tcpClient?.Close();
            }
            catch { }

            OnDisconnected?.Invoke(Id);
        }
    }
}
