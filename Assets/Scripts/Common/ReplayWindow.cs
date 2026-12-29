using System;
using System.Collections.Generic;

// Each direction keeps only unacknowledged frames. Access on the server main
// thread or under the client send lock. A gap must never silently skip a choice.
public sealed class ReplayWindow
{
    public const string Version = "resume-v1";
    public readonly string Token;
    public long Received { get; private set; }
    private long _sent, _confirmed;
    private readonly Queue<string> _pending = new Queue<string>();
    private int _chars;
    public bool Overflow { get; private set; }

    public ReplayWindow(string token) { Token = token; }

    public string Pack(string json)
    {
        string frame = "@" + (++_sent) + " " + Received + " " + json;
        if (!Overflow)
        {
            _pending.Enqueue(frame);
            _chars += frame.Length;
            if (_pending.Count > 1024 || _chars > 4194304)
            {
                Overflow = true;
                _pending.Clear();
            }
        }
        return frame;
    }

    public bool Confirm(long through)
    {
        if (through < 0 || through > _sent) return false;
        while (_confirmed < through && _pending.Count > 0)
        {
            _chars -= _pending.Dequeue().Length;
            _confirmed++;
        }
        return true;
    }

    public bool CanReplay(long through) => !Overflow && through >= _confirmed && through <= _sent;

    public bool Replay(long through, Action<string> send)
    {
        if (Overflow || through < _confirmed || !Confirm(through)) return false;
        foreach (var frame in _pending) send(frame);
        return true;
    }

    public bool Accept(string frame, out string json)
    {
        json = null;
        if (string.IsNullOrEmpty(frame) || frame[0] != '@') return false;
        int i = frame.IndexOf(' '), j = frame.IndexOf(' ', i + 1);
        if (i < 2 || j <= i + 1 ||
            !long.TryParse(frame.Substring(1, i - 1), out long seq) ||
            !long.TryParse(frame.Substring(i + 1, j - i - 1), out long ack) ||
            seq <= 0 || seq > Received + 1 || !Confirm(ack)) return false;
        if (seq <= Received) return true;
        Received = seq;
        json = frame.Substring(j + 1);
        return true;
    }
}
