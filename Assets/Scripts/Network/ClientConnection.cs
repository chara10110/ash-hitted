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

        private readonly TcpClient _tcpClient;
        private NetworkStream _stream;
        private Thread _receiveThread;
        private bool _running;

        public event Action<int, string> OnMessageReceived;
        public event Action<int> OnDisconnected;

        public ClientConnection(int id, TcpClient tcpClient)
        {
            Id = id;
            _tcpClient = tcpClient;
            _stream = tcpClient.GetStream();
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

        public void StartReceive()
        {
            _running = true;
            _receiveThread = new Thread(ReceiveLoop)
            {
                IsBackground = true
            };
            _receiveThread.Start();
        }

        private string _receiveBuffer = "";

        private void ReceiveLoop()
        {
            var buffer = new byte[4096];

            while (_running)
            {
                try
                {
                    var bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0)
                    {
                        break;
                    }

                    _receiveBuffer += Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    int newlineIndex;
                    while ((newlineIndex = _receiveBuffer.IndexOf('\n')) >= 0)
                    {
                        var message = _receiveBuffer.Substring(0, newlineIndex).TrimEnd('\r');
                        _receiveBuffer = _receiveBuffer.Substring(newlineIndex + 1);
                        if (!string.IsNullOrEmpty(message))
                        {
                            OnMessageReceived?.Invoke(Id, message);
                        }
                    }
                }
                catch
                {
                    break;
                }
            }

            Disconnect();
        }

        public void Send(string message)
        {
            try
            {
                if (!_tcpClient.Connected) return;
                var data = Encoding.UTF8.GetBytes(message + "\n");
                _stream.Write(data, 0, data.Length);
                _stream.Flush();
            }
            catch
            {
                Disconnect();
            }
        }

        public void Disconnect()
        {
            if (!_running) return;
            _running = false;

            try
            {
                _stream?.Close();
                _tcpClient?.Close();
            }
            catch { }

            _receiveThread?.Join(500);
            OnDisconnected?.Invoke(Id);
        }
    }
}
