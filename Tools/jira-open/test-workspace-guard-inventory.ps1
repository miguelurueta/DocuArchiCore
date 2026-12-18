$ErrorActionPreference = 'Stop'
$tokens = $null
$parseErrors = $null
$guardPath = Join-Path $PSScriptRoot 'workspace-guard.ps1'
$ast = [System.Management.Automation.Language.Parser]::ParseFile($guardPath, [ref]$tokens, [ref]$parseErrors)
if ($parseErrors.Count) { throw 'Guard syntax error' }
$definition = $ast.FindAll({ param($node) $node -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq 'Test-HighConfidenceSecretLine' }, $true)
if ($definition.Count -ne 1) { throw 'Secret classifier missing or duplicated' }
. ([scriptblock]::Create($definition[0].Extent.Text))

# Deliberately synthetic candidates; this test never reads credential stores.
$cases = @(
    @{ name = 'exact Roslyn cancellation parameter'; line = '"parameters": "request: string, cancellationToken: System.Threading.CancellationToken"'; expected = $false },
    @{ name = 'token named parameter'; line = '"parameters": "token: System.Threading.CancellationToken"'; expected = $false },
    @{ name = 'default cancellation parameter'; line = '"parameters": "token: System.Threading.CancellationToken = default, usuarioId: int"'; expected = $false },
    @{ name = 'token value in same parameters field'; line = '"parameters": "cancellationToken: System.Threading.CancellationToken, token: TEST_CREDENTIAL_CANARY"'; expected = $true },
    @{ name = 'password value in same parameters field'; line = '"parameters": "token: System.Threading.CancellationToken, password: TEST_CREDENTIAL_CANARY"'; expected = $true },
    @{ name = 'type-like token suffix'; line = '"parameters": "token: System.Threading.CancellationToken.TEST_CREDENTIAL_CANARY"'; expected = $true },
    @{ name = 'different JSON field'; line = '"value": "token: System.Threading.CancellationToken"'; expected = $true },
    @{ name = 'ordinary token assignment'; line = 'Token=TEST_CREDENTIAL_CANARY'; expected = $true },
    @{ name = 'ordinary password assignment'; line = 'Password=TEST_CREDENTIAL_CANARY'; expected = $true }
)
foreach ($case in $cases) {
    if ((Test-HighConfidenceSecretLine $case.line) -ne $case.expected) { throw ('Classification failed: ' + $case.name) }
    Write-Output ('PASS: ' + $case.name)
}
Write-Output 'Passed: 9; Failed: 0'
