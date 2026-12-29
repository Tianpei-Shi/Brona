# 生成程序图标：两个玻璃窗口 + 白色指针（一条链接，几个浏览器里挑一个）
# 原图在 tools/icon：16～40.svg 是小尺寸专用（边缘对齐像素、细节更少），large.svg 用于 48 及以上；用浏览器打开就能看
# 输出：src/Brona/Assets 下的 brona.ico、logo.png、logo-small.png，以及 README 用的 docs/images/icon.png
# 需要系统自带的 Microsoft Edge，由它把 SVG 画成透明 PNG
# 用法：powershell -ExecutionPolicy Bypass -File tools/make-icon.ps1
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$assets = Join-Path $root 'src\Brona\Assets'
$sizes = 16, 20, 24, 30, 32, 36, 40, 48, 60, 64, 72, 96, 128, 256

$edge = ${env:ProgramFiles(x86)}, $env:ProgramFiles |
    ForEach-Object { Join-Path $_ 'Microsoft\Edge\Application\msedge.exe' } |
    Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $edge) { throw '没有找到 Microsoft Edge' }

# 每张图：名字、边长、用哪个原图
$jobs = @(foreach ($s in $sizes) {
    $svg = if (Test-Path "$PSScriptRoot\icon\$s.svg") { "$s.svg" } else { 'large.svg' }
    [pscustomobject]@{ Name = "$s"; Size = $s; Svg = $svg }
})
# 设置窗口侧栏的标志只有 26 像素宽，用小尺寸那份放大，细节不会糊在一起
$jobs += [pscustomobject]@{ Name = 'small'; Size = 128; Svg = '32.svg' }

# 网页里逐张画到画布上，再把 PNG 数据写进页面
$list = foreach ($j in $jobs) {
    $text = [IO.File]::ReadAllText("$PSScriptRoot\icon\$($j.Svg)")
    $text = ([regex]' width="\d+" height="\d+"').Replace($text, " width=`"$($j.Size)`" height=`"$($j.Size)`"", 1)
    $data = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($text))
    "['$($j.Name)', $($j.Size), '$data']"
}
$html = @"
<meta charset="utf-8"><body><script>
(async () => {
  const lines = [];
  for (const [name, size, data] of [$($list -join ',')]) {
    const image = new Image();
    image.src = 'data:image/svg+xml;base64,' + data;
    await image.decode();
    const canvas = document.createElement('canvas');
    canvas.width = canvas.height = size;
    canvas.getContext('2d').drawImage(image, 0, 0, size, size);
    lines.push(name + '|' + canvas.toDataURL('image/png'));
  }
  document.body.textContent = lines.join('\n');
})();
</script>
"@

$temp = Join-Path ([IO.Path]::GetTempPath()) "brona-icon-$PID"
New-Item -ItemType Directory -Force $temp | Out-Null
try {
    $page = Join-Path $temp 'icon.html'
    [IO.File]::WriteAllText($page, $html)
    $ErrorActionPreference = 'Continue' # Edge 会输出无关的提示，PowerShell 5.1 会把它当成错误
    $dom = & $edge --headless=new --disable-gpu --no-first-run "--user-data-dir=$temp\profile" `
        --virtual-time-budget=8000 --dump-dom ([Uri]$page).AbsoluteUri 2>$null | Out-String
}
finally {
    $ErrorActionPreference = 'Stop'
    Remove-Item $temp -Recurse -Force -ErrorAction SilentlyContinue
}

$png = @{}
foreach ($m in [regex]::Matches($dom, '(\w+)\|data:image/png;base64,([A-Za-z0-9+/=]+)')) {
    $png[$m.Groups[1].Value] = [Convert]::FromBase64String($m.Groups[2].Value)
}
$missing = $jobs | Where-Object { -not $png.ContainsKey($_.Name) }
if ($missing) { throw "没有画出来：$($missing.Name -join ', ')" }

# 写入 ICO（每个尺寸以 PNG 数据存储）
$stream = New-Object IO.MemoryStream
$w = New-Object IO.BinaryWriter $stream
$w.Write([UInt16]0); $w.Write([UInt16]1); $w.Write([UInt16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
foreach ($s in $sizes) {
    $bytes = $png["$s"]; $dim = if ($s -ge 256) { 0 } else { $s }
    $w.Write([byte]$dim); $w.Write([byte]$dim); $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([UInt16]1); $w.Write([UInt16]32)
    $w.Write([UInt32]$bytes.Length); $w.Write([UInt32]$offset)
    $offset += $bytes.Length
}
foreach ($s in $sizes) { $w.Write([byte[]]$png["$s"]) }
$w.Flush()

[IO.File]::WriteAllBytes("$assets\brona.ico", $stream.ToArray())
[IO.File]::WriteAllBytes("$assets\logo.png", $png['256'])
[IO.File]::WriteAllBytes("$assets\logo-small.png", $png['small'])
[IO.File]::WriteAllBytes("$root\docs\images\icon.png", $png['256'])
Write-Host "已生成 brona.ico（$($sizes.Count) 个尺寸）、logo.png、logo-small.png 和 docs/images/icon.png"
