# Windows x64 setup for a local EVA checkout. Run from PowerShell.
[CmdletBinding()]
param(
    # Supply the installed project's Unity.exe when using a custom Editor folder.
    [string]$UnityEditorPath
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Install-WindowsPackage([string]$Id) {
    Write-Host "[EVA] Installing $Id"
    & winget.exe install --exact --id $Id --source winget
    if ($LASTEXITCODE -ne 0) { throw "winget failed for $Id (exit $LASTEXITCODE)." }
}

function Find-Python311 {
    $probe = "import struct,sys; assert sys.version_info[:2]==(3,11) and struct.calcsize('P')==8; print(sys.executable)"
    $launcher = Get-Command py.exe -ErrorAction SilentlyContinue
    if ($launcher) {
        $path = & $launcher.Source -3.11 -c $probe
        if ($LASTEXITCODE -eq 0) { return $path }
    }
    foreach ($path in @(
        "$env:LOCALAPPDATA\Programs\Python\Python311\python.exe",
        "$env:ProgramFiles\Python311\python.exe",
        (Get-Command python.exe -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source)
    )) {
        if ($path -and $path -notlike '*\Microsoft\WindowsApps\*' -and (Test-Path -LiteralPath $path)) {
            $resolved = & $path -c $probe
            if ($LASTEXITCODE -eq 0) { return $resolved }
        }
    }
}

if ($env:OS -ne 'Windows_NT' -or -not [Environment]::Is64BitProcess) {
    throw 'Run this setup in 64-bit PowerShell on Windows.'
}
& nvidia-smi.exe --query-gpu=name,driver_version,memory.total --format=csv,noheader
if ($LASTEXITCODE -ne 0) { throw 'EVA speech requires a working NVIDIA CUDA driver.' }

$versionFile = Get-Content -Raw (Join-Path $PSScriptRoot 'ProjectSettings\ProjectVersion.txt')
if ($versionFile -notmatch 'm_EditorVersionWithRevision:\s*(\S+)\s+\(([a-f0-9]+)\)') {
    throw 'Missing Unity Editor version or revision in ProjectVersion.txt.'
}
$version = $Matches[1]
$revision = $Matches[2]
if ($UnityEditorPath) {
    $editor = Get-Item -LiteralPath $UnityEditorPath
    if ($editor.Name -ne 'Unity.exe' -or -not $editor.VersionInfo.ProductVersion.StartsWith($version)) {
        throw "Expected Unity.exe for version $version."
    }
} else {
    $UnityEditorPath = "$env:ProgramFiles\Unity\Hub\Editor\$version\Editor\Unity.exe"
}

$originalPath = $env:Path
try {
    $python = Find-Python311
    if (-not $python) {
        Install-WindowsPackage 'Python.Python.3.11'
        $python = Find-Python311
        if (-not $python) { throw 'Python 3.11 x64 could not be located after installation.' }
    }
    $env:Path = "$(Split-Path -Parent $python);$env:Path"
    if (-not (Get-Command git.exe -ErrorAction SilentlyContinue)) {
        Install-WindowsPackage 'Git.Git'
        $env:Path = "$env:ProgramFiles\Git\cmd;$env:LOCALAPPDATA\Programs\Git\cmd;$env:Path"
    }
    if (Test-Path -LiteralPath (Join-Path $PSScriptRoot '.git')) {
        $files = & git.exe -C $PSScriptRoot lfs ls-files
        if ($LASTEXITCODE -ne 0) { throw 'Install Git LFS and rerun setup.' }
        if ($files -match '^[a-f0-9]+ - ') {
            & git.exe -C $PSScriptRoot lfs pull
            if ($LASTEXITCODE -ne 0) { throw 'Could not download EVA assets through Git LFS.' }
        }
    }
    $runtime = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64' -ErrorAction SilentlyContinue
    if (-not $runtime -or $runtime.Installed -ne 1) {
        Install-WindowsPackage 'Microsoft.VCRedist.2015+.x64'
    }
    & (Join-Path $PSScriptRoot 'Backend\setup_backend.ps1') -InstallOllama
    & (Join-Path $PSScriptRoot 'Mirroring\setup_mirroring.ps1') -PythonPath $python
} finally {
    $env:Path = $originalPath
}

if (-not (Test-Path -LiteralPath $UnityEditorPath -PathType Leaf)) {
    if (-not (Test-Path 'Registry::HKEY_CLASSES_ROOT\unityhub\shell\open\command')) {
        Install-WindowsPackage 'Unity.UnityHub'
    }
    Start-Process "unityhub://$version/$revision"
    Write-Host "[EVA] Confirm the $version Editor installation in Unity Hub."
}
Write-Host "[EVA] Open $PSScriptRoot with Unity $version to import the project packages."
