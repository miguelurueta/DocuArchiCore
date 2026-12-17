param([Parameter(Mandatory=$true)][int]$ApiProcessId,
      [Parameter(Mandatory=$true)][string]$OwnedStorageRoot,
      [string]$ExpectedApiBinaryPath,
      [string]$ExpectedApiBinarySha256,
      [int]$RunnerProcessId=0)
$ErrorActionPreference='Stop'
trap {
    $safeId=($_.FullyQualifiedErrorId -replace '[^A-Za-z0-9_.,-]','_')
    [Console]::Error.WriteLine('SCRUM453_FAULT_BOOTSTRAP_'+$safeId)
    exit 1
}
$resolvedStorage=[IO.Path]::GetFullPath($OwnedStorageRoot)
$expectedParent=[IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\')
if([IO.Path]::GetDirectoryName($resolvedStorage) -ne $expectedParent -or [IO.Path]::GetFileName($resolvedStorage) -notmatch '^s453-[a-f0-9]{8}$'){
    throw 'SCRUM453_OWNED_STORAGE_REQUIRED'
}
$workspaceRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
$expectedBinary=Join-Path $workspaceRoot '.tmp/scrum453-implementation/artifacts/bin/DocuArchi.Api/debug/DocuArchi.Api.dll'
$explicitBinary=-not [string]::IsNullOrWhiteSpace($ExpectedApiBinaryPath)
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
while([DateTime]::UtcNow -lt $deadline){
    $apiProcess=Get-Process -Id $ApiProcessId -ErrorAction SilentlyContinue
    if($null -eq $apiProcess){throw 'SCRUM453_OWNED_API_EXITED'}
    $apiIdentity=Get-CimInstance Win32_Process -Filter "ProcessId = $ApiProcessId"
    if($apiIdentity.Name -ne 'dotnet.exe' -or $apiIdentity.CommandLine.Replace('/','\').IndexOf($expectedBinary.Replace('/','\'),[StringComparison]::OrdinalIgnoreCase) -lt 0){throw 'SCRUM453_OWNED_API_BINARY_REQUIRED'}
    if($explicitBinary){
        $runnerIdentity=Get-CimInstance Win32_Process -Filter "ProcessId = $RunnerProcessId"
        $expectedRunner=Join-Path $workspaceRoot 'Tools/e2e-agent/run-scrum453-live.cjs'
        if($apiIdentity.ParentProcessId -ne $RunnerProcessId -or $runnerIdentity.Name -ne 'node.exe' -or
           [string]::IsNullOrWhiteSpace($runnerIdentity.CommandLine) -or
           $runnerIdentity.CommandLine.Replace('/','\').IndexOf($expectedRunner.Replace('/','\'),[StringComparison]::OrdinalIgnoreCase) -lt 0){throw 'SCRUM453_OWNED_API_PARENT_REQUIRED'}
    }
    $children=Get-CimInstance Win32_Process -Filter "ParentProcessId = $ApiProcessId"
    foreach($candidate in $children){
        if($candidate.Name -notmatch '^(ocrmypdf|python|python3)\.exe$' -or [string]::IsNullOrEmpty($candidate.CommandLine)){continue}
        # The actual engine may copy input into its private workspace; select a
        # document-processing invocation, never a --version probe.
        if($candidate.CommandLine -notmatch '(?i)\.(pdf|tiff?|png|jpe?g)(["\s]|$)'){continue}
        $provider=Get-Process -Id $candidate.ProcessId -ErrorAction Stop
        if([Scrum453OwnedProviderFault]::NtSuspendProcess($provider.Handle) -ne 0){throw 'SCRUM453_PROVIDER_SUSPEND_FAILED'}
        'SCRUM453_OWNED_PROVIDER_SUSPENDED'
        # Bounded fault: release the process even if the runner is interrupted.
        try { Start-Sleep -Seconds 18 }
        finally {
            if(-not $provider.HasExited){[void][Scrum453OwnedProviderFault]::NtResumeProcess($provider.Handle)}
            $provider.Dispose()
        }
        exit 0
    }
    Start-Sleep -Milliseconds 100
}
throw 'SCRUM453_OWNED_PROVIDER_NOT_OBSERVED'
