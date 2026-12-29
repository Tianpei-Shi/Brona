<div align="center">

<img src="docs/images/icon.png" alt="Brona" width="128" />

# Brona

**点击链接时，先问一句：用哪个浏览器打开？**

一个轻量的 Windows 浏览器选择器：把 Brona 设为默认浏览器后，在任何软件里点链接，屏幕中央都会弹出一个小窗口，让你选 Edge、Chrome、Firefox……点错了可以直接取消。

简体中文 · [English](#english)

</div>

---

## 截图

<p align="center"><img src="docs/images/picker.png" alt="选择弹窗" width="560" /></p>

| 我的浏览器（拖拽排序） | 个性化 |
| --- | --- |
| <img src="docs/images/settings-browsers.png" alt="浏览器设置" /> | <img src="docs/images/settings-personalize.png" alt="个性化设置" /> |

## 功能

- **点链接先选浏览器**：Windows 原生程序（C# / WPF / .NET 10），约 0.6 秒弹出，选完立即退出，不常驻后台。
- **随时取消**：「取消」按钮、`Esc`、点弹窗外部都会直接关闭，不打开任何浏览器；弹窗刚出现的 0.3 秒内忽略鼠标点击，防止双击链接误触。
- **无痕模式**：默认隐藏浏览器下方的「无痕」按钮，可在「个性化 → 无痕模式」中开启；已有配置保留原来的显示选择。**右键**始终无痕打开，也可以增加 **Ctrl + 左键 / Shift + 左键**，键盘 `Shift + 数字` 始终为无痕。自动识别 Edge（`--inprivate`）、Firefox 系（`-private-window`）、Opera（`--private`）、Chromium 内核（`--incognito`）。
- **浏览器由你决定**：自动检测已安装的浏览器作为候选，可手动添加任意浏览器 exe，**拖拽排序**，顺序即数字快捷键。
- **网址规则**（可开关）：按 **域名 / 通配符 / 正则** 自动用指定浏览器（可选无痕）打开，命中后不再弹窗；弹窗里勾选「记住此网站的选择」即可一键生成规则。记住之后，按住 `Shift` 点链接会重新弹窗，可以临时换一个浏览器，也可以点「不再记住」；这个键能在「规则」页自己填，如 `Ctrl`、`Alt`、`Ctrl + Alt`、`F8`。
- **浏览器多用户配置**（可开关）：自动读取 Chrome / Edge / Brave / Vivaldi 的多个用户配置和 Firefox 的配置文件，在「浏览器」页作为独立选项添加（如「Chrome · 工作」）。
- **按使用频率排序 / 记住上次选择**（均可选）：弹窗中常用的浏览器排在前面，数字快捷键跟随显示顺序；也可以让上次用的浏览器默认选中，直接按 `Enter`；设置里可一键清除使用记录。
- **链接安全检查与二维码**（可开关）：纯本地检查，不联网——提醒 punycode / 混合文字域名、纯 IP、未加密 http、带 `@` 的用户信息、非默认端口、超长链接、常见短链；用其他文字冒充英文字母的域名（如 `xn--pple-43d.com` 冒充 `apple.com`）和带 `@` 的链接会直接写明「可能是假网址」；弹窗标题栏有二维码按钮，手机扫码即可打开链接。
- **个性化**：浏览器间距、图标大小可调；跟随系统深浅色。
- **40 种界面语言**：跟随系统或手动切换，立即生效；阿拉伯语、希伯来语、波斯语、乌尔都语自动从右到左排版。
- **安全**：只接受 `http` / `https` 链接和本地网页文件，拒绝 `javascript:` 等协议；链接规范化转义后再交给浏览器，无法注入命令行参数；只写当前用户注册表，无需管理员权限。
- **无缓存**：唯一写入的文件是 `%AppData%\Brona\browsers.json`（浏览器列表、网址规则、功能开关、使用记录和个性化设置），取消注册时一并删除。

## 快捷键（弹窗中）

| 按键 | 作用 |
| --- | --- |
| `1`–`9` | 用对应序号的浏览器打开 |
| `Shift` + `1`–`9` | 无痕打开 |
| `←` `→` / `Tab` | 切换选中项 |
| `Enter` / `Shift + Enter` | 打开 / 无痕打开选中的浏览器 |
| `Esc` | 关闭二维码（展开时）/ 取消 |
| `Ctrl + C` | 复制链接 |

## 安装

需要 [.NET 10 桌面运行时](https://dotnet.microsoft.com/download/dotnet/10.0)（构建需要 .NET 10 SDK）。

**一键安装（从源码）**：在仓库根目录运行

```powershell
pwsh ./install.ps1
```

脚本会编译并安装到 `%LocalAppData%\Programs\Brona`、注册到系统，然后打开 Windows「默认应用」设置。在 Brona 页面点击 **「设为默认值」** 即完成——Windows 10/11 不允许程序自己修改默认浏览器，这一步必须手动确认。

**手动构建**：

```powershell
dotnet publish src/Brona/Brona.csproj -c Release -o dist
```

命令行参数：`Brona.exe --register` 注册、`Brona.exe --unregister` 取消注册、`Brona.exe <链接>` 弹出选择窗口、不带参数打开设置。

**卸载**：设置 →「关于」→「取消注册」，然后删除程序文件夹。

## 与同类项目对比

| 功能 | **Brona** | [BrowserPicker](https://github.com/mortenn/BrowserPicker) | [BrowserSelect](https://github.com/zumoshi/BrowserSelect) | [linkquisition](https://github.com/Strobotti/linkquisition) |
| --- | --- | --- | --- | --- |
| 平台 | Windows | Windows | Windows | Linux / macOS / Windows |
| 中文界面 | ✅（共 40 种语言） | 社区分支 | — | 多语言 |
| 自动检测浏览器 | ✅ | ✅ | ✅ | ✅ |
| 无痕打开 | ✅ 按钮 / 右键 / Ctrl / Shift 可选 | — | ✅ | ✅ |
| 拖拽排序 | ✅ | — | — | — |
| 按网址规则自动选择 | ✅ 域名 / 通配符 / 正则 | ✅ | ✅ | ✅ |
| 浏览器多用户配置 | ✅ 自动检测 | ✅ | — | ✅ |
| 按使用频率排序 | ✅ 可选 | ✅ | — | — |
| 链接安全检查 / 二维码 | ✅ 本地检查 + 二维码 | — | — | ✅ |

> 「—」表示该项目 README 中没有提及，不代表一定不支持。

## 路线图

按优先级排列，欢迎在 Issue 中讨论：

1. **链接清洗**：去除 `utm_*` 等跟踪参数；展开 Outlook SafeLinks 以及 QQ、微信等的中间跳转页。
2. **来源程序识别**：按点击链接的程序（微信、钉钉、飞书……）设定默认浏览器。
3. **商店版浏览器检测**：通过系统接口列出能打开链接的所有程序，覆盖微软商店安装的浏览器。
4. **更快弹出**：可选的托盘常驻预热、开机自启。
5. **分发**：安装包、winget / Scoop、自动更新。
6. **外观**：手动深浅色切换、自定义主题色。

## 参与翻译

界面文字位于 [`src/Brona/Strings`](src/Brona/Strings)，每种语言一个 JSON 文件，缺失的条目会自动使用英文。新增语言：复制 `en.json` 改名翻译，并在 [`Loc.cs`](src/Brona/Services/Loc.cs) 的 `Supported` 列表中登记。

> 除简体中文和英文外，其余语言为 AI 翻译，未经母语者校对，欢迎提 PR 改进。

## 目录结构

```
src/Brona/
├─ App.xaml(.cs)                 入口：带链接参数显示选择弹窗，否则显示设置窗口
├─ Views/PickerWindow            选择弹窗
├─ Views/SettingsWindow          设置窗口（概览 / 浏览器 / 规则 / 功能 / 个性化 / 关于）
├─ Views/SettingRow              设置页的一行：图标、标题、说明和右侧控件
├─ Models/AppConfig              用户配置（含各功能开关）
├─ Models/UrlRule                网址规则（域名 / 通配符 / 正则）
├─ Services/BrowserDetector      自动检测浏览器与多用户配置、识别无痕参数
├─ Services/BrowserLauncher      链接校验与安全启动
├─ Services/RuleMatcher          网址规则匹配与「记住此网站的选择」
├─ Services/UsageTracker         使用频率统计与上次选择
├─ Services/LinkInspector        链接安全检查（纯本地）
├─ Services/QrCodeHelper         二维码生成（QRCoder，自绘为 WPF 矢量图）
├─ Services/ConfigStore          用户配置读写
├─ Services/RegistrationService  注册 / 取消注册为系统浏览器
├─ Services/Loc                  多语言
├─ Assets/                       程序图标
├─ Strings/                      40 种语言文件
└─ Themes/                       浅色 / 深色配色与控件样式
tools/icon/                      程序图标原图（SVG，16～40 各有专用小图）
tools/make-icon.ps1              用原图生成程序图标（需要系统自带的 Edge）
install.ps1                      一键编译、安装、注册
```

## 许可证

[MIT](LICENSE)

---

<a id="english"></a>

## English

**Brona** is a lightweight browser picker for Windows. Set it as your default browser, and every link you click — in any app — pops up a small window in the center of the screen asking which browser to use. Misclicked? Just cancel.

- Native and fast (C# / WPF / .NET 10), exits right after you choose
- Cancel with the button, `Esc`, or by clicking outside
- Private mode: Private buttons are hidden by default and can be enabled in personalization settings (existing preferences are preserved); right-click and `Shift + number` always open privately, with optional Ctrl+click / Shift+click
- Auto-detects installed browsers, add any browser manually, drag to reorder
- URL rules (optional): open links from a domain / wildcard / regex straight in a chosen browser, or tick "Remember my choice for this site" in the popup; hold Shift while clicking a link to choose again or to forget the site (set your own key, such as `Ctrl + Alt` or `F8`, on the Rules page)
- Browser profiles (optional): Chrome / Edge / Brave / Vivaldi profiles and Firefox profiles show up as separate choices
- Sort by usage and remember the last choice (both optional)
- Link safety check and QR code (optional): local-only heuristics (punycode, raw IP, plain http, userinfo, odd ports, very long URLs, short-link services) with no network access; look-alike domains and links with userinfo are labelled "May be fake"; a QR button opens the link on your phone
- Adjustable spacing and icon size, light/dark theme
- 40 interface languages with right-to-left support
- Safe: only `http`/`https` links and local web pages; per-user registration, no admin rights; no caches

Install from source: `pwsh ./install.ps1`, then click **Set default** on Brona's page in Windows Settings.
