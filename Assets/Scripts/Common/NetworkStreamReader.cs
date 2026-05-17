using System.Net.Sockets;
using System.Text;

public class NetworkStreamReader
{
    private readonly NetworkStream _stream;
    private string _receiveBuffer = "";

    public NetworkStreamReader(NetworkStream stream)
    {
        _stream = stream;
    }

    public string ReadNextLine()
    {
        var buffer = new byte[4096];
        try
        {
            var bytesRead = _stream.Read(buffer, 0, buffer.Length);
            if (bytesRead == 0) return null;
            _receiveBuffer += Encoding.UTF8.GetString(buffer, 0, bytesRead);
        }
        catch
        {
            return null;
        }

        int newlineIndex = _receiveBuffer.IndexOf('\n');
        if (newlineIndex >= 0)
        {
            var message = _receiveBuffer.Substring(0, newlineIndex).TrimEnd('\r');
            _receiveBuffer = _receiveBuffer.Substring(newlineIndex + 1);
            return string.IsNullOrEmpty(message) ? null : message;
        }

        return string.Empty;
    }
}
