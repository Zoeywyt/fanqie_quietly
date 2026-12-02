using System.ComponentModel;
using System.Text.Json;
using System.Windows;
using Microsoft.Web.WebView2.Core;
using Forms = System.Windows.Forms;

namespace FanqieQuietly;

public partial class MainWindow : Window
{
    private const string Home = "https://fanqienovel.com/";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly Hotkeys hotkeys = new();
    private Forms.NotifyIcon? tray;
    private bool browserReady;

    // ExecuteScriptAsync serializes this returned object as JSON. The script reads
    // the current chapter DOM only; it never calls the site's private APIs.
    private const string ExtractScript = """
        (() => {
          const root = document.querySelector('.muye-reader-content, .reader-content');
          if (!root) return null;
          const paragraphs = Array.from(root.querySelectorAll('p'))
            .map(p => (p.innerText || p.textContent || '').trim())
            .filter(Boolean).slice(0, 500).map(s => s.slice(0, 2000));
          if (!paragraphs.length) return null;
          const title = document.querySelector('.muye-reader-title, .reader-title, h1')?.textContent?.trim()
            || document.title || '番茄静读';
          return { title: title.slice(0, 150), url: location.href, paragraphs };
        })()
        """;

    public MainWindow()
    {
        InitializeComponent();
        tray = new Forms.NotifyIcon {
            Icon = System.Drawing.SystemIcons.Application,
            Text = "番茄静读",
            Visible = true,
            ContextMenuStrip = new Forms.ContextMenuStrip()
        };
        tray.ContextMenuStrip.Items.Add("显示番茄阅读页", null, (_, _) => ShowSource());
        tray.ContextMenuStrip.Items.Add("显示 / 隐藏悬浮层", null,
            (_, _) => ((App)Application.Current).ToggleOverlay());
        tray.ContextMenuStrip.Items.Add("更新当前章节", null, async (_, _) => await RefreshAsync());
        tray.ContextMenuStrip.Items.Add("退出", null, (_, _) => ((App)Application.Current).ExitProgram());
        tray.DoubleClick += (_, _) => ShowSource();
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await Reader.EnsureCoreWebView2Async();
            browserReady = true;
            Reader.CoreWebView2.Navigate(Home);
            Status.Text = "请在网页中登录并打开一本书的正文，再点击「更新章节并悬浮」。";
        }
        catch (Exception ex)
        {
            Status.Text = $"WebView2 初始化失败：{ex.Message}";
        }
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        hotkeys.Attach(this);
        hotkeys.ToggleRequested += () => ((App)Application.Current).ToggleOverlay();
        hotkeys.RefreshRequested += async () => await RefreshAsync();
        hotkeys.SourceRequested += ShowSource;
        hotkeys.PassThroughRequested += () => ((App)Application.Current).Overlay?.TogglePassThrough();
        hotkeys.ScrollRequested += distance => ((App)Application.Current).Overlay?.Scroll(distance);
        if (hotkeys.Failed.Count > 0) Status.Text = "部分快捷键被占用：" + string.Join("、", hotkeys.Failed);
    }

    public async Task RefreshAsync()
    {
        if (!browserReady || Reader.CoreWebView2 is null) { Status.Text = "网页尚未加载完成。"; return; }
        var current = Reader.Source;
        if (!IsReaderPage(current))
        {
            Status.Text = "请先在番茄网页打开书籍正文（/reader/ 页面）。";
            ShowSource();
            return;
        }
        try
        {
            var json = await Reader.ExecuteScriptAsync(ExtractScript);
            if (Reader.Source != current || !IsReaderPage(Reader.Source)) return;
            var chapter = JsonSerializer.Deserialize<Chapter>(json, JsonOptions);
            if (chapter?.Paragraphs.Count is not > 0 || chapter.Url != current!.AbsoluteUri)
            {
                Status.Text = "尚未找到正文段落，请等待章节加载完成后重试。";
                return;
            }
            ((App)Application.Current).OpenOverlay(chapter);
            Status.Text = $"已更新：{chapter.Title}（{chapter.Paragraphs.Count} 段）";
        }
        catch (Exception ex) { Status.Text = $"读取章节失败：{ex.Message}"; }
    }

    private static bool IsReaderPage(Uri? uri) =>
        uri is not null && uri.Scheme == Uri.UriSchemeHttps &&
        (uri.Host == "fanqienovel.com" || uri.Host == "www.fanqienovel.com") &&
        uri.AbsolutePath.StartsWith("/reader/", StringComparison.Ordinal) &&
        uri.AbsolutePath.Length > "/reader/".Length;

    private void OnRefresh(object sender, RoutedEventArgs e) => _ = RefreshAsync();
    private void OnHome(object sender, RoutedEventArgs e) => Reader.CoreWebView2?.Navigate(Home);
    private void OnHide(object sender, RoutedEventArgs e) => Hide();
    private void ShowSource() { Show(); WindowState = WindowState.Normal; Activate(); }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!((App)Application.Current).Exiting) { e.Cancel = true; Hide(); return; }
        hotkeys.Dispose();
        if (tray is not null) { tray.Visible = false; tray.Dispose(); tray = null; }
    }
}
