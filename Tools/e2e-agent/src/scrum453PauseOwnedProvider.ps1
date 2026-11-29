param([Parameter(Mandatory=$true)][int]$ApiProcessId,
      [Parameter(Mandatory=$true)][string]$OwnedStorageRoot)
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
$workspaceRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
$expectedBinary=Join-Path $workspaceRoot '.tmp/scrum453-implementation/artifacts/bin/DocuArchi.Api/debug/DocuArchi.Api.dll'
while([DateTime]::UtcNow -lt $deadline){
    $apiProcess=Get-Process -Id $ApiProcessId -ErrorAction SilentlyContinue
    if($null -eq $apiProcess){throw 'SCRUM453_OWNED_API_EXITED'}
    $apiIdentity=Get-CimInstance Win32_Process -Filter "ProcessId = $ApiProcessId"
    if($apiIdentity.Name -ne 'dotnet.exe' -or $apiIdentity.CommandLine.Replace('/','\').IndexOf($expectedBinary.Replace('/','\'),[StringComparison]::OrdinalIgnoreCase) -lt 0){throw 'SCRUM453_OWNED_API_BINARY_REQUIRED'}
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
