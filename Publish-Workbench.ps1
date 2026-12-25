param([string]$Destination, [switch]$NoZip, [Parameter(ValueFromRemainingArguments)] [string[]]$Options)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $out = "artifacts/package-$([guid]::NewGuid().ToString('N'))"
    if (!$Destination) { $Destination = "$out/workbench" }
    $version = (Get-Content "$PSScriptRoot/VERSION" -Raw).Trim()
    dotnet publish src/Kwb.App -c Release -r win-x64 --self-contained -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
        "-p:Version=$version" -p:DebugType=None -p:DebugSymbols=false -o "$out/build" @Options
    if ($LASTEXITCODE -or !(Test-Path "$out/build/KedWorkbench.exe")) { throw 'Workbench 빌드 실패' }
    $exe = "$Destination/KedWorkbench.exe"
    New-Item -ItemType Directory -Path $Destination -Force | Out-Null
    $hash = (Get-FileHash "$out/build/KedWorkbench.exe").Hash
    $meta = @{ version=$version; protocol=2; sha256=$hash.ToLowerInvariant() } | ConvertTo-Json
    if (!(Test-Path $exe) -or (Get-FileHash $exe).Hash -ne $hash) {
        $stage = "$Destination/$([guid]::NewGuid()).tmp"
        Copy-Item "$out/build/KedWorkbench.exe" $stage
        try {
            if ((Get-FileHash $stage).Hash -ne $hash) { throw '복사 오류' }
            if (Test-Path $exe) {
                $full = (Resolve-Path $exe).Path
                if (Get-Process KedWorkbench -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $full }) {
                    throw '작업 공간을 닫은 뒤 다시 설치하세요.'
                }
                [IO.File]::Replace((Resolve-Path $stage).Path,$full,"$full.$([IO.Path]::GetFileName($stage)).previous")
                Remove-Item -LiteralPath "$full.$([IO.Path]::GetFileName($stage)).previous"
            } else { Move-Item -LiteralPath $stage -Destination $exe }
        } finally { if (Test-Path $stage) { Remove-Item -LiteralPath $stage } }
    }
    $meta | Set-Content -Encoding utf8 "$Destination/workbench.json"
    if (!$NoZip) {
        if ((Split-Path $Destination -Leaf) -ne 'workbench') { throw '폴더 이름은 workbench여야 합니다.' }
        New-Item -ItemType Directory "$out/zip/workbench" | Out-Null
        Copy-Item $exe,"$Destination/workbench.json" "$out/zip/workbench"
        Compress-Archive -LiteralPath "$out/zip/workbench" -DestinationPath artifacts/KedWorkbench-win-x64.zip -Force
    }
    Write-Output (Resolve-Path $exe).Path
} finally { Pop-Location }
