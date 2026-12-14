$ErrorActionPreference = 'Stop'
$root = $env:DOC_FIXTURE_ROOT
$sourceRoot = $env:DOC_SOURCE_ROOT
$tokens = $null; $parseErrors = $null
$ast = [Management.Automation.Language.Parser]::ParseFile((Join-Path $sourceRoot 'Tools/jira-open/opsxj.ps1'), [ref]$tokens, [ref]$parseErrors)
if ($parseErrors.Count) { throw 'Parser PowerShell fallo' }
$functionNode = $ast.Find({ param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Assert-ArchitectureReviewGate' }, $true)
. ([scriptblock]::Create($functionNode.Extent.Text))
$global:gateMode = 'required'
function Get-ArchitectureReviewGateMode { $global:gateMode }
function Get-OrchestratorWorkspaceRoot { Split-Path $root -Parent }
function Get-SyncImpactEntries {
    [pscustomobject]@{ repo='DocuArchiCore'; impact='yes'; impactType='implementation_required' }
    if ($global:contextImpact) { $global:contextImpact }
}
function Resolve-RepoRootForCatalogName { param($WorkspaceRoot,$RepoName) Join-Path $root ".context/$RepoName" }
function Get-ToolConfig { @{ gitBaseBranch='main' } }
function Get-OrchestratedRepoBaseRef { 'main' }
function Invoke-GitAtRepoRoot {
    param($RepoRoot, [string[]]$CliArgs)
    $output = & git -C $RepoRoot @CliArgs
    if ($LASTEXITCODE -ne 0) { throw 'Git fallo' }
    return ($output -join [Environment]::NewLine)
}
function Write-OpsxjLog {}
function Test-ApiErrorImplementationReview {}
function Test-LegibilidadCodigoImplementado {}
function Test-ArchitectureReviewHasBlockingFindings { $false }
$global:nodeCalls = 0
$global:nodeFailure = $false
function node {
    param([Parameter(ValueFromRemainingArguments=$true)]$Arguments)
    $global:nodeCalls++
    if ($global:nodeFailure) {
        $global:LASTEXITCODE = 1
        '{"status":"failed","findings":["DOC_SIGNATURE: Servicio.cs: metodo inconsistente"]}'
    }
    else {
        $global:LASTEXITCODE = 0
        '{"status":"passed","cached":false,"reportPath":"local.json"}'
    }
}
$change = Join-Path $root 'openspec/changes/change-local'
$head = (& git -C $root rev-parse HEAD).Trim()
@{ skill='backend-architecture-review'; reviewedAtUtc='2026-10-30T12:00:00Z'; commitSha=$head; status='passed'; findings=@() } |
    ConvertTo-Json | Set-Content (Join-Path $change 'architecture-review.json')
function Ejecutar-GatePrueba {
    Assert-ArchitectureReviewGate -RepoRoot $root -ChangeName change-local -IssueKey TEST-1 -Mode test -FlowName publish
}
function Comprobar-Bloqueo {
    param([string]$Expected)
    $failed = $false
    try { Ejecutar-GatePrueba }
    catch {
        if ($_.Exception.Message -notmatch $Expected) { throw }
        $failed = $true
    }
    if (-not $failed) { throw ('No bloqueo: ' + $Expected) }
}
Set-Content (Join-Path $change 'design.md') 'Diseno historico sin nueva politica'
Ejecutar-GatePrueba
if ($global:nodeCalls -ne 0) { throw 'Reviso cambio historico inadvertidamente' }
Set-Content (Join-Path $change 'design.md') '<!-- documentation-local-policy: v1 -->'
Comprobar-Bloqueo 'DOC_LOCAL_POLICY_REQUIRED'
@{ schemaVersion=1; scopes=@() } | ConvertTo-Json | Set-Content (Join-Path $change 'local-documentation.json')
Comprobar-Bloqueo 'DOC_LOCAL_SCOPE'
Set-Content (Join-Path $root 'Module/Servicio.cs') 'class Servicio {}'
@{ schemaVersion=1; notApplicable=@{kind='tooling';reason='Solo herramientas'} } | ConvertTo-Json | Set-Content (Join-Path $change 'local-documentation.json')
Comprobar-Bloqueo 'DOC_LOCAL_NOT_APPLICABLE'
$scope = 'Docs/Architecture/Core/Fixture/documentation-local.json'
@{ schemaVersion=1; scopes=@($scope) } | ConvertTo-Json | Set-Content (Join-Path $change 'local-documentation.json')
Comprobar-Bloqueo 'contrato ausente'
@{ repositories=@(@{name='Otra';include=@('Module')}) } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $root $scope)
Comprobar-Bloqueo 'fuera del impacto'
@{ repositories=@(@{name='DocuArchiCore';include=@('Module')}) } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $root $scope)
Ejecutar-GatePrueba
if ($global:nodeCalls -ne 1) { throw 'No ejecuto el validador local' }
Set-Content (Join-Path $change 'design.md') '<!-- documentation-local-policy: v1 --><!-- documentation-radiography-policy: v1 -->'
foreach ($mode in @('required', 'advisory', 'off')) {
    $global:gateMode = $mode
    Comprobar-Bloqueo 'DOC_QUALITY_POLICY_REQUIRED'
}
$global:gateMode = 'required'
@{ qualityPolicy='radiografia-v1'; repositories=@(@{name='DocuArchiCore';include=@('Module')}) } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $root $scope)
Ejecutar-GatePrueba
Write-Output 'PASS: nueva politica bloquea omision de radiografia antes de publicar.'
Set-Content (Join-Path $change 'design.md') '<!-- documentation-local-policy: v1 -->'
@{ repositories=@(@{name='DocuArchiCore';include=@('Otro')}) } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $root $scope)
Comprobar-Bloqueo 'DOC_LOCAL_COVERAGE'
@{ repositories=@(@{name='DocuArchiCore';include=@('Module')}) } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $root $scope)
$global:nodeFailure = $true
Comprobar-Bloqueo 'DOC_SIGNATURE'
Remove-Item -LiteralPath (Join-Path $root 'Module/Servicio.cs')
@{ schemaVersion=1; notApplicable=@{kind='tooling';reason='Solo herramientas sin codigo de aplicacion'} } | ConvertTo-Json | Set-Content (Join-Path $change 'local-documentation.json')
Ejecutar-GatePrueba
Write-Output 'PASS: 10 escenarios del gate local; Node simulado, Git y gate reales.'

