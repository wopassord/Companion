using System;
using System.Diagnostics;
using System.Text;
using System.Timers;
using ActivityWatcher.Domain;
using static ActivityWatcher.Services.Native;
using System.Runtime.InteropServices;

namespace ActivityWatcher.Services;

public sealed class ActivityService : IDisposable
{
    private readonly System.Timers.Timer _poll;
    private readonly Classifier _classifier = new();
    private bool _disposed;

    public event Action<string, string>? OnUpdate; // (category, detail)

    public ActivityService(double intervalMs = 500)
    {
        _poll = new System.Timers.Timer(intervalMs) { AutoReset = true };
        _poll.Elapsed += (_, __) =>
        {
            var snap = GetCurrentSnapshot();
            var cat = _classifier.Classify(snap);
            OnUpdate?.Invoke(cat, $"{snap.ProcessName} | {snap.WindowTitle}");
        };
    }

    public void Start() => _poll.Start();
    public void Stop()  => _poll.Stop();

    private static TimeSpan GetIdleTime()
    {
        var info = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>() };
        if (!GetLastInputInfo(ref info)) return TimeSpan.Zero;
        uint last = info.dwTime;
        uint now = (uint)Environment.TickCount;
        return TimeSpan.FromMilliseconds(now - last);
    }

    private static Snapshot GetCurrentSnapshot()
    {
        var idle = GetIdleTime();
        if (idle.TotalMinutes >= 5)
        {
            return new Snapshot
            {
                CategoryHint = "Idle",
                ProcessName = "system",
                WindowTitle = $"Idle ({(int)idle.TotalMinutes}m)"
            };
        }

        IntPtr hWnd = GetForegroundWindow();
        if (hWnd == IntPtr.Zero)
            return new Snapshot { CategoryHint = "Ocio", ProcessName = "unknown", WindowTitle = "" };

        var sb = new StringBuilder(256);
        GetWindowText(hWnd, sb, sb.Capacity);
        string title = sb.ToString();

        GetWindowThreadProcessId(hWnd, out uint pid);
        string proc = "unknown";
        string exe  = "unknown";
        try
        {
            var p = Process.GetProcessById((int)pid);
            proc = p.ProcessName ?? "unknown";
            try { exe = p.MainModule?.FileName ?? proc; } catch { exe = proc; }
        }
        catch { }

        return new Snapshot
        {
            ProcessName    = proc.ToLowerInvariant(),
            ExecutablePath = exe.ToLowerInvariant(),
            WindowTitle    = title.ToLowerInvariant()
        };
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _poll.Stop();
        _poll.Dispose();
    }
}
