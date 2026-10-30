param(
    [Parameter(Mandatory = $true)][string]$RequestPath,
    [switch]$Verify
)

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'code-readability/CodeReadability.csproj'
$buildOutput = & dotnet build $project --nologo -v quiet 2>&1
if ($LASTEXITCODE -ne 0) { throw 'READABILITY_BUILD: no se pudo compilar el analizador; comprobar SDK .NET 10 y ejecutar dotnet build Tools/jira-open/code-readability/CodeReadability.csproj para diagnosticar.' }
$program = Join-Path $PSScriptRoot 'code-readability/bin/Debug/net10.0/CodeReadability.dll'
$arguments = @($program, [IO.Path]::GetFullPath($RequestPath))
if ($Verify) { $arguments += '--verify' }
& dotnet @arguments
exit $LASTEXITCODE
