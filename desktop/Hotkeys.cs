using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace FanqieQuietly;

public sealed class Hotkeys : IDisposable
{
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const int WmHotkey = 0x0312;
    private IntPtr handle;
    private HwndSource? source;
    private readonly List<int> registered = [];
    public List<string> Failed { get; } = [];
    public event Action? ToggleRequested;
    public event Action? RefreshRequested;
    public event Action? SourceRequested;
    public event Action? PassThroughRequested;
    public event Action<double>? ScrollRequested;

    public void Attach(Window window)
    {
        handle = new WindowInteropHelper(window).Handle;
        source = HwndSource.FromHwnd(handle);
        source?.AddHook(OnMessage);
        Register(1, 'Q', "Ctrl+Alt+Q");
        Register(2, 'R', "Ctrl+Alt+R");
        Register(3, 'O', "Ctrl+Alt+O");
        Register(4, 'X', "Ctrl+Alt+X");
        Register(5, 0x26, "Ctrl+Alt+↑");
        Register(6, 0x28, "Ctrl+Alt+↓");
    }

    private void Register(int id, int key, string label)
    {
        if (RegisterHotKey(handle, id, ModControl | ModAlt, (uint)key)) registered.Add(id);
        else Failed.Add(label);
    }

    private IntPtr OnMessage(IntPtr hwnd, int message, IntPtr wparam, IntPtr lparam, ref bool handled)
    {
        if (message != WmHotkey) return IntPtr.Zero;
        handled = true;
        switch (wparam.ToInt32())
        {
            case 1: ToggleRequested?.Invoke(); break;
            case 2: RefreshRequested?.Invoke(); break;
            case 3: SourceRequested?.Invoke(); break;
            case 4: PassThroughRequested?.Invoke(); break;
            case 5: ScrollRequested?.Invoke(-360); break;
            case 6: ScrollRequested?.Invoke(360); break;
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        foreach (var id in registered) UnregisterHotKey(handle, id);
        source?.RemoveHook(OnMessage);
        registered.Clear();
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hwnd, int id);
}
