param([string]$Single)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force dist | Out-Null
    $inputDir='assets'
    $output='Brizard-Clothes-Pack'
    if($Single){
        if($Single -notin (Get-Content collection.json -Raw|ConvertFrom-Json).id){throw 'Unknown mod'}
        $inputDir="dist/$Single"
        $output=$Single
    }
    $assets=Get-ChildItem $inputDir -File | ForEach-Object { "/resource:$($_.FullName),$($_.Name)" }
    & "$env:windir/Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /optimize+ /platform:x64 /r:System.Web.Extensions.dll "/out:dist/$output.exe" $assets Installer.cs
    if($LASTEXITCODE){throw 'Compilation failed'}
} finally {Pop-Location}
