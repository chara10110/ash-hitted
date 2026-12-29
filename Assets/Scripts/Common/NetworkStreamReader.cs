using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

// Frame on bytes. A TCP read may split a UTF-8 code point or contain several lines.
public sealed class NetworkStreamReader
{
    private const int MaxLineBytes = 4 * 1024 * 1024;
    private readonly Stream _stream;
    private readonly byte[] _buffer = new byte[8192];
    private int _start, _end;

    public NetworkStreamReader(Stream stream) { _stream = stream; }

    public string ReadNextLine()
    {
        try
        {
            using (var line = new MemoryStream())
            {
                while (true)
                {
                    if (_start == _end)
                    {
                        _start = 0;
                        _end = _stream.Read(_buffer, 0, _buffer.Length);
                        if (_end == 0) return null;
                    }
                    int lf = Array.IndexOf(_buffer, (byte)10, _start, _end - _start);
                    int stop = lf < 0 ? _end : lf;
                    if (line.Length + stop - _start > MaxLineBytes) return null;
                    line.Write(_buffer, _start, stop - _start);
                    _start = stop;
                    if (lf < 0) continue;
                    _start++;
                    string text = Encoding.UTF8.GetString(line.GetBuffer(), 0, (int)line.Length).TrimEnd((char)13);
                    if (text.Length > 0) return text;
                    line.SetLength(0);
                }
            }
        }
        catch (IOException) { return null; }
        catch (ObjectDisposedException) { return null; }
    }
}
