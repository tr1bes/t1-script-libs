# package.ps1 - build std-libs.zip from config\libs
#
#   powershell -File tools\package.ps1 [-Out std-libs.zip]
#
# The zip holds libs/lib.cs and libs/<library>/..., with forward slashes, the way the game
# reads files from a mounted zip. Put the zip in your Tribes config folder and mount it
# from autoexec.cs, before lib.cs runs:
#
#   newObject(StdLibsVolume, SimVolume, "std-libs.zip");     // the plain name, no folder
#   exec("libs/lib.cs");                                     // forward slash inside a zip
#
# Remove or rename the loose config\libs folder, or the loose files win.
param([string]$Out = "std-libs.zip")

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$root = Join-Path (Split-Path -Parent $PSScriptRoot) "config\libs"
if (-not (Test-Path $root)) { throw "not found: $root" }
$dst = Join-Path (Get-Location) $Out
if (Test-Path $dst) { Remove-Item $dst -Force }

$zip = [System.IO.Compression.ZipFile]::Open($dst, 'Create')
$n = 0
Get-ChildItem -Path $root -Recurse -File | ForEach-Object {
    $rel = $_.FullName.Substring($root.Length + 1).Replace('\', '/')
    [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $_.FullName, "libs/$rel")
    $n++
}
$zip.Dispose()
Write-Host "$Out : $n files"
