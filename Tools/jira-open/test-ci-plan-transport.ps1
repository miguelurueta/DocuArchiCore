$ErrorActionPreference = 'Stop'
$transportScript = Join-Path $PSScriptRoot 'ci-plan-transport.ps1'
$temporaryRoot = Join-Path ([IO.Path]::GetTempPath()) ('opsxj-plan-transport-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temporaryRoot | Out-Null

function Assert-Condition([bool]$Condition, [string]$Message) {
    if (-not $Condition) { throw $Message }
}

try {
    $paths = @(1..5000 | ForEach-Object { 'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/Evidencias/recorrido-real-' + $_ + '/tablas-antes-y-despues.json' })
    $plan = [ordered]@{
        status = 'ready'; requiresHeavyValidation = $true
        validationUnitId = 'sha256:891ddfbf850fc1f7ad44f595415655f1595332fa398bd547e9e224ab727ca68a'
        functionalSha = '30ca626ee1fcee2e48c864e2f973d484805cd59b'
        profiles = @('backend', 'docs', 'e2e-node'); requiredChecks = @('backend-build', 'docs-structure', 'node-e2e')
        changedPaths = $paths; postSnapshotChangedPaths = @()
        materializedHeads = @(@{ repo = 'DocuArchiCore'; sha = '30ca626ee1fcee2e48c864e2f973d484805cd59b' })
    }
    $json = $plan | ConvertTo-Json -Depth 8
    $file = Join-Path $temporaryRoot 'validation-plan.json'
    [IO.File]::WriteAllText($file, $json, [Text.UTF8Encoding]::new($false))
    $legacy = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($json))
    Assert-Condition ([Text.Encoding]::Unicode.GetByteCount($legacy) -gt 1048576) 'Fixture must reproduce the rejected GitHub output size.'
    $encoded = & $transportScript -Mode Encode -InputPath $file
    Assert-Condition ([Text.Encoding]::Unicode.GetByteCount($encoded) -lt 524288) 'Compressed transport must leave output headroom.'
    $decoded = & $transportScript -Mode Decode -Transport $encoded
    Assert-Condition ($decoded -ceq $json) 'Compression must preserve the complete JSON, including all paths and checks.'
    $restored = $decoded | ConvertFrom-Json
    Assert-Condition ($restored.changedPaths.Count -eq 5000 -and $restored.requiresHeavyValidation -and $restored.validationUnitId -eq $plan.validationUnitId) 'Immutable unit and full scope must survive transport.'
    $legacyDecoded = & $transportScript -Mode Decode -Transport $legacy
    Assert-Condition ($legacyDecoded -ceq $json) 'Existing Base64 callers must remain compatible.'
    $rejected = $false
    try { & $transportScript -Mode Decode -Transport 'gzip:not-base64!' | Out-Null }
    catch { $rejected = $_.Exception.Message -eq 'OPSXJ_PLAN_TRANSPORT_INVALID' }
    Assert-Condition $rejected 'Malformed compressed transport must fail explicitly.'
    Write-Output ('PASS: plan transport; 5000 paths retained; legacy output {0} bytes; compressed output {1} bytes; immutable checks preserved; legacy decode and invalid payload covered.' -f [Text.Encoding]::Unicode.GetByteCount($legacy), [Text.Encoding]::Unicode.GetByteCount($encoded))
}
finally {
    $resolved = [IO.Path]::GetFullPath($temporaryRoot)
    $expectedParent = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd([IO.Path]::DirectorySeparatorChar) + [IO.Path]::DirectorySeparatorChar
    if (-not $resolved.StartsWith($expectedParent, [StringComparison]::OrdinalIgnoreCase) -or -not ([IO.Path]::GetFileName($resolved)).StartsWith('opsxj-plan-transport-')) { throw 'Unsafe test cleanup path.' }
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
