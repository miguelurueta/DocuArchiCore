# Optional local observer. CI enrichment is a separate read-only subprocess.
function Invoke-OpsxjPublishSummary {
    param([hashtable]$Context, [switch]$CollectCi)
    $info = New-Object Diagnostics.ProcessStartInfo
    $info.FileName = 'node'
    $helper = Join-Path $PSScriptRoot 'publish-report.cjs'
    if ($helper.Contains('"') -or $Context.repoRoot.Contains('"')) { throw 'OPSXJ_REPORT_PATH_INVALID' }
    $info.Arguments = '"' + $helper + '" --repo-root "' + $Context.repoRoot.TrimEnd('\') + '" --issue ' + $Context.issueKey
    if ($CollectCi) { $info.Arguments += ' --collect-ci' }
    $info.WorkingDirectory = $Context.repoRoot
    $info.UseShellExecute = $false; $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true; $info.RedirectStandardError = $true
    $process = New-Object Diagnostics.Process
    $process.StartInfo = $info
    try {
        [void]$process.Start()
        $stdout = $process.StandardOutput.ReadToEndAsync()
        $stderr = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit(55000)) { $process.Kill(); throw 'OPSXJ_REPORT_TIMEOUT' }
        if ($process.ExitCode -ne 0) { throw 'OPSXJ_REPORT_UNAVAILABLE' }
        return $stdout.GetAwaiter().GetResult().Trim()
    }
    finally { $process.Dispose() }
}

function Invoke-PublishMeasurementGitRead {
    param([string]$RepoRoot, [string]$Arguments)
    $info = New-Object System.Diagnostics.ProcessStartInfo
    $info.FileName = 'git'
    $info.Arguments = $Arguments
    $info.WorkingDirectory = $RepoRoot
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $process = New-Object System.Diagnostics.Process
    $process.StartInfo = $info
    try {
        [void]$process.Start()
        $stdout = $process.StandardOutput.ReadToEndAsync()
        $stderr = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit(5000)) { $process.Kill(); throw 'OPSXJ_MEASUREMENT_GIT_TIMEOUT' }
        return @{ exitCode = $process.ExitCode; text = $stdout.GetAwaiter().GetResult().Trim() }
    }
    finally { $process.Dispose() }
}

