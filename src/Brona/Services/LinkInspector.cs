using System.Globalization;
using System.Net;

namespace Brona.Services;

/// <summary>一条链接警告</summary>
/// <param name="Text">提醒文字（已本地化）</param>
/// <param name="Suspicious">可能是仿冒，或者隐藏了真正要去的网站；弹窗会直接写出来，而不只是显示图标</param>
public readonly record struct LinkWarning(string Text, bool Suspicious = false);

/// <summary>
/// 链接安全检查：纯本地启发式规则，不联网。返回需要提醒用户的警告列表。
/// 仅作提示，不会阻止打开。
/// </summary>
public static class LinkInspector
{
    // 超过这个长度的链接值得留意
    private const int MaxNormalLength = 2000;

    // 常见短链服务：真实目标被隐藏
    private static readonly string[] Shorteners =
    [
        "bit.ly", "t.co", "tinyurl.com", "goo.gl", "is.gd", "v.gd", "t.cn", "dwz.cn", "url.cn",
        "ow.ly", "buff.ly", "rebrand.ly", "cutt.ly", "rb.gy", "tiny.cc", "shorturl.at", "s.id", "suo.im",
    ];

    // 和英文字母长得几乎一样的西里尔、希腊字母（转义写法，免得和真正的英文字母混淆）
    private const string LatinLookalikes =
        "\u0430\u0441\u0501\u0435\u04BB\u0456\u0458\u04CF\u043E\u0440\u051B\u0455\u051D\u0445\u0443\u044A\u044C\u04BD\u043F\u0433\u0475\u0461" +
        "\u03B1\u03B9\u03BA\u03BD\u03C1\u03C5\u03C9\u03B7\u03BF\u03C4";

    /// <summary>检查链接，返回警告；没有问题返回空列表（本地文件链接不检查）</summary>
    public static List<LinkWarning> Inspect(Uri uri)
    {
        var warnings = new List<LinkWarning>();
        if (uri.IsFile) return warnings;

        var host = uri.IdnHost;      // 国际化域名会转成 xn-- 形式
        var shown = ToUnicode(host); // 再还原成本来的文字，才看得出混用了哪些字母
        bool imitates = ImitatesLatin(shown);

        // 1. 国际化域名（punycode）和混合文字（如拉丁字母夹杂西里尔字母的仿冒域名）
        if (host.Split('.').Any(label => label.StartsWith("xn--", StringComparison.OrdinalIgnoreCase)))
            warnings.Add(new(Loc.Get("S.Link.Punycode"), imitates));
        if (HasMixedScripts(shown)) warnings.Add(new(Loc.Get("S.Link.Mixed"), imitates));

        // 2. 主机是纯 IP 地址
        if (uri.HostNameType is UriHostNameType.IPv4 or UriHostNameType.IPv6 || IPAddress.TryParse(host, out _))
            warnings.Add(new(Loc.Get("S.Link.Ip")));

        // 3. 未加密的 http
        if (uri.Scheme == Uri.UriSchemeHttp) warnings.Add(new(Loc.Get("S.Link.Http")));

        // 4. 用户信息（http://good.com@evil.com 一类的伪装）
        if (!string.IsNullOrEmpty(uri.UserInfo)) warnings.Add(new(Loc.Get("S.Link.UserInfo"), Suspicious: true));

        // 5. 非默认端口
        if (!uri.IsDefaultPort) warnings.Add(new(Loc.Format("S.Link.Port", uri.Port)));

        // 6. 超长链接
        if (uri.AbsoluteUri.Length > MaxNormalLength) warnings.Add(new(Loc.Get("S.Link.Long")));

        // 7. 短链服务
        var lower = host.ToLowerInvariant();
        var shortener = Shorteners.FirstOrDefault(s => lower == s || lower.EndsWith("." + s, StringComparison.Ordinal));
        if (shortener is not null) warnings.Add(new(Loc.Format("S.Link.Shortener", shortener)));

        return warnings;
    }

    /// <summary>
    /// 域名是否像在冒充英文网址：英文里夹着西里尔或希腊字母，或者整段都是形似英文的字母、后缀却是普通英文。
    /// 中文域名、中英混写（QQ音乐.com）、带音标的域名（müller.de）和俄文后缀的网站都很正常，不算。
    /// </summary>
    private static bool ImitatesLatin(string host)
    {
        var labels = host.Split('.');
        bool latinSuffix = labels[^1].All(char.IsAscii);
        foreach (var label in labels)
        {
            var letters = label.Where(char.IsLetter).ToList();
            if (!letters.Any(c => ScriptOf(c) is 1 or 2)) continue; // 没有西里尔、希腊字母
            if (letters.Any(c => ScriptOf(c) == 0)) return true;
            if (latinSuffix && letters.All(c => LatinLookalikes.Contains(c))) return true;
        }
        return false;
    }

    /// <summary>把 xn-- 形式的域名还原成原来的文字；不合规的原样返回</summary>
    private static string ToUnicode(string host)
    {
        try
        {
            return new IdnMapping().GetUnicode(host);
        }
        catch (ArgumentException)
        {
            return host;
        }
    }

    /// <summary>域名的某一段内是否混用了多种文字（拉丁 / 希腊 / 西里尔 / 东亚 / 其它）</summary>
    private static bool HasMixedScripts(string host)
    {
        foreach (var label in host.Split('.'))
        {
            var scripts = new HashSet<int>();
            foreach (var ch in label)
            {
                if (!char.IsLetter(ch)) continue; // 数字、连字符不参与判断
                scripts.Add(ScriptOf(ch));
            }
            if (scripts.Count > 1) return true;
        }
        return false;
    }

    /// <summary>粗略划分文字类别（只需区分常见的仿冒组合，不追求完整）</summary>
    private static int ScriptOf(char ch) => ch switch
    {
        < 'ɐ' => 0,                    // 拉丁（含扩展）
        >= 'Ͱ' and < 'Ѐ' => 1,    // 希腊
        >= 'Ѐ' and < '԰' => 2,    // 西里尔
        >= '぀' and < '㄀' => 3,    // 假名
        >= '一' and < '鿿' => 3,    // 汉字（与假名同组，中日文混用很正常）
        >= '가' and < 'ힰ' => 3,    // 谚文
        _ => 4,                             // 其它文字
    };
}
