$ErrorActionPreference = 'Stop'
$tokens = $null; $parseErrors = $null
$ast = [Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot 'opsxj.ps1'), [ref]$tokens, [ref]$parseErrors)
if ($parseErrors.Count) { throw 'OPSXJ parse failed' }
foreach ($name in @('Invoke-OrchestratePublish','Write-OpsxjLog')) {
    $definition = $ast.EndBlock.Statements | Where-Object { $_ -is [Management.Automation.Language.FunctionDefinitionAst] -and $_.Name -eq $name }
    Set-Item -Path "Function:$name" -Value $definition.Body.GetScriptBlock()
}
. (Join-Path $PSScriptRoot 'publish-measurement.ps1')
$script:OpsxjPublishMeasurement = $null
$script:bodyCalls = 0; $script:bodyMode = 'normal'; $script:bodyFailure = $false; $script:writeFailure = $false; $script:stress = $false
function Invoke-OrchestratePublishCore {
    param($RepoRoot,$IssueKey,$SelectRepos,$ForceIncompleteTasks,$RequireValidationEvidence,$TemporaryPublicRepos,$Resume,$AutoMerge,$Output,$Mode)
    $script:bodyCalls++
    $script:bodyMode = if ($Resume) { 'resume' } elseif ($AutoMerge) { 'auto_merge' } else { 'publish' }
    if ($script:OpsxjPublishMeasurement) {
        $checks = @([pscustomobject]@{ name='build'; status='COMPLETED'; conclusion='FAILURE'; detailsUrl='https://github.com/example/repo/actions/runs/700/job/800'; secret='PASSWORD-SENTINEL' })
        if ($script:stress) { $checks = @(1..110 | ForEach-Object { $checks[0] }) }
        Add-OpsxjPublishSnapshotMeasurement -Repository 'MiApp.Services' -Snapshot ([pscustomobject]@{ number=42; headSha=('a'*40); checks=$checks; remoteError='PASSWORD-SENTINEL' })
        Add-OpsxjPublishDecisionMeasurement -Repository 'MiApp.Services' -Action 'ci_failed'
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step 'timing_summary' -Status 'ok' -Message 'PASSWORD-SENTINEL' -Data @{ phases=[ordered]@{ totalMs=12; publishMs=9; secret='PASSWORD-SENTINEL' }; token='PASSWORD-SENTINEL' }
        if ($script:stress) { foreach ($number in 1..1100) { Add-OpsxjPublishDecisionMeasurement -Repository 'MiApp.Services' -Action 'ci_pending' } }
        if ($script:writeFailure) { $script:OpsxjPublishMeasurement.directory = Join-Path $script:OpsxjPublishMeasurement.directory 'missing-child' }
    }
    if ($script:bodyFailure) { throw 'OPSXJ_FIXTURE_FAILED PASSWORD-SENTINEL' }
    if ($Output -eq 'json') { '{"status":"blocked","sameOutput":true}' } else { 'native-output' }
}
function Assert-Measure { param([bool]$Condition,[string]$Message) if (-not $Condition) { throw $Message } }
function Test-Git {
    param([string[]]$Arguments)
    $previous = $ErrorActionPreference
    try { $ErrorActionPreference='Continue'; $result = & git -C $repo @Arguments 2>&1; if ($LASTEXITCODE -ne 0) { throw 'Fixture Git failed' }; return $result }
    finally { $ErrorActionPreference=$previous }
}
$tempRoot = Join-Path ([IO.Path]::GetTempPath()) ('opsxj-publish-measurement-' + [Guid]::NewGuid().ToString('N'))
$repo = Join-Path $tempRoot 'repo'
[void][IO.Directory]::CreateDirectory($repo)
$passed = 0
try {
    [IO.File]::WriteAllText((Join-Path $repo '.gitignore'), ".tmp/`nopenspec/logs/`n")
    [IO.File]::WriteAllText((Join-Path $repo 'seed.txt'), 'preserved')
    [void](Test-Git @('init')); [void](Test-Git @('config','user.email','fixture@example.com')); [void](Test-Git @('config','user.name','fixture'))
    [void](Test-Git @('add','.')); [void](Test-Git @('commit','-m','fixture'))
    $head = (Test-Git @('rev-parse','HEAD')) -join ''
    $result = Invoke-OrchestratePublish -RepoRoot $repo -IssueKey OPSXJ-999 -Output json
    Assert-Measure ($result -eq '{"status":"blocked","sameOutput":true}') 'Disabled output changed'
    Assert-Measure (-not (Test-Path -LiteralPath (Join-Path $repo '.tmp'))) 'Disabled measurement wrote files'
    $passed++
    foreach ($mode in @('publish','resume','auto_merge')) {
        $arguments = @{ RepoRoot=$repo; IssueKey='OPSXJ-999'; Output='json'; MeasurePublish=$true }
        if ($mode -eq 'resume') { $arguments.Resume=$true }; if ($mode -eq 'auto_merge') { $arguments.AutoMerge=$true }
        $beforeCalls=$script:bodyCalls
        $global:LASTEXITCODE=73
        $result = Invoke-OrchestratePublish @arguments
        Assert-Measure ($global:LASTEXITCODE -eq 73) 'Observer changed native exit code'
        Assert-Measure ($result -eq '{"status":"blocked","sameOutput":true}') 'Measured JSON output changed'
        Assert-Measure ($script:bodyCalls -eq $beforeCalls+1 -and $script:bodyMode -eq $mode) 'Workflow invocation/flags changed'
        $passed++
    }
    $reports = @(Get-ChildItem (Join-Path $repo '.tmp/opsxj-publish-measurements/OPSXJ-999') -Recurse -Filter report.json)
    Assert-Measure ($reports.Count -eq 3) 'Session paths collided'
    foreach ($file in $reports) {
        $raw = [IO.File]::ReadAllText($file.FullName); $report = $raw | ConvertFrom-Json
        Assert-Measure (-not $raw.Contains('PASSWORD-SENTINEL') -and -not $raw.Contains('detailsUrl')) 'Sensitive data escaped'
        Assert-Measure ($report.additionalRemoteRequests -eq 0 -and $report.coverage.captureErrors -eq 0) 'Unexpected observer error/remote request'
        Assert-Measure (@($report.events | Where-Object kind -eq remote_snapshot)[0].checks[0].runId -eq '700') 'Run identity missing'
        Assert-Measure ($report.elapsedMs -ge $report.observerSetupMs) 'Monotonic duration inconsistent'
        $markdown = [IO.File]::ReadAllText((Join-Path $file.DirectoryName 'report.md'))
        Assert-Measure ($markdown.Contains('Observed checks') -and $markdown.Contains('Native phases') -and -not $markdown.Contains('PASSWORD-SENTINEL')) 'Readable report is incomplete or unsafe'
    }
    $passed++
    $script:bodyFailure=$true
    try { Invoke-OrchestratePublish -RepoRoot $repo -IssueKey OPSXJ-999 -Output json -MeasurePublish; throw 'Expected failure' }
    catch { Assert-Measure ($_.Exception.Message -eq 'OPSXJ_FIXTURE_FAILED PASSWORD-SENTINEL') 'Original error changed' }
    $script:bodyFailure=$false; $passed++
    $script:writeFailure=$true
    $streams = @(Invoke-OrchestratePublish -RepoRoot $repo -IssueKey OPSXJ-999 -Output json -MeasurePublish 3>&1)
    $result = @($streams | Where-Object { $_ -isnot [Management.Automation.WarningRecord] })
    $writeWarnings = @($streams | Where-Object { $_ -is [Management.Automation.WarningRecord] })
    Assert-Measure ($result.Count -eq 1 -and $result[0] -eq '{"status":"blocked","sameOutput":true}' -and ($writeWarnings -join '') -match 'OPSXJ_MEASUREMENT_WRITE_FAILED') 'Observer write failure changed output'
    $script:bodyFailure=$true
    try { Invoke-OrchestratePublish -RepoRoot $repo -IssueKey OPSXJ-999 -Output json -MeasurePublish 3>$null; throw 'Expected failure' }
    catch { Assert-Measure ($_.Exception.Message -eq 'OPSXJ_FIXTURE_FAILED PASSWORD-SENTINEL') 'Combined failure replaced original error' }
    $script:bodyFailure=$false; $script:writeFailure=$false; $passed++
    $script:stress=$true
    [void](Invoke-OrchestratePublish -RepoRoot $repo -IssueKey OPSXJ-998 -Output json -MeasurePublish)
    $stressFile = Get-ChildItem (Join-Path $repo '.tmp/opsxj-publish-measurements/OPSXJ-998') -Recurse -Filter report.json
    $stressReport = Get-Content $stressFile.FullName -Raw | ConvertFrom-Json
    Assert-Measure ($stressReport.events.Count -eq 1000 -and $stressReport.coverage.droppedEvents -gt 0 -and $stressReport.coverage.truncatedChecks -eq 10) 'Capture limits not enforced'
    $script:stress=$false; $passed++
    $global:LASTEXITCODE=73
    # No origin in this fixture: CI collection must fail locally before any network call.
    $streams = @(Invoke-OrchestratePublish -RepoRoot $repo -IssueKey OPSXJ-995 -Output json -MeasurePublishCi 3>&1)
    $result = @($streams | Where-Object { $_ -isnot [Management.Automation.WarningRecord] })
    Assert-Measure ($result.Count -eq 1 -and $result[0] -eq '{"status":"blocked","sameOutput":true}' -and $global:LASTEXITCODE -eq 73 -and (Test-Path (Join-Path $repo '.tmp/opsxj-publish-measurements/OPSXJ-995'))) 'CI flag did not imply measurement or changed native output/exit code'
    Assert-Measure (($streams -join '') -match 'OPSXJ_SUMMARY_UNAVAILABLE' -and ($streams -join '') -notmatch 'PASSWORD-SENTINEL') 'CI summary failure exposed a secret or did not warn'
    $passed++
    [IO.File]::WriteAllText((Join-Path $repo '.gitignore'), "openspec/logs/`n")
    $streams = @(Invoke-OrchestratePublish -RepoRoot $repo -IssueKey OPSXJ-997 -Output json -MeasurePublish 3>&1)
    $result = @($streams | Where-Object { $_ -isnot [Management.Automation.WarningRecord] })
    $startupWarnings = @($streams | Where-Object { $_ -is [Management.Automation.WarningRecord] })
    Assert-Measure ($result.Count -eq 1 -and $result[0] -eq '{"status":"blocked","sameOutput":true}' -and ($startupWarnings -join '') -match 'OPSXJ_MEASUREMENT_UNAVAILABLE') 'Unsafe output did not isolate startup failure'
    Assert-Measure (-not (Test-Path (Join-Path $repo '.tmp/opsxj-publish-measurements/OPSXJ-997'))) 'Unsafe output was written'
    $passed++
    $linkPath = Join-Path $repo '.tmp/opsxj-publish-measurements/OPSXJ-996'
    $linkTarget = Join-Path $tempRoot 'outside'
    [void][IO.Directory]::CreateDirectory($linkTarget)
    $resolvedLink = [IO.Path]::GetFullPath($linkPath)
    Assert-Measure ($resolvedLink.StartsWith([IO.Path]::GetFullPath($repo) + [IO.Path]::DirectorySeparatorChar)) 'Unsafe junction fixture path'
    try {
        $linkType = if ([Environment]::OSVersion.Platform -eq [PlatformID]::Win32NT) { 'Junction' } else { 'SymbolicLink' }
        [void](New-Item -ItemType $linkType -Path $linkPath -Target $linkTarget)
        try { Assert-PublishMeasurementPath $repo (Join-Path $linkPath 'session'); throw 'Expected junction failure' }
        catch { Assert-Measure ($_.Exception.Message -eq 'OPSXJ_MEASUREMENT_PATH_INVALID') 'Reparse point allowed' }
        Assert-Measure (@(Get-ChildItem -LiteralPath $linkTarget).Count -eq 0) 'Junction target was modified'
        $passed++
    }
    finally { if (Test-Path -LiteralPath $linkPath) { [IO.Directory]::Delete($resolvedLink) } }
    try { Assert-PublishMeasurementPath $repo (Join-Path $tempRoot 'outside'); throw 'Expected path failure' }
    catch { Assert-Measure ($_.Exception.Message -eq 'OPSXJ_MEASUREMENT_PATH_INVALID') 'Outside path allowed' }
    $passed++
    Assert-Measure (((Test-Git @('rev-parse','HEAD')) -join '') -eq $head) 'Observer committed changes'
    Assert-Measure ([IO.File]::ReadAllText((Join-Path $repo 'seed.txt')) -eq 'preserved') 'User file changed'
    Assert-Measure ($null -eq $script:OpsxjPublishMeasurement) 'Observer leaked into subsequent invocation'
    Write-Output "PASS: $passed publish measurement scenarios; wrapper/JSON/errors/sanitization/limits/path compatibility."
}
finally {
    $resolved = [IO.Path]::GetFullPath($tempRoot)
    $tempPrefix = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd([IO.Path]::DirectorySeparatorChar) + [IO.Path]::DirectorySeparatorChar
    if (-not $resolved.StartsWith($tempPrefix) -or [IO.Path]::GetFileName($resolved) -notlike 'opsxj-publish-measurement-*') { throw 'Unsafe fixture cleanup path' }
    Remove-Item -LiteralPath $resolved -Recurse -Force
}
