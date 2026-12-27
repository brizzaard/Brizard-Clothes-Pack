$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force dist | Out-Null
    $assets=Get-ChildItem assets -File | ForEach-Object { "/resource:$($_.FullName),$($_.Name)" }
    & "$env:windir/Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /optimize+ /platform:x64 /r:System.Web.Extensions.dll /out:dist/Brizard-Clothes-Pack.exe $assets Installer.cs
    if($LASTEXITCODE){throw 'Compilation failed'}
} finally {Pop-Location}
