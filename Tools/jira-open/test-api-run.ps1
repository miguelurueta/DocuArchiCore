$ErrorActionPreference = "Stop"

$ApiRunScript = Join-Path $PSScriptRoot "api-run.ps1"

function Write-TestStatus {
    param([string]$Name, [string]$Status)
    Write-Host "[$Status] $Name"
}

function Assert-True {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) {
        throw $Message
    }
}

function Set-TextFile {
    param([string]$Path, [string]$Content)
    $directory = Split-Path -Parent $Path
    if (-not (Test-Path -LiteralPath $directory)) {
        New-Item -ItemType Directory -Path $directory -Force | Out-Null
    }
    Set-Content -LiteralPath $Path -Value $Content -Encoding UTF8
}

function Get-FreePort {
    $listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, 0)
    $listener.Start()
    $port = $listener.LocalEndpoint.Port
    $listener.Stop()
    return $port
}

function New-FakeDotnet {
    param([string]$Root)
    $bin = Join-Path $Root "fake-bin"
    New-Item -ItemType Directory -Path $bin -Force | Out-Null
    $server = Join-Path $bin "fake-dotnet-server.ps1"
    Set-TextFile $server @'
$urls = "http://localhost:5022"
$argLine = [string]$env:FAKE_DOTNET_ARGS
if ($argLine -match '--urls\s+"([^"]+)"') {
    $urls = $matches[1]
}
elseif ($argLine -match '--urls\s+([^\s]+)') {
    $urls = $matches[1]
}

$uri = [uri]$urls
$hostPart = if ($uri.Host -eq "0.0.0.0") { "localhost" } else { $uri.Host }
$address = if ($hostPart -eq "localhost") { [System.Net.IPAddress]::Loopback } else { [System.Net.IPAddress]::Parse($hostPart) }
$listener = [System.Net.Sockets.TcpListener]::new($address, $uri.Port)
$listener.Start()
try {
    while ($true) {
        $client = $listener.AcceptTcpClient()
        $stream = $client.GetStream()
        $buffer = New-Object byte[] 4096
        $read = $stream.Read($buffer, 0, $buffer.Length)
        $request = [Text.Encoding]::ASCII.GetString($buffer, 0, $read)
        $firstLine = ($request -split "`r?`n")[0]
        $path = ""
        if ($firstLine -match '^\S+\s+(\S+)\s+HTTP/') {
            $path = $matches[1]
        }

        $statusLine = "HTTP/1.1 404 Not Found"
        $contentType = "text/plain"
        $body = ""
        $servedSwagger = $false
        if ($path -eq "/swagger/v1/swagger.json") {
            $statusLine = "HTTP/1.1 200 OK"
            $contentType = "application/json"
            if ($env:FAKE_DOTNET_SWAGGER_INVALID -eq "1") {
                $body = '{"openapi":"3.0.1","info":{"title":"Fake","version":"v1"},"paths":{}}'
            }
            else {
                $body = '{"openapi":"3.0.1","info":{"title":"Fake","version":"v1"},"paths":{"/ping":{"get":{"responses":{"200":{"description":"OK"}}}}},"components":{"schemas":{}}}'
            }
            $servedSwagger = $true
        }
        elseif ($path -eq "/health") {
            $statusLine = "HTTP/1.1 200 OK"
            $body = "OK"
        }

        $bytes = [Text.Encoding]::UTF8.GetBytes($body)
        $header = "$statusLine`r`nContent-Type: $contentType`r`nContent-Length: $($bytes.Length)`r`nConnection: close`r`n`r`n"
        $headerBytes = [Text.Encoding]::ASCII.GetBytes($header)
        $stream.Write($headerBytes, 0, $headerBytes.Length)
        if ($bytes.Length -gt 0) {
            $stream.Write($bytes, 0, $bytes.Length)
        }
        $stream.Flush()
        $client.Close()
        if ($servedSwagger) {
            break
        }
    }
}
finally {
    $listener.Stop()
}
'@
    $cmd = Join-Path $bin "dotnet.cmd"
    Set-TextFile $cmd "@echo off`r`nset FAKE_DOTNET_ARGS=%*`r`npowershell -NoProfile -ExecutionPolicy Bypass -File `"$server`"`r`n"
    return $bin
}

function Invoke-ApiRun {
    param(
        [string]$RepoRoot,
        [string]$WorkspaceRoot,
        [string]$FakeBin,
        [string[]]$ExtraArgs = @(),
        [switch]$InvalidSwagger
    )

    $oldPath = $env:PATH
    $oldInvalidSwagger = $env:FAKE_DOTNET_SWAGGER_INVALID
    if (-not [string]::IsNullOrWhiteSpace($FakeBin)) {
        $env:PATH = "$FakeBin;$oldPath"
    }
    if ($InvalidSwagger) {
        $env:FAKE_DOTNET_SWAGGER_INVALID = "1"
    }
    try {
        $commandArgs = @(
            "-NoProfile",
            "-ExecutionPolicy", "Bypass",
            "-File", $ApiRunScript,
            "-RepoRoot", $RepoRoot,
            "-WorkspaceRoot", $WorkspaceRoot,
            "-Output", "json",
            "-SkipDoctor"
        ) + $ExtraArgs

        $outputText = & powershell @commandArgs 2>&1
        $exitCode = $LASTEXITCODE
        $json = $null
        if (-not [string]::IsNullOrWhiteSpace(($outputText -join "`n"))) {
            $json = ($outputText -join "`n") | ConvertFrom-Json
        }
        [pscustomobject]@{
            ExitCode = $exitCode
            Output = ($outputText -join "`n")
            Json = $json
        }
    }
    finally {
        $env:PATH = $oldPath
        $env:FAKE_DOTNET_SWAGGER_INVALID = $oldInvalidSwagger
    }
}

