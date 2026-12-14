# 番茄静读

这个仓库包含两种独立入口：`desktop/` 中的轻量 Windows 程序源码，以及根目录中的 Edge / Chrome 浏览器扩展。两者都使用番茄小说官方阅读页，无需提供账号密码。现有扩展保持可用。

## 下载 Windows 安装包与源码

1. 打开 [Windows 安装包构建页面](https://github.com/Zoeywyt/fanqie_quietly/actions/workflows/build-windows.yml)，选择最新一次成功的运行。
2. 在该运行页面的 Artifacts 区下载 `FanqieQuietly-Windows-x64-and-source`，解压后运行 `FanqieQuietly-Setup-win-x64.exe`。包内还附有 `FanqieQuietly-Source.zip`。
3. 如只想获取最新源码，可直接下载 [main 分支源码 ZIP](https://github.com/Zoeywyt/fanqie_quietly/archive/refs/heads/main.zip)。

安装包面向 Windows 10/11 x64，内含 .NET 8 运行时；使用前请确认系统已安装 [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)。安装后从开始菜单或桌面快捷方式启动。可在“已安装的应用”中卸载。

## Windows 程序（源码）

使用 WPF + WebView2：正常窗口负责在官方网页登录、选书和翻章；透明置顶窗口只显示当前章节文字。程序保留系统托盘图标，关闭阅读窗口会隐藏到托盘。

如需从源码运行，在 Windows 10/11 上安装 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)，确保系统中有 [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)，然后运行：

```powershell
git clone https://github.com/Zoeywyt/fanqie_quietly.git
cd fanqie_quietly\desktop
dotnet restore
dotnet run
```

首次在程序的番茄网页中登录，打开一本书的正文，点击「更新章节并悬浮」。阅读下一章时先在源窗口使用网站自带的翻章功能，再按 `Ctrl+Alt+R` 更新。所有章节内容仅保存在本次程序运行的内存里；登录会话由 WebView2 保存在本机用户数据目录。

| 快捷键 | Windows 程序操作 |
| --- | --- |
| `Ctrl+Alt+Q` | 显示 / 隐藏透明悬浮层 |
| `Ctrl+Alt+R` | 更新番茄正文并显示悬浮层 |
| `Ctrl+Alt+O` | 打开官方网页源窗口 |
| `Ctrl+Alt+X` | 悬浮层鼠标穿透开关 |
| `Ctrl+Alt+↑` / `Ctrl+Alt+↓` | 在悬浮层内滚动 |

悬浮层可拖动顶部细栏、拖动右下角改变大小，调节文字字号、透明度和深浅颜色；文字背景完全透明。启用鼠标穿透后，可用 `Ctrl+Alt+X` 恢复鼠标操作。安装器配置位于 `installer/`；Windows 构建流程位于 `.github/workflows/build-windows.yml`。

## 浏览器扩展（保留）

### 安装

1. 下载或克隆本仓库。
2. 在 Edge 打开 `edge://extensions`（Chrome 打开 `chrome://extensions`），开启「开发人员模式」。
3. 选择「加载解压缩的扩展程序」，选中本仓库根目录（其中包含 `manifest.json`）。
4. 在浏览器里打开 [番茄小说](https://fanqienovel.com/)，按网站自己的方式登录，进入某本书的正文页（地址形如 `https://fanqienovel.com/reader/...`），保持这个标签页打开。
5. 切换到普通网页，点击扩展图标或按 `Ctrl+Shift+8`，即可显示章节文字。若第一次未显示，回到番茄正文页等待其加载完成，再切回网页重试。

| 操作 | 功能 |
| --- | --- |
| `Ctrl+Shift+8` / 扩展图标 | 当前网页显示或隐藏悬浮层 |
| `Ctrl+Shift+9` / `↻` | 从已打开的番茄正文页更新章节 |
| 顶部淡色横条 | 拖动悬浮层；右下角拖动改变尺寸 |
| `A−`、`A+`、`◐`、`☼` | 字号、文字透明度、深浅文字 |
| `×` | 立即隐藏；快捷键可重新显示 |

阅读下一章时，在原来的番茄标签页使用网站自带的翻章功能，然后切回工作网页点击 `↻`。工具条平时淡化，鼠标移入后显示完整操作。位置、尺寸与文字设置保存在浏览器本地；当前章节文字仅暂存在浏览器扩展的会话存储中，关闭浏览器后清除。可在 `edge://extensions/shortcuts` 或 `chrome://extensions/shortcuts` 更改快捷键。

### 实现与范围

扩展只请求番茄小说页面的长期站点权限；在你点击图标或按快捷键时，临时获得当前网页的注入权限。它读取已打开的番茄正文 DOM，使用 Shadow DOM 隔离悬浮层样式。没有章节下载、抓取接口或账号数据导出，也没有后端服务。代码不依赖 npm，运行 `node --test` 可执行提取逻辑检查。

扩展的悬浮层位于浏览器网页内，无法盖住其他桌面应用，浏览器内置页面、扩展商店等受保护页面也不能注入。Windows 程序的悬浮层可以置于桌面应用上方。番茄网页改版、正文按需加载或特殊字体编码时，两种入口的正文提取可能需要更新；程序没有代替网站同步阅读进度的能力。请遵守网站服务条款，内容仅供个人阅读。项目与番茄小说无关联。
