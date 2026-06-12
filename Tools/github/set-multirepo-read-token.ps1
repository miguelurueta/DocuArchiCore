param(
    [string[]] $Repositories = @(
        "miguelurueta/DocuArchiCore",
        "miguelurueta/DocuArchi.Api",
        "miguelurueta/DocuArchiCore.Abstractions",
        "miguelurueta/MiApp.DTOs",
        "miguelurueta/MiApp.Models",
        "miguelurueta/MiApp.Repository",
        "miguelurueta/MiApp.Services"
    ),

    [string] $SecretName = "MULTIREPO_READ_TOKEN"
)

$ErrorActionPreference = "Stop"

if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
    throw "GitHub CLI 'gh' is required. Install it and run 'gh auth login' before using this script."
}

$authStatus = gh auth status 2>&1
if ($LASTEXITCODE -ne 0) {
    throw "GitHub CLI is not authenticated. Run 'gh auth login' before using this script.`n$authStatus"
}

$secureToken = Read-Host "Paste the fine-grained PAT for $SecretName" -AsSecureString
$tokenPtr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureToken)

try {
    $token = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($tokenPtr)

    if ([string]::IsNullOrWhiteSpace($token)) {
        throw "Token value cannot be empty."
    }

    foreach ($repo in $Repositories) {
        Write-Host "Configuring $SecretName in $repo"
        $token | gh secret set $SecretName --repo $repo

        if ($LASTEXITCODE -ne 0) {
            throw "Failed to configure $SecretName in $repo."
        }
    }

    Write-Host "Secret configured successfully."
}
finally {
    if ($tokenPtr -ne [IntPtr]::Zero) {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($tokenPtr)
    }

    Remove-Variable token -ErrorAction SilentlyContinue
    Remove-Variable secureToken -ErrorAction SilentlyContinue
}
