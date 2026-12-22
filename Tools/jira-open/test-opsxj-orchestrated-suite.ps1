$ErrorActionPreference = "Stop"

Write-Output 'RUN test-local-delivery.cjs'
& node --test (Join-Path $PSScriptRoot 'test-local-delivery.cjs')
if ($LASTEXITCODE -ne 0) { throw 'OPSXJ test failed: test-local-delivery.cjs' }

Write-Output 'RUN test-jira-batch.cjs'
& node --test (Join-Path $PSScriptRoot 'test-jira-batch.cjs')
if ($LASTEXITCODE -ne 0) {
    throw 'OPSXJ test failed: test-jira-batch.cjs'
}

Write-Output 'RUN test-publish-report.cjs'
& node --test (Join-Path $PSScriptRoot 'test-publish-report.cjs')
if ($LASTEXITCODE -ne 0) { throw 'OPSXJ test failed: test-publish-report.cjs' }

$tests = @(
    "test-ci-plan-transport.ps1",
    "test-workspace-guard-inventory.ps1",
    "test-code-readability.ps1",
    "test-opsxj-pr-composition-strategy.ps1",
    "test-opsxj-multirepo-dependency-flow.ps1",
    "test-opsxj-orchestrate-impact-classification.ps1",
    "test-opsxj-orchestrate-worktree-flow.ps1",
    "test-opsxj-orchestrate-publish-flow.ps1",
    "test-publish-measurement.ps1",
    "test-opsxj-orchestrate-new-architecture-tasks.ps1",
    "test-opsxj-orchestration-state.ps1",
    "test-opsxj-orchestrate-status.ps1",
    "test-opsxj-stability-flow.ps1",
    "test-api-run.ps1",
    "test-opsxj-architecture-review-gate.ps1",
    "test-opsxj-validation-evidence.ps1",
    "test-opsxj-same-change-evidence.ps1",
    "test-opsxj-immutable-check-summary.ps1",
    "test-opsxj-prompt-review.ps1",
    "test-opsxj-orchestrate-archive-flow.ps1",
    "test-opsxj-local-delivery-flow.ps1",
    "test-opsxj-tooling-governance-guard.ps1",
    "test-validation-gate.ps1",
    "test-opsxj-workspace-guard-cli-flow.ps1"
)

foreach ($test in $tests) {
    $path = Join-Path $PSScriptRoot $test
    if (-not (Test-Path -LiteralPath $path)) {
        throw "OPSXJ test not found: $test"
    }

    Write-Output "RUN $test"
    & powershell -NoProfile -ExecutionPolicy Bypass -File $path
    if ($LASTEXITCODE -ne 0) {
        throw "OPSXJ test failed: $test"
    }
}

Write-Output "PASS: opsxj orchestrated suite completed."
