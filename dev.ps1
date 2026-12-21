param(
    [Parameter(Mandatory)][ValidateSet('build', 'deploy')][string]$Action,
    [Parameter(Mandatory)][string]$TestRoot
)

$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$env:WhaleTestRoot = $TestRoot
$profileDir = Join-Path $TestRoot 'WhalerSurvival'
$mods = Join-Path $profileDir 'Mods'
$info = Get-Content WhaleHunting/modinfo.json -Raw | ConvertFrom-Json
if ($info.modid -ne 'whalehunting' -or $info.version -notmatch '^\d+\.\d+\.\d+([-+][\w.-]+)?$') {
    throw 'Unexpected whale mod ID or version.'
}
$name = "whalehunting_$($info.version).zip"
$release = Join-Path $PSScriptRoot "Releases/$name"

if ($Action -eq 'build') {
    & ./build.ps1
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    if (!(Test-Path -LiteralPath $release)) { throw "Missing build output $release" }
    Write-Host "Built $release"
    exit 0
}

if (!(Test-Path -LiteralPath $release)) { throw "Missing $name. Run vs build first." }
$built = (Get-Item -LiteralPath $release).LastWriteTimeUtc
$inputs = Get-ChildItem WhaleHunting/src, WhaleHunting/assets, art/assets -Recurse -File
$inputs += Get-Item WhaleHunting/modinfo.json, WhaleHunting/WhaleHunting.csproj, Directory.Build.props, ZZCakeBuild/Program.cs
if ($inputs | Where-Object LastWriteTimeUtc -gt $built) { throw 'Sources changed. Run vs build first.' }
if (!(Test-Path -LiteralPath "$mods/OceanStage/modinfo.json")) { throw 'Missing ocean test profile.' }
if (Get-Process Vintagestory -ErrorAction SilentlyContinue | Where-Object Path -eq "$TestRoot\Game\Vintagestory.exe") {
    throw 'Close the test client before deploying.'
}

$zip = [IO.Compression.ZipFile]::OpenRead($release)
try {
    $reader = [IO.StreamReader]::new($zip.GetEntry('modinfo.json').Open())
    try { $manifest = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
    if ($manifest.modid -ne $info.modid -or $manifest.version -ne $info.version -or
        $manifest.dependencies.game -ne (Split-Path $TestRoot -Leaf) -or !$zip.GetEntry('WhaleHunting.dll')) {
        throw 'The package does not match the test game or project. Check modinfo.json and rebuild.'
    }
} finally { $zip.Dispose() }

$target = Join-Path $mods $name
$old = @(Get-ChildItem -LiteralPath $mods -Filter 'whalehunting_*.zip' -File)
if ($old.Count -gt 1) { throw 'Multiple whale ZIPs found in test Mods. Resolve duplicates first.' }
$hash = (Get-FileHash $release).Hash
if ((Test-Path $target) -and (Get-FileHash $target).Hash -eq $hash) {
    Write-Host "Already installed and verified $name"
    exit 0
}

$backups = [IO.Directory]::CreateDirectory("$profileDir/Backups").FullName
$staged = Join-Path $backups "$([guid]::NewGuid()).tmp"
Copy-Item -LiteralPath $release -Destination $staged
if ((Get-FileHash $staged).Hash -ne $hash) { throw 'Copy verification failed.' }
if ($old.Count) {
    $backup = Join-Path $backups "$(Get-Date -Format yyyyMMdd-HHmmssfff)-$($old[0].Name)"
    [IO.File]::Replace($staged, $old[0].FullName, $backup)
    if ($old[0].Name -ne $name) { Rename-Item -LiteralPath $old[0].FullName -NewName $name }
    Write-Host "Previous ZIP backed up to $backup"
} else {
    [IO.File]::Move($staged, $target)
}
if ((Get-FileHash $target).Hash -ne $hash) { throw 'Installed ZIP verification failed.' }
Write-Host "Installed and verified $target"
