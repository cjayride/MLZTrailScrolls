$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$pkg = Join-Path $root 'Package'
$srcCfg = 'D:\AI-Agent-Projects\cjaycraft\beta_cjaycraft\config'
$wdb = Join-Path $pkg 'BepInEx\config\wackysDatabase'
New-Item -ItemType Directory -Force -Path (Join-Path $wdb 'Items'), (Join-Path $wdb 'Recipes') | Out-Null
Copy-Item -Force (Join-Path $srcCfg 'wackysDatabase\Items\Item_Cjayride_Trail*') (Join-Path $wdb 'Items\')
Copy-Item -Force (Join-Path $srcCfg 'wackysDatabase\Recipes\Recipe_Cjayride_Trail*') (Join-Path $wdb 'Recipes\')
Copy-Item -Force (Join-Path $srcCfg 'cjayride.MLZTrailScrolls.cfg') (Join-Path $pkg 'BepInEx\config\cjayride.MLZTrailScrolls.cfg')
dotnet build (Join-Path $root 'Cjayride.MLZTrailScrolls.csproj') -c Release
Copy-Item -Force (Join-Path $root 'bin\Release\net481\Cjayride.MLZTrailScrolls.dll') (Join-Path $pkg 'Cjayride.MLZTrailScrolls.dll')
$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Force -Path $dist | Out-Null
$zip = Join-Path $dist 'CJayride.MLZTrailScrolls-1.2.5.zip'
if (Test-Path $zip) { Remove-Item $zip }
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::Open($zip, 1)
Get-ChildItem $pkg -Recurse -File | ForEach-Object {
    $rel = $_.FullName.Substring($pkg.Length + 1).Replace('\', '/')
    [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $_.FullName, $rel)
}
$archive.Dispose()
Write-Host "Wrote $zip"
[System.IO.Compression.ZipFile]::OpenRead($zip).Entries | ForEach-Object { $_.FullName }