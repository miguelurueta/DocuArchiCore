param([Parameter(Mandatory=$true)][int]$ApiProcessId,
      [Parameter(Mandatory=$true)][string]$OwnedStorageRoot,
      [string]$ExpectedApiBinaryPath,
      [string]$ExpectedApiBinarySha256,
      [int]$RunnerProcessId=0,
      [ValidateSet('scrum453','scrum509-existing')][string]$Scenario='scrum453',
      [ValidateRange(1,360)][int]$HoldSeconds=18,
      [string]$ExpectedProviderPath,
      [string]$ExpectedProviderSha256)
$ErrorActionPreference='Stop'
trap {
    $safeId=($_.FullyQualifiedErrorId -replace '[^A-Za-z0-9_.,-]','_')
    [Console]::Error.WriteLine('SCRUM453_FAULT_BOOTSTRAP_'+$safeId)
    exit 1
}
$resolvedStorage=[IO.Path]::GetFullPath($OwnedStorageRoot)
$expectedParent=[IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\')
$workspaceRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
if($Scenario -eq 'scrum509-existing'){
    $ownedParent=[IO.Path]::GetFullPath((Join-Path $workspaceRoot '.tmp/scrum509-e2ed')).TrimEnd('\')
    if([IO.Path]::GetDirectoryName($resolvedStorage) -ne $ownedParent -or [IO.Path]::GetFileName($resolvedStorage) -notmatch '^scrum509-e2ed-[a-f0-9]{32}$'){throw 'SCRUM509_OWNED_RUNTIME_REQUIRED'}
    $markerPath=Join-Path $resolvedStorage 'owner.json'
    if(-not (Test-Path -LiteralPath $markerPath)){throw 'SCRUM509_OWNERSHIP_MARKER_REQUIRED'}
    $marker=Get-Content -LiteralPath $markerPath -Raw | ConvertFrom-Json
    if($marker.runnerPid -ne $RunnerProcessId -or $marker.apiPid -ne $ApiProcessId -or $marker.scenario -cne 'scrum509-existing'){throw 'SCRUM509_OWNERSHIP_MARKER_MISMATCH'}
    if([string]::IsNullOrWhiteSpace($ExpectedProviderPath) -or $ExpectedProviderSha256 -notmatch '^[a-fA-F0-9]{64}$' -or
       [IO.Path]::GetFileName($ExpectedProviderPath) -ine 'tesseract.exe' -or -not (Test-Path -LiteralPath $ExpectedProviderPath) -or
       (Get-FileHash -LiteralPath $ExpectedProviderPath -Algorithm SHA256).Hash -ne $ExpectedProviderSha256){throw 'SCRUM509_PROVIDER_PROOF_REQUIRED'}
}elseif([IO.Path]::GetDirectoryName($resolvedStorage) -ne $expectedParent -or [IO.Path]::GetFileName($resolvedStorage) -notmatch '^s453-[a-f0-9]{8}$'){
    throw 'SCRUM453_OWNED_STORAGE_REQUIRED'
}
$expectedBinary=Join-Path $workspaceRoot '.tmp/scrum453-implementation/artifacts/bin/DocuArchi.Api/debug/DocuArchi.Api.dll'
$explicitBinary=-not [string]::IsNullOrWhiteSpace($ExpectedApiBinaryPath)
if($Scenario -eq 'scrum509-existing' -and (-not $explicitBinary -or $RunnerProcessId -le 0)){throw 'SCRUM509_EXPLICIT_API_PROOF_REQUIRED'}
if($explicitBinary -or $ExpectedApiBinarySha256 -or $RunnerProcessId -ne 0){
    if(-not $explicitBinary -or $ExpectedApiBinarySha256 -notmatch '^[a-fA-F0-9]{64}$' -or $RunnerProcessId -le 0){throw 'SCRUM453_EXPLICIT_API_PROOF_REQUIRED'}
    $expectedBinary=[IO.Path]::GetFullPath($ExpectedApiBinaryPath)
    $allowedApiRoot=[IO.Path]::GetFullPath((Join-Path $workspaceRoot '../DocuArchi.Api/bin')).TrimEnd('\')+'\'
    $allowedArtifactsRoot=[IO.Path]::GetFullPath((Join-Path $workspaceRoot '.tmp')).TrimEnd('\')+'\'
    if([IO.Path]::GetFileName($expectedBinary) -ne 'DocuArchi.Api.dll' -or
       (-not $expectedBinary.StartsWith($allowedApiRoot,[StringComparison]::OrdinalIgnoreCase) -and
        -not $expectedBinary.StartsWith($allowedArtifactsRoot,[StringComparison]::OrdinalIgnoreCase))){throw 'SCRUM453_EXPLICIT_API_PATH_REJECTED'}
    if(-not (Test-Path -LiteralPath $expectedBinary) -or (Get-FileHash -LiteralPath $expectedBinary -Algorithm SHA256).Hash -ne $ExpectedApiBinarySha256){throw 'SCRUM453_EXPLICIT_API_HASH_MISMATCH'}
}
# The fault affects only a direct provider child of this runner's API process.
# Its actual engine runs again on retry; no job status, snapshot or document is rewritten.
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class Scrum453OwnedProviderFault {
    [DllImport("ntdll.dll")] public static extern int NtSuspendProcess(IntPtr handle);
    [DllImport("ntdll.dll")] public static extern int NtResumeProcess(IntPtr handle);
}
'@
$deadline=[DateTime]::UtcNow.AddSeconds(60)
'SCRUM453_OWNED_PROVIDER_WATCH_READY'
while([DateTime]::UtcNow -lt $deadline){
    $apiProcess=Get-Process -Id $ApiProcessId -ErrorAction SilentlyContinue
    if($null -eq $apiProcess){throw 'SCRUM453_OWNED_API_EXITED'}
    $apiIdentity=Get-CimInstance Win32_Process -Filter "ProcessId = $ApiProcessId"
    if($apiIdentity.Name -ne 'dotnet.exe' -or $apiIdentity.CommandLine.Replace('/','\').IndexOf($expectedBinary.Replace('/','\'),[StringComparison]::OrdinalIgnoreCase) -lt 0){throw 'SCRUM453_OWNED_API_BINARY_REQUIRED'}
    if($explicitBinary){
        $runnerIdentity=Get-CimInstance Win32_Process -Filter "ProcessId = $RunnerProcessId"
        $expectedRunner=Join-Path $workspaceRoot 'Tools/e2e-agent/run-scrum453-live.cjs'
        if($Scenario -eq 'scrum509-existing'){$expectedRunner=Join-Path $workspaceRoot 'Tools/e2e-agent/run-scrum509-existing-data.cjs'}
        if($apiIdentity.ParentProcessId -ne $RunnerProcessId -or $runnerIdentity.Name -ne 'node.exe' -or
           [string]::IsNullOrWhiteSpace($runnerIdentity.CommandLine) -or
           $runnerIdentity.CommandLine.Replace('/','\').IndexOf($expectedRunner.Replace('/','\'),[StringComparison]::OrdinalIgnoreCase) -lt 0){throw 'SCRUM453_OWNED_API_PARENT_REQUIRED'}
    }
    $children=Get-CimInstance Win32_Process -Filter "ParentProcessId = $ApiProcessId"
    foreach($candidate in $children){
        if([string]::IsNullOrEmpty($candidate.CommandLine)){continue}
        if($Scenario -eq 'scrum509-existing'){
            if($candidate.Name -ine 'tesseract.exe' -or [string]::IsNullOrWhiteSpace($candidate.ExecutablePath) -or
               [IO.Path]::GetFullPath($candidate.ExecutablePath) -ine [IO.Path]::GetFullPath($ExpectedProviderPath)){continue}
            if($candidate.CommandLine.Replace('/','\').IndexOf(($resolvedStorage.TrimEnd('\')+'\'),[StringComparison]::OrdinalIgnoreCase) -lt 0){continue}
        }elseif($candidate.Name -notmatch '^(ocrmypdf|python|python3)\.exe$'){continue}
        # The actual engine may copy input into its private workspace; select a
        # document-processing invocation, never a --version probe.
        if($candidate.CommandLine -notmatch '(?i)\.(pdf|tiff?|png|jpe?g)(["\s]|$)'){continue}
        $provider=Get-Process -Id $candidate.ProcessId -ErrorAction Stop
        if([Scrum453OwnedProviderFault]::NtSuspendProcess($provider.Handle) -ne 0){throw 'SCRUM453_PROVIDER_SUSPEND_FAILED'}
        'SCRUM453_OWNED_PROVIDER_SUSPENDED'
        # Bounded fault: release the process even if the runner is interrupted.
        try {
            $releaseAt=[DateTime]::UtcNow.AddSeconds($HoldSeconds)
            while(-not $provider.HasExited -and [DateTime]::UtcNow -lt $releaseAt){Start-Sleep -Milliseconds 250}
        }
        finally {
            if(-not $provider.HasExited){[void][Scrum453OwnedProviderFault]::NtResumeProcess($provider.Handle)}
            $provider.Dispose()
        }
        exit 0
    }
    Start-Sleep -Milliseconds 100
}
throw 'SCRUM453_OWNED_PROVIDER_NOT_OBSERVED'
