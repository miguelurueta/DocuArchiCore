param(
  [int]$Port = 5019,
  [string]$ApiRoot = '',
  [string]$EnvFile = '',
  [int]$TimeoutSeconds = 240,
  [switch]$CanonicalSelection,
  [ValidatePattern('^\d{6,30}$')][string]$Radicado,
  [ValidateSet('basic','route','flow','normalization','technical','validation','regression','ordering','identity','groups','revalidation','spoof','transactions','selection','route-edges','advanced','rollback','managed','cancellation','filing','route-order')][string]$Phase
)

$ErrorActionPreference = 'Stop'
$e2eIssueKey = if ($CanonicalSelection) { 'SCRUM-421' } else { 'SCRUM-419' }
if ($Radicado) { $env:SCRUM419_RADICADO = $Radicado }
if ($Phase) {
  if (-not $CanonicalSelection) { throw 'Phase requiere CanonicalSelection.' }
  foreach ($phaseVariable in @('SCRUM421_ROUTE_PARITY','SCRUM421_ROUTE_FILTERS','SCRUM421_ROUTE_EDGES','SCRUM421_CANCELLATION','SCRUM421_MANAGED','SCRUM421_ROLLBACK','SCRUM421_ROUTE_REGRESSION','SCRUM421_ISOLATED_FLOW','SCRUM421_FLOW_PHASE',
      'SCRUM421_TECHNICAL_FAILURES','SCRUM421_EXTENDED_REJECTIONS','SCRUM421_REJECTIONS_PHASE','SCRUM421_FINAL_REGRESSION','SCRUM421_IDENTITY_CASES','SCRUM421_GROUP_CHANGES')) {
    [Environment]::SetEnvironmentVariable($phaseVariable, $null, 'Process')
  }
  switch ($Phase) {
    'managed' { $env:SCRUM421_MANAGED = '1'; $env:FeatureFlags__RADICACION_TERMINATION_POLICY = 'true' }
    'cancellation' { $env:SCRUM421_CANCELLATION = '1' }
    'filing' { $env:SCRUM421_ISOLATED_FLOW = '1'; $env:SCRUM421_FLOW_PHASE = 'filing' }
    'route-order' { $env:SCRUM421_GROUP_CHANGES = '1'; $env:SCRUM421_ROUTE_EDGES = '1' }
    'rollback' { $env:SCRUM421_ROLLBACK = '1' }
    'identity' { $env:SCRUM421_IDENTITY_CASES = '1' }
    'groups' { $env:SCRUM421_GROUP_CHANGES = '1' }
    'route-edges' { $env:SCRUM421_GROUP_CHANGES = '1'; $env:SCRUM421_ROUTE_EDGES = '1'; $env:SCRUM421_CANCELLATION = '1' }
    'advanced' {
      $env:SCRUM421_GROUP_CHANGES = '1'; $env:SCRUM421_ROUTE_EDGES = '1'; $env:SCRUM421_CANCELLATION = '1'
      $env:SCRUM421_MANAGED = '1'; $env:FeatureFlags__RADICACION_TERMINATION_POLICY = 'true'
      $env:SCRUM421_ISOLATED_FLOW = '1'; $env:SCRUM421_FLOW_PHASE = 'filing'
    }
    'route' { $env:SCRUM421_ROUTE_PARITY = '1' }
    'transactions' { $env:SCRUM421_ROUTE_PARITY = '1'; $env:SCRUM421_ROUTE_REGRESSION = '1' }
    'selection' { $env:SCRUM421_ROUTE_PARITY = '1'; $env:SCRUM421_ROUTE_FILTERS = '1'; $env:SCRUM421_ISOLATED_FLOW = '1'; $env:SCRUM421_FLOW_PHASE = 'allowed' }
    'flow' { $env:SCRUM421_ISOLATED_FLOW = '1' }
    'normalization' { $env:SCRUM421_ISOLATED_FLOW = '1'; $env:SCRUM421_FLOW_PHASE = 'normalization' }
    'ordering' { $env:SCRUM421_ISOLATED_FLOW = '1'; $env:SCRUM421_FLOW_PHASE = 'ordering' }
    'revalidation' { $env:SCRUM421_ISOLATED_FLOW = '1'; $env:SCRUM421_FLOW_PHASE = 'revalidation' }
    'spoof' { $env:SCRUM421_ISOLATED_FLOW = '1'; $env:SCRUM421_FLOW_PHASE = 'spoof' }
    'validation' { $env:SCRUM421_EXTENDED_REJECTIONS = '1' }
    'regression' {
      $env:SCRUM421_FINAL_REGRESSION = '1'
      $env:SCRUM421_ISOLATED_FLOW = '1'
      $env:SCRUM421_FLOW_PHASE = 'ordering'
    }
    'technical' {
      $env:SCRUM421_TECHNICAL_FAILURES = '1'
      $env:SCRUM421_EXTENDED_REJECTIONS = '1'
      $env:SCRUM421_REJECTIONS_PHASE = 'additional'
    }
  }
}
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path (Split-Path -Parent $coreRoot) 'DocuArchi.Api' }
if ([string]::IsNullOrWhiteSpace($EnvFile)) { $EnvFile = Join-Path $agentRoot '.env' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum419-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum419-live-logs'
if ($CanonicalSelection) {
  $publishRoot = Join-Path $coreRoot '.tmp\scrum421-live-api'
  $logRoot = Join-Path $coreRoot '.tmp\scrum421-live-logs'
  $env:RUN_SCRUM421_LIVE_E2E = '1'
}

if (Test-Path -LiteralPath $EnvFile) {
  foreach ($line in Get-Content -LiteralPath $EnvFile) {
    if ($line -match '^\s*#' -or $line -notmatch '^\s*([^=]+)=(.*)$') { continue }
    $name = $matches[1].Trim()
    $value = $matches[2].Trim().Trim('"').Trim("'")
    if (($name -match '^E2E_' -or $name -match '^SCRUM419_') -and
      -not [Environment]::GetEnvironmentVariable($name, 'Process')) {
      [Environment]::SetEnvironmentVariable($name, $value, 'Process')
    }
  }
}

$required = @('E2E_USER', 'E2E_PASSWORD', 'SCRUM419_RADICADO')
$missing = @($required | Where-Object { -not [Environment]::GetEnvironmentVariable($_, 'Process') })
if ($missing.Count -gt 0) { throw "Parámetros obligatorios ausentes: $($missing -join ', ')" }

$env:E2E_INSTRUMENTOS_MANAGER_USER = if ($env:E2E_INSTRUMENTOS_MANAGER_USER) { $env:E2E_INSTRUMENTOS_MANAGER_USER } else { $env:E2E_USER }
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = if ($env:E2E_INSTRUMENTOS_MANAGER_PASSWORD) { $env:E2E_INSTRUMENTOS_MANAGER_PASSWORD } else { $env:E2E_PASSWORD }
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = if ($env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER } else { $env:E2E_USER }
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = if ($env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD } else { $env:E2E_PASSWORD }
$env:E2E_BASE_URL = "http://localhost:$Port"
if ($Phase -eq 'rollback') { $env:E2E_BASE_URL = "http://127.0.0.1:$Port" }
$env:RUN_SCRUM419_LIVE_E2E = '1'
$env:SCRUM419_API_REPO = $ApiRoot
$env:SCRUM419_EMAIL_DISPATCH_DISABLED = '1'
$env:EmailDispatch__EnableDispatchService = 'false'
$env:Logging__EventLog__LogLevel__Default = 'None'
New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null

try {
  $hostProject = if ($Phase -eq 'rollback') { Join-Path $coreRoot 'tests/WorkflowRealFaultHost/WorkflowRealFaultHost.csproj' } else { Join-Path $ApiRoot 'DocuArchi.Api.csproj' }
  & dotnet build $hostProject --no-restore -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }
  $stdout = Join-Path $logRoot 'api.stdout.log'
  $stderr = Join-Path $logRoot 'api.stderr.log'
  if ($Phase -eq 'rollback') {
    $env:SCRUM421_ROLLBACK_EVIDENCE = Join-Path $logRoot ('fault-' + (Get-Date -Format 'yyyyMMddHHmmss') + '.jsonl')
    $hostArguments = @((Join-Path $publishRoot 'WorkflowRealFaultHost.dll'), $ApiRoot, [string]$Port, $env:SCRUM421_ROLLBACK_EVIDENCE)
  } else {
    $hostArguments = @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', $env:E2E_BASE_URL, '--environment', 'Development')
  }
  $apiProcess = Start-Process dotnet -ArgumentList $hostArguments -WorkingDirectory $ApiRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
  $ready = $false
  $attempts = [Math]::Max(1, $TimeoutSeconds * 2)
  foreach ($attempt in 1..$attempts) {
    if ($apiProcess.HasExited) { throw "API terminó antes de tiempo; revise $stderr" }
    try {
      if ((Invoke-WebRequest -UseBasicParsing -Uri "$($env:E2E_BASE_URL)/swagger/index.html" -TimeoutSec 2).StatusCode -eq 200) {
        $ready = $true
        break
      }
    } catch { Start-Sleep -Milliseconds 500 }
  }
  if (-not $ready) { throw "API no disponible en $TimeoutSeconds segundos" }
  Push-Location $coreRoot
  try {
    & node --test --test-force-exit Tools/e2e-agent/test/scrum419WorkflowTokenVersion.live.e2e.test.js
    if ($LASTEXITCODE -ne 0) { throw "E2E $e2eIssueKey falló: $LASTEXITCODE" }
  } finally { Pop-Location }
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  Remove-Item Env:RUN_SCRUM421_LIVE_E2E -ErrorAction SilentlyContinue
  Remove-Item Env:E2E_PASSWORD, Env:E2E_USER,
    Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_USER,
    Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER,
    Env:E2E_BASE_URL, Env:RUN_SCRUM419_LIVE_E2E, Env:SCRUM419_API_REPO,
    Env:SCRUM419_WORKFLOW_CONNECTION_STRING, Env:SCRUM419_EMAIL_DISPATCH_DISABLED,
    Env:EmailDispatch__EnableDispatchService, Env:Logging__EventLog__LogLevel__Default -ErrorAction SilentlyContinue
}
