param(
    [Parameter(Mandatory = $true)][string]$WorkspaceRoot,
    [string]$SourceRoot = (Get-Location).Path
)
$ErrorActionPreference = 'Stop'
$previousRoot = $env:SCRUM244_SATELLITE_ROOT
$env:SCRUM244_SATELLITE_ROOT = [IO.Path]::GetFullPath($WorkspaceRoot)
Push-Location $SourceRoot
try {
    npm.cmd --prefix Tools/documentation-tests ci --ignore-scripts --no-audit --no-fund
    if ($LASTEXITCODE -ne 0) { throw 'Documentation npm ci failed.' }
    npm.cmd --prefix Tools/documentation-tests test
    if ($LASTEXITCODE -ne 0) { throw 'Documentation negative tests failed.' }
    # Never use maintainer export mode as CI acceptance.
    Remove-Item Env:EMAIL_DOCS_EXPORT -ErrorAction SilentlyContinue
    dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --configuration Release -p:SatelliteRoot="$WorkspaceRoot" --filter 'FullyQualifiedName~DocumentationDiagramsContractTests|FullyQualifiedName~Scrum246DocumentationContractTests' --verbosity minimal
    if ($LASTEXITCODE -ne 0) { throw 'Compiled documentation contracts failed.' }
}
finally {
    Pop-Location
    $env:SCRUM244_SATELLITE_ROOT = $previousRoot
}