function Assert-PublishMeasurementPath {
    param([string]$RepoRoot, [string]$Directory)
    $root = [IO.Path]::GetFullPath($RepoRoot).TrimEnd([IO.Path]::DirectorySeparatorChar)
    $target = [IO.Path]::GetFullPath($Directory)
    if (-not $target.StartsWith($root + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'OPSXJ_MEASUREMENT_PATH_INVALID' }
    $cursor = $target
    while ($cursor -and $cursor -ne $root) {
        if (Test-Path -LiteralPath $cursor) {
            if (([IO.File]::GetAttributes($cursor) -band [IO.FileAttributes]::ReparsePoint) -ne 0) { throw 'OPSXJ_MEASUREMENT_PATH_INVALID' }
        }
        $cursor = [IO.Path]::GetDirectoryName($cursor)
    }
}

function Start-OpsxjPublishMeasurement {
    param([string]$RepoRoot, [string]$IssueKey, [string]$Mode)
    if ($IssueKey -notmatch '^[A-Za-z]+-[0-9]+$') { throw 'OPSXJ_MEASUREMENT_ISSUE_INVALID' }
    $timer = [Diagnostics.Stopwatch]::StartNew()
    $startedAtUtc = [DateTime]::UtcNow.ToString('o')
    $issue = $IssueKey.ToUpperInvariant()
    $session = [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ') + '-' + [Guid]::NewGuid().ToString('N')
    $relative = '.tmp/opsxj-publish-measurements/' + $issue + '/' + $session
    $directory = Join-Path $RepoRoot $relative
    Assert-PublishMeasurementPath -RepoRoot $RepoRoot -Directory $directory
    $ignored = Invoke-PublishMeasurementGitRead $RepoRoot ('check-ignore --quiet -- ' + $relative + '/report.json')
    $tracked = Invoke-PublishMeasurementGitRead $RepoRoot 'ls-files -- .tmp/opsxj-publish-measurements/'
    if ($ignored.exitCode -ne 0 -or $tracked.exitCode -ne 0 -or $tracked.text) { throw 'OPSXJ_MEASUREMENT_OUTPUT_NOT_IGNORED' }
    $head = Invoke-PublishMeasurementGitRead $RepoRoot 'rev-parse HEAD'
    if ($head.exitCode -ne 0 -or $head.text -notmatch '^[a-fA-F0-9]{40}$') { throw 'OPSXJ_MEASUREMENT_HEAD_UNAVAILABLE' }
    if (Test-Path -LiteralPath $directory) { throw 'OPSXJ_MEASUREMENT_SESSION_EXISTS' }
    [void][IO.Directory]::CreateDirectory($directory)
    return @{
        schemaVersion = 1; issueKey = $issue; sessionId = $session; mode = $Mode
        repoRoot = $RepoRoot; directory = $directory; relativePath = $relative
        startedAtUtc = $startedAtUtc; baselineHead = $head.text
        timer = $timer; setupMs = $timer.ElapsedMilliseconds
        events = (New-Object 'System.Collections.Generic.List[object]'); droppedEvents = 0
        truncatedChecks = 0; captureErrors = 0; outcome = 'returned'; workflowErrorCode = $null
    }
}

function Get-PublishMeasurementToken {
    param([object]$Value, [string[]]$Allowed)
    if ([string]$Value -in $Allowed) { return [string]$Value }
    return $null
}

function Add-PublishMeasurementEvent {
    param([hashtable]$Event)
    $context = $script:OpsxjPublishMeasurement
    if (-not $context) { return }
    if ($context.events.Count -ge 1000) { $context.droppedEvents++; return }
    $Event['elapsedMs'] = $context.timer.ElapsedMilliseconds
    $Event['eventId'] = $context.events.Count + 1
    $context.events.Add($Event)
}

function Add-OpsxjPublishLogMeasurement {
    param([string]$Step, [string]$Status, [hashtable]$Data)
    try {
        $knownSteps = @('timing_summary','tasks_validation','architecture_review_gate','validation_evidence','workspace_guard_result','workspace_guard_blocked','pr_dependency_gate','pr_composition_strategy','orchestrate_publish_resume_transition','orchestrate_publish_repo_skip','orchestrate_publish_repo_pr','orchestrate_publish_repo_no_diff','orchestrate_publish_traceability_pr_present','orchestrate_publish_traceability_skip','repo_visibility_public','repo_visibility_private','repo_visibility_skip','preflight','git_preflight')
        $stepName = Get-PublishMeasurementToken $Step $knownSteps
        if (-not $stepName) { return }
        $event = @{ kind = 'native_log'; step = $stepName; status = (Get-PublishMeasurementToken $Status @('ok','error','warning','blocked','pending','skipped')) }
        $event.repository = Get-PublishMeasurementToken $Data.repo @('DocuArchiCore','DocuArchi.Api','MiApp.DTOs','MiApp.Services','MiApp.Repository','MiApp.Models','DocuArchiCore.Abstractions','DocuArchiCore.Web')
        if ([string]$Data.sha -match '^[a-fA-F0-9]{40}$') { $event.sha = [string]$Data.sha }
        foreach ($key in @('pr','url')) {
            if ([string]$Data[$key] -match '^https://github\.com/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+/pull/([0-9]{1,10})$') { $event.prNumber = [long]$Matches[1] }
        }
        if ([string]$Data.errorCode -match '^OPSXJ_[A-Z0-9_]{1,96}$') { $event.errorCode = [string]$Data.errorCode }
        if ($Data.durationMs -is [int] -or $Data.durationMs -is [long] -or $Data.durationMs -is [double]) { if ($Data.durationMs -ge 0) { $event.durationMs = $Data.durationMs } }
        if ($stepName -eq 'timing_summary' -and $Data.phases) {
            $phases = @{}
            foreach ($name in @('preflightMs','impactDetectionMs','publishMs','publicPrivateOpenMs','publicPrivateCloseMs','totalMs')) {
                if ($Data.phases.Contains($name) -and $Data.phases[$name] -ge 0) { $phases[$name] = [double]$Data.phases[$name] }
            }
            $event.phasesMs = $phases
        }
        Add-PublishMeasurementEvent $event
    }
    catch { $script:OpsxjPublishMeasurement.captureErrors++ }
}

function Add-OpsxjPublishSnapshotMeasurement {
    param([string]$Repository, [object]$Snapshot)
    try {
        if ($Repository -notin @('DocuArchiCore','DocuArchi.Api','MiApp.DTOs','MiApp.Services','MiApp.Repository','MiApp.Models','DocuArchiCore.Abstractions','DocuArchiCore.Web')) { return }
        $checks = New-Object 'System.Collections.Generic.List[object]'
        $sourceChecks = @($Snapshot.checks)
        $script:OpsxjPublishMeasurement.truncatedChecks += [Math]::Max(0, $sourceChecks.Count - 100)
        foreach ($check in @($sourceChecks | Select-Object -First 100)) {
            $runId = $null; $jobId = $null
            if ([string]$check.detailsUrl -match '^https://github\.com/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+/actions/runs/([0-9]+)(?:/job/([0-9]+))?/?$') { $runId = $Matches[1]; $jobId = $Matches[2] }
            $checks.Add(@{
                name = (Get-PublishMeasurementToken $check.name @('Detect immutable validation plan','Immutable validation gate','CI flow summary','Validate immutable unit','Validate immutable unit / Validate immutable multi-repo unit','Validate submitted documentation without heavy build','build','test'))
                status = (Get-PublishMeasurementToken ([string]$check.status).ToLowerInvariant() @('queued','in_progress','completed','pending','waiting','requested'))
                conclusion = (Get-PublishMeasurementToken ([string]$check.conclusion).ToLowerInvariant() @('success','failure','skipped','cancelled','neutral','timed_out','action_required','stale'))
                runId = $runId; jobId = $jobId
            })
        }
        $head = $null; $number = $null
        if ([string]$Snapshot.headSha -match '^[a-fA-F0-9]{40}$') { $head = [string]$Snapshot.headSha }
        if ([string]$Snapshot.number -match '^[0-9]{1,10}$') { $number = [long]$Snapshot.number }
        Add-PublishMeasurementEvent @{ kind = 'remote_snapshot'; repository = $Repository; headSha = $head; prNumber = $number; checks = @($checks.ToArray()) }
    }
    catch { $script:OpsxjPublishMeasurement.captureErrors++ }
}

function Add-OpsxjPublishDecisionMeasurement {
    param([string]$Repository, [string]$Action)
    try {
        if ($Repository -notin @('DocuArchiCore','DocuArchi.Api','MiApp.DTOs','MiApp.Services','MiApp.Repository','MiApp.Models','DocuArchiCore.Abstractions','DocuArchiCore.Web')) { return }
        $descriptions = @{
            ci_failed = 'The current gate rejected failed or skipped checks.'
            ci_pending = 'Remote validation is pending.'; ci_missing = 'Required checks have not been reported.'
            waiting_dependencies = 'Dependencies must be merged first.'; blocked = 'The workflow reported a blocker; inspect controlled codes and native logs.'
            merged = 'The pull request is merged.'; ready_to_merge = 'The current gate accepts the checks.'
            ci_rerun = 'The workflow restarted validation for updated dependencies.'
            not_required = 'This repository does not require a functional pull request.'
            pr_created = 'A functional pull request was created.'; pr_exists = 'A functional pull request already exists.'; pr_missing = 'A functional pull request is missing.'
            no_diff = 'No functional difference was found.'; tracked = 'Repository is tracked.'
        }
        if ($descriptions.ContainsKey($Action)) { Add-PublishMeasurementEvent @{ kind = 'decision'; repository = $Repository; action = $Action; description = $descriptions[$Action] } }
    }
    catch { $script:OpsxjPublishMeasurement.captureErrors++ }
}

function Complete-OpsxjPublishMeasurement {
    param([hashtable]$Context)
    $bodyEndMs = $Context.timer.ElapsedMilliseconds
    Assert-PublishMeasurementPath $Context.repoRoot $Context.directory
    $ignored = Invoke-PublishMeasurementGitRead $Context.repoRoot ('check-ignore --quiet -- ' + $Context.relativePath + '/report.json')
    $tracked = Invoke-PublishMeasurementGitRead $Context.repoRoot 'ls-files -- .tmp/opsxj-publish-measurements/'
    if ($ignored.exitCode -ne 0 -or $tracked.exitCode -ne 0 -or $tracked.text) { throw 'OPSXJ_MEASUREMENT_OUTPUT_NOT_IGNORED' }
    $report = [ordered]@{
        schemaVersion = 1; issueKey = $Context.issueKey; sessionId = $Context.sessionId; mode = $Context.mode
        startedAtUtc = $Context.startedAtUtc; endedAtUtc = [DateTime]::UtcNow.ToString('o')
        baselineHead = $Context.baselineHead; invocationOutcome = $Context.outcome; workflowErrorCode = $Context.workflowErrorCode
        elapsedMs = $bodyEndMs; publishBodyElapsedMs = $bodyEndMs - $Context.setupMs; observerSetupMs = $Context.setupMs; additionalRemoteRequests = 0
        coverage = @{ interval = 'publish call including observer setup; dispatcher preflight, lock and report finalization excluded'; captureErrors = $Context.captureErrors; droppedEvents = $Context.droppedEvents; truncatedChecks = $Context.truncatedChecks }
        unavailable = @('ciQueueTimeMs','humanWaitTimeMs','billingCost','completeCommitCount','completeWorkflowRetryCount','measuredSavingsPercent','validationUnitId','runAttempt','checkDurationMs')
        events = @($Context.events.ToArray())
    }
    $utf8 = New-Object Text.UTF8Encoding($false)
    $lines = New-Object 'System.Collections.Generic.List[string]'
    $lines.Add('# OPSXJ publish measurement')
    $lines.Add('')
    $lines.Add(('Issue: {0}; mode: {1}; invocation: {2}; elapsed: {3} ms.' -f $Context.issueKey,$Context.mode,$Context.outcome,$bodyEndMs))
    $lines.Add(('Workflow error code: {0}' -f $Context.workflowErrorCode))
    $lines.Add('Invocation returned does not mean merged or CI passed. No extra remote requests. Overlapping phases are not summed.')
    $lines.Add('')
    $lines.Add('| Repository | Decision | Description |')
    $lines.Add('|---|---|---|')
    foreach ($event in $Context.events) {
        if ($event.kind -eq 'decision') { $lines.Add(('| {0} | {1} | {2} |' -f $event.repository,$event.action,$event.description)) }
    }
    $lines.Add('')
    $lines.Add('## Native phases (may overlap; do not sum)')
    $lines.Add('')
    $lines.Add('| Phase | Duration ms |')
    $lines.Add('|---|---|')
    foreach ($event in $Context.events) {
        if ($event.kind -eq 'native_log' -and $event.phasesMs) {
            foreach ($phase in @($event.phasesMs.GetEnumerator() | Sort-Object Key)) { $lines.Add(('| {0} | {1} |' -f $phase.Key,$phase.Value)) }
        }
    }
    $lines.Add('')
    $lines.Add('## Observed checks')
    $lines.Add('')
    $lines.Add('| Repository | PR | Check | Status | Conclusion | Run | Job |')
    $lines.Add('|---|---|---|---|---|---|---|')
    foreach ($event in $Context.events) {
        if ($event.kind -eq 'remote_snapshot') {
            foreach ($check in $event.checks) { $lines.Add(('| {0} | {1} | {2} | {3} | {4} | {5} | {6} |' -f $event.repository,$event.prNumber,$check.name,$check.status,$check.conclusion,$check.runId,$check.jobId)) }
        }
    }
    $lines.Add('')
    $lines.Add(('Coverage: {0} capture errors; {1} dropped events; {2} truncated checks. CI queue, human wait, billing, complete commit/retry counts and savings are unavailable.' -f $Context.captureErrors,$Context.droppedEvents,$Context.truncatedChecks))
    [IO.File]::WriteAllText((Join-Path $Context.directory 'report.md'), ($lines -join "`n") + "`n", $utf8)
    $report['observerFinalizeMsBeforeJsonWrite'] = $Context.timer.ElapsedMilliseconds - $bodyEndMs
    [IO.File]::WriteAllText((Join-Path $Context.directory 'report.json'), ($report | ConvertTo-Json -Depth 12), $utf8)
    $Context.timer.Stop()
}
