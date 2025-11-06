namespace ActivityWatcher.Domain;

public class Snapshot
{
    public string? CategoryHint { get; set; }
    public string ProcessName { get; set; } = "";
    public string ExecutablePath { get; set; } = "";
    public string WindowTitle { get; set; } = "";
}