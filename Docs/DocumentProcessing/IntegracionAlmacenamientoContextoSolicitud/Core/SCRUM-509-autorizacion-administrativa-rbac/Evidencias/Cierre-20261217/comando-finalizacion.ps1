$ErrorActionPreference='Stop'
$savedToken509=$env:GITHUB_TOKEN
try {
    $token509=(& gh auth token 2>$null | Out-String).Trim()
    if($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($token509)){throw 'GITHUB_AUTH_UNAVAILABLE'}
    $env:GITHUB_TOKEN=$token509
    $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED='1'
    $env:OPSXJ_OPENSPEC_REVIEWED_BY='Usuario (aprobada)'
    $output509=@(& ./Tools/jira-open/opsxj.ps1 orchestrate:archive SCRUM-509 -Finalize -NonInteractive)
    $output509 | ForEach-Object {if($_ -is [string]){Write-Output $_}}
    $result509=@($output509 | Where-Object {$_ -isnot [string] -and $_.state -eq 'completed'})
    if($result509.Count -ne 1 -or -not $result509[0].remoteVerified){throw 'ARCHIVE_CLOSURE_NOT_VERIFIED'}
    $result509[0] | ConvertTo-Json -Depth 24 | Set-Content -LiteralPath .tmp/scrum509-archive-completed.json -Encoding UTF8
    'SCRUM509_ARCHIVE_AND_JIRA_CLOSURE_VERIFIED'
} finally {$env:GITHUB_TOKEN=$savedToken509;$token509=$null}
