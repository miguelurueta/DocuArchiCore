param([string]$ResultsDirectory = '.tmp/scrum430-results', [string]$Label = 'scrum430-acceptance')
$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($env:SCRUM430_TEST_ADMIN_CONNECTION)) {
    throw 'SCRUM430_TEST_ADMIN_CONNECTION is required. Only a local MySQL server is accepted; never print credentials.'
}
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
Push-Location $root
try {
    $filter = 'FullyQualifiedName~AgentContextHistorical|FullyQualifiedName~AgentContextContractTests|FullyQualifiedName~RespuestaHistoricalContextServiceTests|FullyQualifiedName~RespuestaHistoricalContextReadRepositoryTests|FullyQualifiedName~RespuestaHistoricalContextDependencyInjectionTests'
    dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter $filter --logger "trx;LogFileName=$Label.trx" --results-directory $ResultsDirectory --nologo -v quiet
    $code = $LASTEXITCODE
    if ($code -ne 0) { exit $code }
    [xml]$report = Get-Content -LiteralPath (Join-Path $ResultsDirectory "$Label.trx")
    $counts = $report.TestRun.ResultSummary.Counters
    if ([int]$counts.total -lt 1 -or [int]$counts.total -ne [int]$counts.passed) {
        throw 'Acceptance requires every selected test to pass, with no skips.'
    }
} finally { Pop-Location }
