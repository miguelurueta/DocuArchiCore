param([string]$RaizCoordinador = (Get-Location).Path)
$ErrorActionPreference = 'Stop'
$raiz = [IO.Path]::GetFullPath($RaizCoordinador)
$workspace = Split-Path -Parent $raiz
$cache = Join-Path $raiz '.tmp/scrum504-doc-references'
$apiBin = Join-Path $workspace 'DocuArchi.Api/bin/Debug/net10.0'
$asp = Join-Path $env:ProgramFiles 'dotnet/shared/Microsoft.AspNetCore.App/10.0.12'
if (-not (Test-Path -LiteralPath (Join-Path $apiBin 'DocuArchi.Api.dll'))) { throw 'Compilar primero la API de SCRUM-504.' }
New-Item -ItemType Directory -Path $cache -Force | Out-Null
foreach ($origen in @($apiBin,$asp)) {
    foreach ($dll in Get-ChildItem -LiteralPath $origen -Filter '*.dll' -File) {
        Copy-Item -LiteralPath $dll.FullName -Destination (Join-Path $cache $dll.Name) -Force
    }
}
foreach ($repo in @('DocuArchi.Api','MiApp.DTOs','MiApp.Models','MiApp.Repository','MiApp.Services')) {
    $repoRoot = [IO.Path]::GetFullPath((Join-Path $workspace $repo))
    $destino = [IO.Path]::GetFullPath((Join-Path $repoRoot '.tmp/scrum504-doc-references'))
    if (-not $destino.StartsWith($repoRoot + '\.tmp\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Destino de referencias fuera del cache permitido.' }
    New-Item -ItemType Directory -Path $destino -Force | Out-Null
    foreach ($dll in Get-ChildItem -LiteralPath $cache -Filter '*.dll' -File) {
        $enlace = Join-Path $destino $dll.Name
        if (Test-Path -LiteralPath $enlace) { Remove-Item -LiteralPath $enlace -Force }
        New-Item -ItemType HardLink -Path $enlace -Value $dll.FullName | Out-Null
    }
}
Write-Output 'Referencias documentales locales preparadas desde build y ASP.NET 10.0.12; sin CI ni restauracion.'
