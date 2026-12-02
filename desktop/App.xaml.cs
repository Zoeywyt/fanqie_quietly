using System.Windows;

namespace FanqieQuietly;

public partial class App : Application
{
    public OverlayWindow? Overlay { get; private set; }
    public bool Exiting { get; private set; }

    public void OpenOverlay(Chapter chapter)
    {
        Overlay ??= new OverlayWindow();
        Overlay.SetChapter(chapter);
        Overlay.Show();
        Overlay.Activate();
    }

    public void ToggleOverlay()
    {
        if (Overlay is null) return;
        if (Overlay.IsVisible) Overlay.Hide();
        else { Overlay.Show(); Overlay.Activate(); }
    }

    public void ExitProgram()
    {
        Exiting = true;
        Overlay?.Close();
        MainWindow?.Close();
        Shutdown();
    }
}
