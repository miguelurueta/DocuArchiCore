param([switch]$Regression)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($env:SCRUM450_TEST_ADMIN_CONNECTION)) {
    throw 'Define SCRUM450_TEST_ADMIN_CONNECTION con una conexion administrativa a MySQL LOCAL. No se imprimen credenciales.'
}
$repository = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$filter = if ($Regression) {
    'FullyQualifiedName~StorageProcessing|FullyQualifiedName~DocumentProcessing|FullyQualifiedName~Ocr|FullyQualifiedName~Office'
} else { 'FullyQualifiedName~StorageProcessingDispatch' }
$name = if ($Regression) { 'scrum452-regression.trx' } else { 'scrum452-dispatch.trx' }
Push-Location $repository
try {
    # Fixtures reject remote servers, create GUID-owned databases and only drop
    # those databases. No application schema or existing document is modified.
    $ErrorActionPreference = 'Continue'
    & dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter $filter --logger "trx;LogFileName=$name" --results-directory .tmp/scrum452-test-results --nologo -v quiet
    $testExit = $LASTEXITCODE
}
finally { Pop-Location }
exit $testExit
