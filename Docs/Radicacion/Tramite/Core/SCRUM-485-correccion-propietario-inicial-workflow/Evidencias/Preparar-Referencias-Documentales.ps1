param(
    [string]$WorkspaceRoot = 'D:/imagenesda/GestorDocumental/DocuArchiCore',
    [string]$AspNetRuntime = 'C:/Program Files/dotnet/shared/Microsoft.AspNetCore.App/10.0.12'
)
$ErrorActionPreference = 'Stop'
# Solo metadatos locales de Roslyn; no modifica código ni configuración runtime.
$references = @('Microsoft.AspNetCore.Http.Abstractions.dll','Microsoft.AspNetCore.Http.Features.dll',
    'Microsoft.Extensions.Logging.Abstractions.dll','Microsoft.Extensions.Configuration.Abstractions.dll','Microsoft.Extensions.Primitives.dll')
foreach($repository in @('MiApp.Services','MiApp.Repository')) {
    $repositoryRoot = [IO.Path]::GetFullPath((Join-Path $WorkspaceRoot $repository))
    if(-not (Test-Path -LiteralPath (Join-Path $repositoryRoot "$repository.csproj"))) { throw "Repositorio ausente: $repository" }
    $destination = Join-Path $repositoryRoot '.tmp/scrum485-doc-refs'
    New-Item -ItemType Directory -Force $destination | Out-Null
    foreach($reference in $references) { Copy-Item -LiteralPath (Join-Path $AspNetRuntime $reference) -Destination $destination }
    $excludePath = (& git -C $repositoryRoot rev-parse --git-path info/exclude).Trim()
    if($LASTEXITCODE -ne 0) { throw "No se pudo resolver la exclusión local: $repository" }
    if(-not [IO.Path]::IsPathRooted($excludePath)) { $excludePath = Join-Path $repositoryRoot $excludePath }
    $existing = if(Test-Path -LiteralPath $excludePath) { [IO.File]::ReadAllText($excludePath) } else { '' }
    if(-not $existing.Contains('/.tmp/scrum485-doc-refs/')) {
        [IO.File]::AppendAllText($excludePath,"`n# Metadatos locales Roslyn SCRUM-485`n/.tmp/scrum485-doc-refs/`n",(New-Object Text.UTF8Encoding($false)))
    }
}
Write-Output 'Referencias documentales locales preparadas; cualquier cambio de SDK/binarios invalida los hashes anteriores.'
