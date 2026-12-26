# Builds Görev Yöneticisi -> bin\GörevYöneticisi.exe (+ launcher), then compiles setup\Setup.cs into GörevYöneticisi-Setup.exe
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
Set-Location $root

# 1) Ana uygulamayi derle
Write-Host 'Ana uygulama derleniyor...'
& "$root\build.ps1" -Shell Cancel
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
$mainExe = Join-Path $root 'bin\GörevYöneticisi.exe'
$launcherExe = Join-Path $root 'bin\GörevYöneticisiLauncher.exe'
if (-not (Test-Path $mainExe)) { throw 'GörevYöneticisi.exe bulunamadi' }
if (-not (Test-Path $launcherExe)) { throw 'GörevYöneticisiLauncher.exe bulunamadi' }

# 2) Ikon
$ico = Join-Path $root 'bin\gorevyoneticisi.ico'
if (-not (Test-Path $ico)) {
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root 'makeicon.ps1') -Out $ico
}
if (-not (Test-Path $ico)) { throw 'Ikon olusturulamadi' }

# 3) csc
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { $csc = "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe" }
if (-not (Test-Path $csc)) { throw '.NET Framework 4 derleyicisi bulunamadi' }

# 4) Setup derle
Write-Host ''
Write-Host 'Kurulum programi derleniyor...'
$res = @()
$res += "/resource:$mainExe,GörevYöneticisi.exe"
$res += "/resource:$launcherExe,GörevYöneticisiLauncher.exe"

$out = Join-Path $root 'GörevYöneticisi-Setup.exe'
$manifest = Join-Path $root 'setup\app.manifest'
$setupSrc = Join-Path $root 'setup\Setup.cs'

$args = @(
    '/nologo',
    '/target:winexe',
    '/optimize+',
    '/platform:anycpu',
    '/codepage:65001',
    "/out:$out",
    "/win32icon:$ico",
    "/win32manifest:$manifest",
    '/r:System.Windows.Forms.dll',
    '/r:System.Drawing.dll',
    '/r:System.Core.dll',
    '/r:System.dll',
    '/r:System.Management.dll'
) + $res + @($setupSrc)

& $csc @args
if ($LASTEXITCODE -ne 0) { throw 'Kurulum derlemesi basarisiz' }
if (-not (Test-Path $out)) { throw 'GörevYöneticisi-Setup.exe olusmadi' }

Write-Host ''
Write-Host "Tamam: $out"
