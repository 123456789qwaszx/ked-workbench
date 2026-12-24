$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $out = "artifacts/package-$([guid]::NewGuid().ToString('N'))/workbench"
    dotnet publish src/Kwb.App -c Release -r win-x64 --self-contained -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
        -p:DebugType=None -p:DebugSymbols=false -o $out @args
    if ($LASTEXITCODE -or !(Test-Path "$out/KedWorkbench.exe")) { throw 'Workbench 빌드 실패' }
    New-Item -ItemType Directory -Path "$out/../zip/workbench" | Out-Null
    Copy-Item -LiteralPath "$out/KedWorkbench.exe" -Destination "$out/../zip/workbench/"
    Compress-Archive -LiteralPath (Resolve-Path "$out/../zip/workbench").Path -DestinationPath artifacts/KedWorkbench-win-x64.zip -Force
    Write-Output (Resolve-Path "$out/KedWorkbench.exe").Path
} finally {
    Pop-Location
}