# Contexto sin implementación: Git real, pin exacto y limpieza obligatorios.
$contextRoot=Join-Path $root '.context/MiApp.DTOs'
New-Item -ItemType Directory -Path $contextRoot -Force | Out-Null
foreach($arguments in @(@('init','-q'),@('config','user.name','doc-test'),@('config','user.email','doc-test@example.com'),@('config','core.autocrlf','false'))) {
    & git -C $contextRoot @arguments
    if($LASTEXITCODE -ne 0){throw 'Git contexto fallo'}
}
Set-Content (Join-Path $contextRoot 'Contrato.cs') 'class Contrato {}'
& git -C $contextRoot add Contrato.cs
& git -C $contextRoot commit -qm base
& git -C $contextRoot branch -M main
$contextHead=(& git -C $contextRoot rev-parse HEAD).Trim()
$context=@{name='MiApp.DTOs';reason='Contrato existente sin entrega';commitSha=$contextHead}
@{schemaVersion=1;scopes=@($scope);contextRepositories=@($context)} | ConvertTo-Json -Depth 8 | Set-Content (Join-Path $change 'local-documentation.json')
@{repositories=@(@{name='DocuArchiCore';include=@('Module')},@{name='MiApp.DTOs';include=@('Contrato.cs')})} | ConvertTo-Json -Depth 8 | Set-Content (Join-Path $root $scope)
$global:nodeFailure=$false
Comprobar-Bloqueo 'DOC_LOCAL_CONTEXT.*traceability_only'
$global:contextImpact=[pscustomobject]@{repo='MiApp.DTOs';impact='yes';impactType='traceability_only'}
Ejecutar-GatePrueba
$context.commitSha='1111111111111111111111111111111111111111'
@{schemaVersion=1;scopes=@($scope);contextRepositories=@($context)} | ConvertTo-Json -Depth 8 | Set-Content (Join-Path $change 'local-documentation.json')
Comprobar-Bloqueo 'DOC_LOCAL_CONTEXT.*commit limpio'
$context.commitSha=$contextHead
@{schemaVersion=1;scopes=@($scope);contextRepositories=@($context)} | ConvertTo-Json -Depth 8 | Set-Content (Join-Path $change 'local-documentation.json')
Set-Content (Join-Path $contextRoot 'Contrato.cs') 'class Contrato { public int Cambio; }'
Comprobar-Bloqueo 'DOC_LOCAL_CONTEXT.*commit limpio'
& git -C $contextRoot restore -- Contrato.cs
@{schemaVersion=1;scopes=@($scope);contextRepositories=@($context,$context)} | ConvertTo-Json -Depth 8 | Set-Content (Join-Path $change 'local-documentation.json')
Comprobar-Bloqueo 'DOC_LOCAL_CONTEXT.*duplicado'
$context.reason=''
@{schemaVersion=1;scopes=@($scope);contextRepositories=@($context)} | ConvertTo-Json -Depth 8 | Set-Content (Join-Path $change 'local-documentation.json')
Comprobar-Bloqueo 'DOC_LOCAL_CONTEXT.*motivo'
Write-Output 'PASS: 6 escenarios de contexto documental, sin promocion ni PR vacio.'