function New-TestWorkspace {
    param(
        [switch]$CatalogOnly,
        [string]$ApiProjectFile = "DocuArchi.Api.csproj",
        [switch]$MissingDtoRepo
    )

    $root = Join-Path ([System.IO.Path]::GetTempPath()) ("api-run-" + [guid]::NewGuid().ToString("N"))
    $workspaceRoot = Join-Path $root "workspace"
    $repoRoot = Join-Path $workspaceRoot "DocuArchiCore"
    New-Item -ItemType Directory -Path (Join-Path $repoRoot "openspec\context") -Force | Out-Null

    $repos = @(
        [ordered]@{ name = "DocuArchiCore"; canonicalName = "DocuArchiCore"; role = "coordinator"; relativePath = "."; remoteUrl = "https://example.invalid/DocuArchiCore.git"; projectFile = "DocuArchiCore.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
        [ordered]@{ name = "DocuArchi.Api"; canonicalName = "DocuArchi.Api"; role = "api-boundary"; relativePath = "..\DocuArchi.Api"; remoteUrl = "https://example.invalid/DocuArchi.Api.git"; projectFile = $ApiProjectFile; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
        [ordered]@{ name = "MiApp.DTOs"; canonicalName = "MiApp.DTOs"; role = "dto"; relativePath = "..\MiApp.DTOs"; remoteUrl = "https://example.invalid/MiApp.DTOs.git"; projectFile = "MiApp.DTOs.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
        [ordered]@{ name = "DocuArchiCore.Web"; canonicalName = "DocuArchiCore.Web"; role = "web"; relativePath = "..\DocuArchiCore.Web"; remoteUrl = "https://example.invalid/DocuArchiCore.Web.git"; projectFile = "DocuArchiCore.Web.csproj"; requiredForBackendBuild = $false; optional = $true; materializeOnlyOnExplicitImpact = $true; allowedBaseBranches = @("main"); validationCommands = @() }
    )

    $catalog = [ordered]@{
        schemaVersion = "1.0.0"
        catalogVersion = "test"
        workspace = [ordered]@{
            name = "Test Workspace"
            solutionRelativePath = "DocuArchiCore.sln"
        }
        repos = $repos
        allowedProjectReferences = @(
            [ordered]@{ from = "DocuArchiCore"; to = @("DocuArchi.Api", "MiApp.DTOs") },
            [ordered]@{ from = "DocuArchi.Api"; to = @("MiApp.DTOs") },
            [ordered]@{ from = "MiApp.DTOs"; to = @() },
            [ordered]@{ from = "DocuArchiCore.Web"; to = @() }
        )
    }
    Set-TextFile (Join-Path $repoRoot "openspec\context\repo-catalog.json") ($catalog | ConvertTo-Json -Depth 10)
    Set-TextFile (Join-Path $repoRoot "DocuArchiCore.csproj") '<Project Sdk="Microsoft.NET.Sdk"></Project>'

    if (-not $CatalogOnly) {
        $apiRoot = Join-Path $workspaceRoot "DocuArchi.Api"
        New-Item -ItemType Directory -Path (Join-Path $apiRoot "Properties") -Force | Out-Null
        Set-TextFile (Join-Path $apiRoot $ApiProjectFile) @'
<Project Sdk="Microsoft.NET.Sdk.Web">
  <ItemGroup>
    <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
  </ItemGroup>
</Project>
'@
        Set-TextFile (Join-Path $apiRoot "Properties\launchSettings.json") '{ "profiles": { "http": { "commandName": "Project" } } }'
        if (-not $MissingDtoRepo) {
            New-Item -ItemType Directory -Path (Join-Path $workspaceRoot "MiApp.DTOs") -Force | Out-Null
            Set-TextFile (Join-Path $workspaceRoot "MiApp.DTOs\MiApp.DTOs.csproj") '<Project Sdk="Microsoft.NET.Sdk"></Project>'
        }
    }

    [pscustomobject]@{
        Root = $root
        WorkspaceRoot = $workspaceRoot
        RepoRoot = $repoRoot
    }
}

function Test-ApiRunCase {
    param([string]$Name, [scriptblock]$Body)
    try {
        & $Body
        Write-TestStatus $Name "PASS"
    }
    catch {
        Write-TestStatus $Name "FAIL"
        throw
    }
}

Test-ApiRunCase "catalog-only ValidateOnly warns without claiming Swagger" {
    $ws = New-TestWorkspace -CatalogOnly
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly")
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. Output: $($result.Output)"
        Assert-True ($result.Json.workspaceMode -eq "CATALOG_ONLY") "Expected CATALOG_ONLY."
        Assert-True (-not [bool]$result.Json.swaggerValidated) "Expected no real Swagger validation."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "catalog-only normal run fails" {
    $ws = New-TestWorkspace -CatalogOnly
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin
        Assert-True ($result.ExitCode -ne 0) "Expected failure."
        Assert-True ($result.Json.status -eq "FAIL") "Expected FAIL."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "invalid catalog fails with runtime error" {
    $ws = New-TestWorkspace -CatalogOnly
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        Set-Content -LiteralPath (Join-Path $ws.RepoRoot "openspec\context\repo-catalog.json") -Value "{ invalid" -Encoding UTF8
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly")
        Assert-True ($result.ExitCode -ne 0) "Expected invalid catalog failure."
        Assert-True ($result.Output.Contains("invalid JSON")) "Expected invalid JSON diagnostic."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "DocuArchiCore project is rejected" {
    $ws = New-TestWorkspace -ApiProjectFile "DocuArchiCore.csproj"
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly")
        Assert-True ($result.ExitCode -ne 0) "Expected failure."
        Assert-True ($result.Output.Contains("DocuArchi.Api.csproj")) "Expected project contract error."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "partial workspace missing API reference fails before startup" {
    $ws = New-TestWorkspace -MissingDtoRepo
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly")
        Assert-True ($result.ExitCode -ne 0) "Expected failure."
        Assert-True (@($result.Json.errors | Where-Object { $_.code -eq "missing_project_reference_repo" -or $_.code -eq "missing_project_reference" }).Count -ge 1) "Expected missing reference."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "API project file missing fails before startup" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        Remove-Item -LiteralPath (Join-Path $ws.WorkspaceRoot "DocuArchi.Api\DocuArchi.Api.csproj") -Force
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly")
        Assert-True ($result.ExitCode -ne 0) "Expected missing project failure."
        Assert-True ($result.Output.Contains("API project file not found")) "Expected missing project diagnostic."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "missing launch profile fails before startup" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        Set-Content -LiteralPath (Join-Path $ws.WorkspaceRoot "DocuArchi.Api\Properties\launchSettings.json") -Value '{ "profiles": { "https": { "commandName": "Project" } } }' -Encoding UTF8
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly")
        Assert-True ($result.ExitCode -ne 0) "Expected missing profile failure."
        Assert-True (@($result.Json.errors | Where-Object { $_.code -eq "launch_profile_missing" }).Count -eq 1) "Expected launch_profile_missing."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "ValidateOnly starts fake API validates Swagger and cleans process" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    $port = Get-FreePort
    try {
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly", "-NoBrowser", "-Port", "$port", "-TimeoutSeconds", "10")
        Assert-True ($result.ExitCode -eq 0) "Expected success. Output: $($result.Output)"
        Assert-True ($result.Json.swaggerValidated -eq $true) "Expected Swagger validated."
        Assert-True ($null -eq $result.Json.processId) "Expected process cleaned in ValidateOnly."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "default occupied port uses alternate port" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    $listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, 5022)
    $listenerStarted = $false
    try {
        try {
            $listener.Start()
            $listenerStarted = $true
        }
        catch [System.Net.Sockets.SocketException] {
            # Port 5022 is already occupied in this environment, which still satisfies
            # the precondition for validating alternate-port selection.
        }
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly", "-NoBrowser", "-TimeoutSeconds", "10")
        Assert-True ($result.ExitCode -eq 0) "Expected alternate port success. Output: $($result.Output)"
        Assert-True ($result.Json.port -ne 5022) "Expected alternate port."
        Assert-True (@($result.Json.warnings | Where-Object { $_.code -eq "alternate_port" }).Count -eq 1) "Expected alternate_port warning."
    }
    finally {
        if ($listenerStarted) { $listener.Stop() }
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "invalid Swagger fails contract validation" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    $port = Get-FreePort
    try {
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -InvalidSwagger -ExtraArgs @("-ValidateOnly", "-NoBrowser", "-Port", "$port", "-TimeoutSeconds", "10")
        Assert-True ($result.ExitCode -ne 0) "Expected invalid Swagger failure."
        Assert-True (@($result.Json.errors | Where-Object { $_.code -eq "swagger_unreachable" }).Count -eq 1) "Expected swagger_unreachable."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "Codespaces bind URL is accepted" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    $port = Get-FreePort
    try {
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly", "-NoBrowser", "-Urls", "http://0.0.0.0:$port", "-TimeoutSeconds", "10")
        Assert-True ($result.ExitCode -eq 0) "Expected success. Output: $($result.Output)"
        Assert-True ($result.Json.urls -eq "http://0.0.0.0:$port") "Expected bind URL preserved."
        Assert-True ($result.Json.swaggerUrl -like "http://localhost:$port/*") "Expected localhost validation URL."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "actual startup project and issue reach the delivery verifier" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    $originalApiRunScript = $script:ApiRunScript
    try {
        $helper = Join-Path $ws.RepoRoot 'Tools/jira-open/local-delivery.cjs'
        Set-TextFile $helper @'
const fs = require('node:fs'), path = require('node:path');
const [mode, root, actualProject, issue] = process.argv.slice(2);
const expected = path.resolve(root, '../DocuArchi.Api/DocuArchi.Api.csproj');
if (mode !== 'api-check-project' || path.resolve(actualProject || '.') !== expected || issue !== 'SCRUM-999') process.exit(1);
fs.writeFileSync(path.join(__dirname, 'verifier-project.json'), JSON.stringify({actualProject, issue}));
process.stdout.write(JSON.stringify({state:'not_required'}));
'@
        $fixtureApiRunScript = Join-Path (Split-Path -Parent $helper) 'api-run.ps1'
        Copy-Item -LiteralPath $originalApiRunScript -Destination $fixtureApiRunScript
        $script:ApiRunScript = $fixtureApiRunScript
        $port = Get-FreePort
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @('-ValidateOnly', '-NoBrowser', '-IssueKey', 'SCRUM-999', '-Port', "$port", '-TimeoutSeconds', '10')
        Assert-True ($result.ExitCode -eq 0) "Expected validated startup with actual project. Output: $($result.Output)"
        $observed = Get-Content (Join-Path (Split-Path -Parent $helper) 'verifier-project.json') -Raw | ConvertFrom-Json
        Assert-True ($observed.issue -eq 'SCRUM-999') 'Verifier must receive the selected issue.'
        Assert-True ([IO.Path]::GetFullPath($observed.actualProject) -eq [IO.Path]::GetFullPath((Join-Path $ws.WorkspaceRoot 'DocuArchi.Api/DocuArchi.Api.csproj'))) 'Verifier must receive the actual startup project.'
    }
    finally {
        $script:ApiRunScript = $originalApiRunScript
        $fixtureRoot = [IO.Path]::GetFullPath($ws.Root)
        if (-not $fixtureRoot.StartsWith([IO.Path]::GetFullPath([IO.Path]::GetTempPath()), [StringComparison]::OrdinalIgnoreCase)) { throw 'Unsafe fixture cleanup path.' }
        Remove-Item -LiteralPath $fixtureRoot -Recurse -Force
    }
}

Test-ApiRunCase "required local delivery blocks before process creation" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        Set-TextFile (Join-Path $ws.RepoRoot 'openspec/changes/scrum-999-test/orchestration-state.json') '{"issueKey":"SCRUM-999","localDelivery":{"policy":"required"}}'
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @('-ValidateOnly', '-NoBrowser')
        Assert-True ($result.ExitCode -ne 0) 'Expected pending delivery failure.'
        Assert-True (@($result.Json.errors | Where-Object code -eq 'local_delivery_pending').Count -eq 1) 'Expected local_delivery_pending.'
        Assert-True (-not $result.Json.processId) 'No API process may start before delivery is verified.'
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ApiRunCase "ValidateOnly and KeepRunning conflict" {
    $ws = New-TestWorkspace
    $fakeBin = New-FakeDotnet -Root $ws.Root
    try {
        $result = Invoke-ApiRun -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -FakeBin $fakeBin -ExtraArgs @("-ValidateOnly", "-KeepRunning")
        Assert-True ($result.ExitCode -ne 0) "Expected conflict failure."
        Assert-True ($result.Output.Contains("mutually exclusive")) "Expected clear conflict."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}
