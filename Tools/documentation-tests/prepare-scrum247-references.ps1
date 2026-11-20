param([string]$CoreRoot = (Join-Path $PSScriptRoot '../..'))
$ErrorActionPreference = 'Stop'
$CoreRoot = (Resolve-Path -LiteralPath $CoreRoot).Path
$workspace = Split-Path $CoreRoot -Parent
$api = Join-Path $workspace 'DocuArchi.Api'
$services = Join-Path $workspace 'MiApp.Services'
$frameworkBase = Join-Path (Split-Path (Get-Command dotnet.exe).Source -Parent) 'shared/Microsoft.AspNetCore.App'
$framework = Get-ChildItem -LiteralPath $frameworkBase -Directory |
    Where-Object { $_.Name -match '^10\.0\.\d+$' } |
    Sort-Object { [version]$_.Name } -Descending | Select-Object -First 1
if (!$framework) { throw 'Instalar Microsoft.AspNetCore.App 10 antes de validar referencias documentales.' }
$apiOutput = Join-Path $api 'bin/Release/net10.0'
if (!(Test-Path -LiteralPath (Join-Path $apiOutput 'MiApp.Services.dll'))) {
    throw 'Compilar primero la composicion Email en Release; no se descargan ni generan dependencias aqui.'
}
$localReferences = Join-Path $services '.local/documentation-247'
New-Item -ItemType Directory -Path $localReferences -Force | Out-Null
Get-ChildItem -LiteralPath $apiOutput -Filter '*.dll' | Where-Object {
    $_.Name.StartsWith('Azure.') -or $_.Name.StartsWith('Microsoft.Extensions.') -or
    $_.Name.StartsWith('MiApp.') -or $_.Name.StartsWith('DocuArchiCore.Abstractions')
} | ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $localReferences $_.Name) -Force }
foreach ($repository in @($api, $services)) {
    $output = Join-Path $repository 'bin/Release/net10.0'
    Get-ChildItem -LiteralPath $framework.FullName -Filter 'Microsoft.Extensions.*.dll' |
        ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $output $_.Name) -Force }
}
Write-Output 'Referencias locales preparadas. Ejecutar docs-validate-local; este comando no aprueba documentacion.'
