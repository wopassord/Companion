using System.Windows;
using ActivityWatcher.Services;

namespace ActivityWatcher;

public partial class MainWindow : Window
{
    private readonly ActivityService _activity;
    private readonly OverlayService  _overlay;

    // Flags de debug/estética
    private const bool SHOW_HITBOX = true; // poné false cuando termines de ajustar
    private const double CORNER_PADDING = 2;

    public MainWindow()
    {
        InitializeComponent();

        // Servicios
        _overlay = new OverlayService(
            window: this,
            hotZone: CloseHotZone,
            btnClose: BtnClose,
            hitRoot: HitRoot,
            hitHotZone: HitHotZone,
            showHitbox: SHOW_HITBOX,
            cornerPadding: CORNER_PADDING
        );

        _activity = new ActivityService(500);
        _activity.OnUpdate += (category, detail) =>
        {
            // UI: throttle natural por debounce de cadenas en capa superior
            ActivityLabel.Text = category;
            DetailLabel.Text   = detail;
        };

        Loaded += (_, __) => _activity.Start();
        Closed += (_, __) =>
        {
            _activity.Dispose();
            _overlay.Dispose();
        };
    }
}
