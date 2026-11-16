param([switch]$Apply, [switch]$Undo)
$ErrorActionPreference = 'Stop'
if ($Apply -and $Undo) { throw 'DNS_FIX_MODE_INVALID' }
$localRoot = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../../.local/email-tests')).Path
$backup = Join-Path $localRoot 'azure-dns-rules.json'
$resultPath = Join-Path $localRoot 'azure-dns-fix-result.json'
$tag = 'DocuArchi SCRUM-246 local Azure DNS'
$result = [ordered]@{ mode=if($Undo){'undo'}elseif($Apply){'apply'}else{'plan'}; generalAdapterDnsChanged=$false; changesApplied=$false }
try {
    $cfg = Get-Content -LiteralPath (Join-Path $localRoot 'email.local.json') -Raw | ConvertFrom-Json
    $hosts = @()
    foreach ($connection in @([string]$cfg.EmailDispatch.Broker.ConnectionString,[string]$cfg.EmailDispatch.AzureAcs.ConnectionString)) {
        $entry = $connection -split ';' | Where-Object {$_ -match '(?i)^endpoint='} | Select-Object -First 1
        $target = [Uri]($entry -replace '(?i)^endpoint=','')
        if (-not ($target.DnsSafeHost.EndsWith('.servicebus.windows.net') -or $target.DnsSafeHost.EndsWith('.communication.azure.com'))) { throw 'DNS_FIX_HOST_INVALID' }
        $hosts += $target.DnsSafeHost
    }
    $hosts = @($hosts | Select-Object -Unique)
    if ($hosts.Count -ne 2) { throw 'DNS_FIX_HOST_COUNT_INVALID' }
    $result.targetCount = $hosts.Count
    $result.nameServers = @('1.1.1.1','8.8.8.8')
    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = [Security.Principal.WindowsPrincipal]::new($identity)
    $result.administrator = $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
    if (($Apply -or $Undo) -and -not $result.administrator) { throw 'DNS_FIX_ADMIN_REQUIRED' }
    $rules = @(Get-DnsClientNrptRule)
    if ($Undo) {
        if (-not (Test-Path -LiteralPath $backup)) { throw 'DNS_FIX_BACKUP_REQUIRED' }
        $saved = @(Get-Content -LiteralPath $backup -Raw | ConvertFrom-Json)
        foreach ($item in $saved) {
            $rule = $rules | Where-Object {$_.Name -eq $item.name} | Select-Object -First 1
            if ($null -eq $rule) { continue }
            if ($rule.Comment -ne $tag -or @($rule.Namespace).Count -ne 1 -or $hosts -notcontains $rule.Namespace[0] -or $rule.Namespace[0] -ne $item.host) { throw 'DNS_FIX_RULE_IDENTITY_CHANGED' }
            Remove-DnsClientNrptRule -Name $rule.Name -Force
        }
        $result.changesApplied = $true
        $result.ownedRulesRemoved = $true
    } else {
        foreach ($hostName in $hosts) {
            $conflict = $rules | Where-Object {$_.Namespace -contains $hostName -and $_.Comment -ne $tag}
            if ($conflict) { throw 'DNS_FIX_EXISTING_RULE_CONFLICT' }
        }
        if ($Apply) {
            $owned = @()
            foreach ($hostName in $hosts) {
                $rule = $rules | Where-Object {$_.Namespace -contains $hostName -and $_.Comment -eq $tag} | Select-Object -First 1
                if ($null -eq $rule) {
                    $rule = Add-DnsClientNrptRule -Namespace $hostName -NameServers @('1.1.1.1','8.8.8.8') -Comment $tag -PassThru
                }
                $owned += [pscustomobject]@{name=$rule.Name;host=$hostName;comment=$tag}
                # Save each owned rule as it is created, so a partial apply is reversible.
                [IO.File]::WriteAllText($backup,($owned | ConvertTo-Json -Depth 4),[Text.UTF8Encoding]::new($false))
            }
            $result.changesApplied = $true
            $result.ownedRuleCount = $owned.Count
            # Clear only matching target cache entries is unavailable; no global cache/adapter changes.
        }
    }
} catch {
    $message = $_.Exception.Message
    $result.code = if($message -match '^DNS_FIX_[A-Z_]+$'){$message}else{'DNS_FIX_OPERATION_FAILED'}
} finally {
    $json = $result | ConvertTo-Json -Depth 5
    [IO.File]::WriteAllText($resultPath,$json,[Text.UTF8Encoding]::new($false))
    Write-Output $json
}
