param()
$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$privateRoot = Join-Path $root '.local/email-tests/worker-da'
$proofPath = Join-Path $privateRoot 'runtime-verification.json'
$profilePath = Join-Path $privateRoot 'email.da.manual.private.json'
$centralPath = Join-Path $root '.local/email-tests/sanitization/private-api/appsettings.Development.private.json'
$environmentPath = Join-Path $privateRoot 'manual-environment.json'
$apiRoot = [IO.Path]::GetFullPath((Join-Path $root '../DocuArchi.Api'))
$launchPath = Join-Path $apiRoot 'Properties/launchSettings.json'
if (-not (Test-Path -LiteralPath $proofPath) -or -not (Test-Path -LiteralPath $profilePath)) { throw 'EMAIL_DA_VERIFIED_PROFILE_REQUIRED' }
$proof = [IO.File]::ReadAllText($proofPath) | ConvertFrom-Json
$config = [IO.File]::ReadAllText($profilePath) | ConvertFrom-Json
if ($proof.passed -ne $true -or $proof.processStopped -ne $true -or $proof.gracefulShutdownVerified -ne $true -or
    $proof.runtimeProbe.dispatchAlias -ne 'DA' -or $proof.runtimeProbe.workerInstances -ne 1 -or
    $proof.runtimeProbe.recoveryInstances -ne 1 -or $proof.runtimeProbe.healthySamples -lt 10 -or
    $proof.legacyCancellationPreserved -ne $true -or $proof.runtimeProbe.businessDocumentSourceDenied -ne $true -or
    $proof.runtimeProbe.attachmentsEnabled -ne $true -or
    $proof.configurationSource -ne 'central_private_file_with_nonsensitive_environment_overrides') { throw 'EMAIL_DA_RUNTIME_NOT_VERIFIED' }
if (([DateTime]::UtcNow - [DateTime]::Parse($proof.finishedAtUtc).ToUniversalTime()).TotalHours -gt 24) { throw 'EMAIL_DA_RUNTIME_PROOF_EXPIRED' }
if ($config.'EmailDispatch:DefaultDbAlias' -ne 'DA' -or $config.'EmailDispatch:AcceptedSourceDbAliases:0' -ne 'WF' -or
    $config.'EmailDispatch:Broker:UseAzureServiceBus' -ne $true -or $config.'EmailDispatch:Attachments:Enabled' -ne $true) { throw 'EMAIL_DA_PROFILE_INVALID' }
$servicesDll = Join-Path $apiRoot 'bin/Debug/net10.0/MiApp.Services.dll'
if ((Get-FileHash -LiteralPath $servicesDll -Algorithm SHA256).Hash.ToLowerInvariant() -ne $proof.servicesBinarySha256) { throw 'EMAIL_DA_BINARIES_CHANGED_AFTER_VERIFICATION' }
$originalContent = [IO.File]::ReadAllText($launchPath)
$launch = $originalContent | ConvertFrom-Json
$previousProfiles = @{}
foreach ($item in $launch.profiles.PSObject.Properties) { $previousProfiles[$item.Name] = $item.Value | ConvertTo-Json -Depth 20 -Compress }
$environment = [IO.File]::ReadAllText($environmentPath) | ConvertFrom-Json
if ($environment.DOCUARCHI_EMAIL_CONFIG_FILE -ne $centralPath -or
    $environment.EmailDispatch__Broker__UseAzureServiceBus -ne 'true' -or
    $environment.EmailDispatch__Attachments__Enabled -ne 'true' -or
    $null -ne $environment.PSObject.Properties['DOTNET_STARTUP_HOOKS']) { throw 'EMAIL_DA_MANUAL_ENVIRONMENT_INVALID' }
foreach ($name in $environment.PSObject.Properties.Name) {
    if ($name -match '(?i)(connectionstrings|jwt|password|accesskey|credential)') { throw 'EMAIL_DA_SENSITIVE_ENVIRONMENT_OVERRIDE_FORBIDDEN' }
}
$newProfile = [ordered]@{
    commandName='Project';dotnetRunMessages=$true;launchBrowser=$false;applicationUrl='http://localhost:5022';
    environmentVariables=$environment
}
$legacyOwnedProfile = [ordered]@{
    commandName='Project';dotnetRunMessages=$true;launchBrowser=$false;applicationUrl='http://localhost:5022';
    environmentVariables=[ordered]@{ASPNETCORE_ENVIRONMENT='Development';DOTNET_ENVIRONMENT='Development';DOCUARCHI_EMAIL_CONFIG_FILE=$profilePath}
}
$writeRequired = $false
if ($null -ne $launch.profiles.PSObject.Properties['EmailDaManual']) {
    $existing = $launch.profiles.EmailDaManual | ConvertTo-Json -Depth 20 -Compress
    if ($existing -ne ($newProfile | ConvertTo-Json -Depth 20 -Compress)) {
        if ($existing -ne ($legacyOwnedProfile | ConvertTo-Json -Depth 20 -Compress)) { throw 'EMAIL_DA_PROFILE_ALREADY_EXISTS_WITH_OTHER_SETTINGS' }
        $launch.profiles.EmailDaManual = $newProfile
        $writeRequired = $true
    }
} else {
    $launch.profiles | Add-Member -NotePropertyName EmailDaManual -NotePropertyValue $newProfile
    $writeRequired = $true
}
if ($writeRequired) {
    $backup = Join-Path $privateRoot 'launchSettings.before.json'
    if (-not (Test-Path -LiteralPath $backup)) { Copy-Item -LiteralPath $launchPath -Destination $backup }
    $temporary = Join-Path (Split-Path -Parent $launchPath) ('launchSettings.' + [Guid]::NewGuid().ToString('N') + '.tmp')
    [IO.File]::WriteAllText($temporary,($launch | ConvertTo-Json -Depth 20),[Text.UTF8Encoding]::new($false))
    if ([IO.File]::ReadAllText($launchPath) -ne $originalContent) { throw 'EMAIL_DA_LAUNCH_SETTINGS_CHANGED_DURING_INSTALLATION' }
    [IO.File]::Replace($temporary,$launchPath,(Join-Path $privateRoot ('launchSettings.replacement-backup.' + [Guid]::NewGuid().ToString('N') + '.json')))
}
$installed = [IO.File]::ReadAllText($launchPath) | ConvertFrom-Json
foreach ($name in $previousProfiles.Keys) {
    if ($name -ne 'EmailDaManual' -and ($installed.profiles.$name | ConvertTo-Json -Depth 20 -Compress) -ne $previousProfiles[$name]) { throw 'EMAIL_DA_EXISTING_PROFILE_CHANGED' }
}
[ordered]@{profile='EmailDaManual';installed=$true;existingProfilesPreserved=$true;
    centralCredentialsFileUsed=$true;sensitiveEnvironmentOverridesPresent=$false;
    runtimeProbePersistedInLaunchSettings=$false;commonAttachmentsEnabled=$true;businessDocumentSourceConnected=$false;permanentWindowsServiceInstalled=$false} |
    ConvertTo-Json | Set-Content -LiteralPath (Join-Path $privateRoot 'profile-installation.json') -Encoding UTF8
Write-Output 'EMAIL_DA_MANUAL_PROFILE_INSTALLED'
