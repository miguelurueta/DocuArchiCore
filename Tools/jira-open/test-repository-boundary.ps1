param(
    [string]$RepositoryProjectPath
)

$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$coordinatorRoot = Resolve-Path (Join-Path $scriptDir "..\..")
$multiRepoRoot = Split-Path -Parent $coordinatorRoot

if ([string]::IsNullOrWhiteSpace($RepositoryProjectPath)) {
    $RepositoryProjectPath = Join-Path $multiRepoRoot "MiApp.Repository\MiApp.Repository.csproj"
}

if (-not (Test-Path -LiteralPath $RepositoryProjectPath)) {
    Write-Error "Repository project not found: $RepositoryProjectPath"
    exit 2
}

$checks = @(
    @{
        Name = "Cross-repo Compile Include"
        Pattern = '<Compile\s+Include="\.\.\\'
    },
    @{
        Name = "Repository references Services"
        Pattern = '<ProjectReference\s+Include="\.\.\\MiApp\.Services\\'
    }
)

$violations = @()
foreach ($check in $checks) {
    $matches = Select-String -LiteralPath $RepositoryProjectPath -Pattern $check.Pattern
    foreach ($match in $matches) {
        $violations += [pscustomobject]@{
            Check = $check.Name
            Line = $match.LineNumber
            Text = $match.Line.Trim()
        }
    }
}

if ($violations.Count -gt 0) {
    Write-Host "Repository boundary violations found in $RepositoryProjectPath" -ForegroundColor Red
    foreach ($violation in $violations) {
        Write-Host ("[{0}] line {1}: {2}" -f $violation.Check, $violation.Line, $violation.Text)
    }
    exit 1
}

Write-Host "Repository boundary guard passed: no cross-repo Compile Include and no Repository -> Services reference."
