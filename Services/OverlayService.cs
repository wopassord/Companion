using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using static ActivityWatcher.Services.Native;

namespace ActivityWatcher.Services;

public sealed class OverlayService : IDisposable
{
    // Ajustes
    private readonly bool _showHitbox;
    private readonly double _cornerPadding;
    private readonly DispatcherTimer _hotZonePoll = new();
    private bool _disposed;

    // Referencias UI
    private readonly Window _window;
    private readonly FrameworkElement _hotZone;      // CloseHotZone
    private readonly Button _btnClose;               // BtnClose
    private readonly FrameworkElement? _hitRoot;     // HitRoot (puede ser null si lo ocultás en XAML)
    private readonly FrameworkElement? _hitHotZone;  // HitHotZone

    // Estado
    private IntPtr _hwnd;
    private bool _passThroughEnabled = true;

    public OverlayService(Window window,
                          FrameworkElement hotZone,
                          Button btnClose,
                          FrameworkElement? hitRoot,
                          FrameworkElement? hitHotZone,
                          bool showHitbox = false,
                          double cornerPadding = 2)
    {
        _window = window;
        _hotZone = hotZone;
        _btnClose = btnClose;
        _hitRoot = hitRoot;
        _hitHotZone = hitHotZone;
        _showHitbox = showHitbox;
        _cornerPadding = cornerPadding;

        _window.Loaded += (_, __) =>
        {
            _hwnd = new WindowInteropHelper(_window).Handle;
            EnableToolWindow();
            EnableClickThrough(true);
            PositionBottomRight();

            // Hitboxes visibles/ocultas
            if (_hitRoot  != null) _hitRoot.Visibility  = _showHitbox ? Visibility.Visible : Visibility.Collapsed;
            if (_hitHotZone != null) _hitHotZone.Visibility = _showHitbox ? Visibility.Visible : Visibility.Collapsed;

            // Reanclar al cambiar el tamaño (SizeToContent)
            _window.SizeChanged += (_, __2) => PositionBottomRight();
            _window.Dispatcher.BeginInvoke(PositionBottomRight, DispatcherPriority.Loaded);

            // Poll suave para evaluar cursor sobre hotzone (~30 Hz)
            _hotZonePoll.Interval = TimeSpan.FromMilliseconds(33);
            _hotZonePoll.Tick += (_, __3) => UpdateHotZoneClickThrough();
            _hotZonePoll.Start();

            _btnClose.Click += (_, __4) => Application.Current.Shutdown();
        };
    }

    public void PositionBottomRight()
    {
        var wa = SystemParameters.WorkArea; // DPI-aware
        double w = (_window.ActualWidth  > 0) ? _window.ActualWidth  : _window.Width;
        double h = (_window.ActualHeight > 0) ? _window.ActualHeight : _window.Height;

        _window.Left = wa.Right  - w - _cornerPadding;
        _window.Top  = wa.Bottom - h - _cornerPadding;
    }

    private void EnableToolWindow()
    {
        int style = GetWindowLong(_hwnd, GWL_EXSTYLE);
        style |= WS_EX_TOOLWINDOW;
        SetWindowLong(_hwnd, GWL_EXSTYLE, style);
    }

    private void EnableClickThrough(bool enable)
    {
        if (enable == _passThroughEnabled) return;
        int style = GetWindowLong(_hwnd, GWL_EXSTYLE);
        if (enable) style |= WS_EX_TRANSPARENT;
        else        style &= ~WS_EX_TRANSPARENT;
        SetWindowLong(_hwnd, GWL_EXSTYLE, style);
        _passThroughEnabled = enable;
    }

    private void UpdateHotZoneClickThrough()
    {
        // Bounds de la hotzone en pantalla
        Point tl = _hotZone.PointToScreen(new Point(0, 0));
        Point br = _hotZone.PointToScreen(new Point(_hotZone.ActualWidth, _hotZone.ActualHeight));

        GetCursorPos(out POINT c);
        bool over = c.X >= tl.X && c.X <= br.X && c.Y >= tl.Y && c.Y <= br.Y;

        // Click-through solo si NO estamos sobre la hotzone
        EnableClickThrough(!over);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _hotZonePoll.Stop();
    }
}
