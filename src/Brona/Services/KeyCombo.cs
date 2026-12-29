using System.Windows.Input;

namespace Brona.Services;

/// <summary>
/// 「重新选择」的按键，如 "Shift"、"Ctrl+Alt"、"F8"：按住它点链接时不走规则，照样弹出选择窗口。
/// </summary>
public readonly record struct KeyCombo(ModifierKeys Modifiers, Key Key = Key.None)
{
    private static readonly KeyCombo Default = new(ModifierKeys.Shift);

    /// <summary>除了 Ctrl、Alt、Shift，只收字母、数字和 F1–F12；按住回车、空格、删除这类键会在原来的软件里误操作</summary>
    public static bool IsUsable(Key key) =>
        key is >= Key.A and <= Key.Z or >= Key.D0 and <= Key.D9 or >= Key.F1 and <= Key.F12;

    /// <summary>读取保存的写法；没有或写错时用默认的 Shift</summary>
    public static KeyCombo Parse(string? text)
    {
        var modifiers = ModifierKeys.None;
        var key = Key.None;
        foreach (var part in (text ?? "").Split('+', StringSplitOptions.TrimEntries))
        {
            switch (part.ToLowerInvariant())
            {
                case "ctrl": modifiers |= ModifierKeys.Control; break;
                case "alt": modifiers |= ModifierKeys.Alt; break;
                case "shift": modifiers |= ModifierKeys.Shift; break;
                default:
                    var name = part.Length == 1 && char.IsAsciiDigit(part[0]) ? "D" + part : part; // 数字键在 WPF 里叫 D0–D9
                    if (!Enum.TryParse(name, ignoreCase: true, out key) || !IsUsable(key)) return Default;
                    break;
            }
        }
        return new KeyCombo(modifiers, key);
    }

    /// <summary>点链接那一刻按着的键（虚拟键码）里，是否包含这个组合的每一个键</summary>
    public bool IsHeld(IReadOnlySet<int> held) =>
        (!Modifiers.HasFlag(ModifierKeys.Shift) || held.Contains(0x10)) &&
        (!Modifiers.HasFlag(ModifierKeys.Control) || held.Contains(0x11)) &&
        (!Modifiers.HasFlag(ModifierKeys.Alt) || held.Contains(0x12)) &&
        (Key == Key.None || held.Contains(KeyInterop.VirtualKeyFromKey(Key)));

    /// <summary>保存用的写法，如 "Ctrl+Shift"</summary>
    public override string ToString() => Join("+", "Ctrl", "Alt", "Shift");

    /// <summary>界面上显示的写法；键名跟随界面语言，取自「Ctrl + 左键」这类文字的前半截（如德语 Strg）</summary>
    public string Display => Join(" + ", NameIn("S.Trigger.CtrlClick"), "Alt", NameIn("S.Trigger.ShiftClick"));

    private static string NameIn(string textKey) => Loc.Get(textKey).Split('+')[0].Trim();

    private string Join(string separator, string ctrl, string alt, string shift)
    {
        var parts = new List<string>();
        if (Modifiers.HasFlag(ModifierKeys.Control)) parts.Add(ctrl);
        if (Modifiers.HasFlag(ModifierKeys.Alt)) parts.Add(alt);
        if (Modifiers.HasFlag(ModifierKeys.Shift)) parts.Add(shift);
        if (Key != Key.None) parts.Add(Key is >= Key.D0 and <= Key.D9 ? (Key - Key.D0).ToString() : Key.ToString());
        return string.Join(separator, parts);
    }
}
