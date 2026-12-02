using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace FanqieQuietly;

public partial class OverlayWindow : Window
{
    private const int GwlExstyle = -20;
    private const int WsExTransparent = 0x20;
    private string? currentUrl;
    private double textOpacity = 0.85;
    private bool lightText;
    private bool passThrough;

    public OverlayWindow() => InitializeComponent();

    public void SetChapter(Chapter chapter)
    {
        TitleText.Text = "⋮⋮ " + chapter.Title;
        if (currentUrl == chapter.Url && Paragraphs.Items.Count > 0) return;
        currentUrl = chapter.Url;
        Paragraphs.ItemsSource = chapter.Paragraphs;
        ReadingScroll.ScrollToTop();
    }

    public void Scroll(double distance) => ReadingScroll.ScrollToVerticalOffset(ReadingScroll.VerticalOffset + distance);

    private void OnSourceInitialized(object? sender, EventArgs e) => ApplyPassThrough();

    public void TogglePassThrough()
    {
        passThrough = !passThrough;
        ApplyPassThrough();
    }

    private void ApplyPassThrough()
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (handle == IntPtr.Zero) return;
        var style = GetWindowLong(handle, GwlExstyle);
        SetWindowLong(handle, GwlExstyle, passThrough ? style | WsExTransparent : style & ~WsExTransparent);
    }

    private void OnDrag(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is System.Windows.Controls.Button) return;
        if (e.LeftButton == MouseButtonState.Pressed) DragMove();
    }
    private void OnHeaderEnter(object sender, MouseEventArgs e)
    {
        Header.Opacity = 1;
        Header.Background = new SolidColorBrush(Color.FromArgb(230, 242, 242, 242));
        ResizeHandle.Opacity = 0.6;
    }
    private void OnHeaderLeave(object sender, MouseEventArgs e)
    {
        Header.Opacity = 0.2;
        Header.Background = Brushes.Transparent;
        ResizeHandle.Opacity = 0.2;
    }
    private void OnResize(object sender, System.Windows.Controls.Primitives.DragDeltaEventArgs e)
    {
        Width = Math.Max(MinWidth, Width + e.HorizontalChange);
        Height = Math.Max(MinHeight, Height + e.VerticalChange);
    }
    private void OnSmaller(object sender, RoutedEventArgs e) => SetFont(Paragraphs.FontSize - 1);
    private void OnLarger(object sender, RoutedEventArgs e) => SetFont(Paragraphs.FontSize + 1);
    private void SetFont(double value) => Paragraphs.FontSize = Math.Clamp(value, 11, 32);
    private void OnOpacity(object sender, RoutedEventArgs e)
    {
        textOpacity = textOpacity <= 0.3 ? 1 : Math.Round(textOpacity - 0.1, 1);
        Paragraphs.Opacity = textOpacity;
    }
    private void OnColor(object sender, RoutedEventArgs e)
    {
        lightText = !lightText;
        Paragraphs.Foreground = lightText ? Brushes.WhiteSmoke : new SolidColorBrush(Color.FromRgb(39, 50, 61));
    }
    private void OnRefresh(object sender, RoutedEventArgs e)
    {
        if (Application.Current.MainWindow is MainWindow source) _ = source.RefreshAsync();
    }
    private void OnHide(object sender, RoutedEventArgs e) => Hide();
    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!((App)Application.Current).Exiting) { e.Cancel = true; Hide(); }
    }

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hwnd, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
    private static extern int SetWindowLong(IntPtr hwnd, int index, int value);
}
