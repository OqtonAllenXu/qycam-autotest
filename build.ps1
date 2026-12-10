<#
.SYNOPSIS
    QY CAM 自动化测试工具：一键「还原 -> 编译 -> 跑测试 -> 打包」。

.DESCRIPTION
    没有代码基础也能用：在仓库根目录右键「在终端中打开」，输入 .\build.ps1 回车。
    任何一步失败，脚本会立刻停下并给出明确原因，不会带着坏代码继续打包。

.PARAMETER SkipTests
    跳过单元测试，只编译和打包（仅在你确定要快速出包时用）。

.PARAMETER Configuration
    Debug 或 Release，默认 Release（出包一律用 Release）。

.EXAMPLE
    .\build.ps1
    完整走一遍：还原、Release 编译、跑测试、生成 zip 包。

.EXAMPLE
    .\build.ps1 -SkipTests
    只编译打包，不跑测试。
#>
[CmdletBinding()]
param(
    [switch]$SkipTests,
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

# ---- 1. 确保能调用 dotnet ------------------------------------------------
# 优先用用户级安装的 SDK（C:\Users\<你>\.dotnet），没有则用系统 PATH 里的。
$userDotnet = Join-Path $env:USERPROFILE '.dotnet'
if (Test-Path (Join-Path $userDotnet 'dotnet.exe')) {
    $env:Path = "$userDotnet;" + $env:Path
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '找不到 dotnet 命令。请先安装 .NET 8 SDK，或确认 C:\Users\<你的账号>\.dotnet 存在。'
}

$sdkVersion = (dotnet --version).Trim()
Write-Host "使用 .NET SDK $sdkVersion" -ForegroundColor DarkGray

$root = $PSScriptRoot
$sln = Join-Path $root 'QyCamAutoTest.sln'
$artifacts = Join-Path $root 'artifacts'
$cliProject = Join-Path $root 'src\QyCamAutoTest.Cli\QyCamAutoTest.Cli.csproj'

function Write-Step($text) {
    Write-Host ''
    Write-Host "== $text ==" -ForegroundColor Cyan
}

$sw = [System.Diagnostics.Stopwatch]::StartNew()

# ---- 2. 还原依赖 ---------------------------------------------------------
Write-Step '1/4 还原依赖'
dotnet restore $sln --nologo
if ($LASTEXITCODE -ne 0) { throw '还原失败。常见原因：网络无法访问 NuGet，或某个包版本写错。' }

# ---- 3. 编译 ------------------------------------------------------------
Write-Step "2/4 编译（$Configuration）"
dotnet build $sln -c $Configuration --no-restore --nologo
if ($LASTEXITCODE -ne 0) { throw '编译失败。请把上面红色报错的第一行发给 AI，让它修。' }

# ---- 4. 测试 ------------------------------------------------------------
if ($SkipTests) {
    Write-Step '3/4 跑测试（已跳过）'
    Write-Host '警告：本次跳过了测试，产物未经验证。' -ForegroundColor Yellow
}
else {
    Write-Step '3/4 跑测试'
    dotnet test $sln -c $Configuration --no-build --nologo `
        --logger "trx;LogFileName=test-results.trx" `
        --results-directory (Join-Path $artifacts 'test-results')
    if ($LASTEXITCODE -ne 0) { throw '测试未通过。测试是提交前的门禁，修好之前不要提交代码。' }
}

# ---- 5. 打包 ------------------------------------------------------------
Write-Step '4/4 打包'
$version = $null
$propsFile = Join-Path $root 'Directory.Build.props'
if (Test-Path $propsFile) {
    $m = Select-String -Path $propsFile -Pattern '<Version>([^<]+)</Version>'
    if ($m) { $version = $m.Matches[0].Groups[1].Value }
}
if (-not $version) { $version = '0.0.0' }

$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$packageName = "QyCamAutoTest-$version-$stamp"
$stageDir = Join-Path $artifacts "package\$packageName"
$publishDir = Join-Path $artifacts 'publish\cli'

if (Test-Path $stageDir) { Remove-Item $stageDir -Recurse -Force }

dotnet publish $cliProject -c $Configuration --no-build -o $publishDir --nologo
if ($LASTEXITCODE -ne 0) { throw '发布失败。' }

New-Item -ItemType Directory -Force -Path $stageDir | Out-Null
Copy-Item (Join-Path $publishDir '*') $stageDir -Recurse -Force

# 把使用说明一起放进包里，方便别人拿到 exe 就知道怎么跑
$readme = Join-Path $stageDir 'README-运行说明.txt'
@"
QY CAM 自动化测试工具  v$version
构建时间：$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
构建主机：$env:COMPUTERNAME

运行方式：
  1. 双击 QyCamAutoTest.Cli.exe
  2. 或在命令行执行：QyCamAutoTest.Cli.exe
  3. 退出码 0 = 全部通过，非 0 = 有失败步骤

注意：
  - 本目录需要 .NET 8 运行时。若目标机器没有，请改用自包含发布（见 build.ps1 说明）。
  - 不要直接在本目录修改文件，任何改动请回到源码仓库进行。
"@ | Set-Content -Path $readme -Encoding UTF8

$zipPath = Join-Path $artifacts "package\$packageName.zip"
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Compress-Archive -Path (Join-Path $stageDir '*') -DestinationPath $zipPath -CompressionLevel Optimal

$sw.Stop()

Write-Host ''
Write-Host '--------------------------------------------------------' -ForegroundColor Green
Write-Host " 构建成功！用时 $([math]::Round($sw.Elapsed.TotalSeconds,1)) 秒" -ForegroundColor Green
Write-Host " 安装包：$zipPath" -ForegroundColor Green
Write-Host " 解压目录：$stageDir" -ForegroundColor Green
Write-Host '--------------------------------------------------------' -ForegroundColor Green
