$ErrorActionPreference = 'Stop'
$tokens = $null; $parseErrors = $null
$ast = [Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot 'opsxj.ps1'), [ref]$tokens, [ref]$parseErrors)
if ($parseErrors.Count) { throw ($parseErrors | Out-String) }
$names = @('New-PromptReviewFinding', 'Add-PromptReviewFinding', 'ConvertTo-ErrorReviewText', 'Get-ApiErrorPromptScope', 'Test-ApiErrorPromptRequirements')
foreach ($name in $names) {
    $node = $ast.Find({param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name}, $true)
    if (-not $node) { throw "Missing function $name" }
    . ([scriptblock]::Create($node.Extent.Text))
}
$script:cases = 0
function Check-Errors {
    param([string]$Label, [string]$Text, [string[]]$Codes = @(), [string]$Severity = '')
    $actual = @(Test-ApiErrorPromptRequirements (Get-ApiErrorPromptScope $Text))
    $found = @($actual | ForEach-Object {$_.code} | Sort-Object)
    if (($found -join ',') -ne (($Codes | Sort-Object) -join ',')) { throw "$Label expected [$($Codes -join ',')] got [$($found -join ',')]" }
    if ($Severity -and @($actual | Where-Object {$_.severity -ne $Severity}).Count) { throw "$Label wrong severity" }
    foreach($finding in $actual) { if(!$finding.expected -or !$finding.evidence -or !$finding.message){throw "$Label missing actionable evidence"} }
    $script:cases++
}
$valid = Get-Content (Join-Path $PSScriptRoot 'fixtures/prompt-review/api-error-compliant.md') -Raw -Encoding UTF8
Check-Errors 'existing additive' $valid
Check-Errors 'HTTP operation scope' ($valid.Replace('Tipo: API existente. Modificar el manejo de errores de POST /api/ejemplo.', 'Implementar una correccion en POST /api/ejemplo para incluir diagnostico de fallos en la respuesta HTTP.'))
Check-Errors 'new API' ($valid.Replace('Tipo: API existente. Modificar el manejo de errores de POST /api/ejemplo.', 'Tipo: API nueva.'))
$alternate = $valid.Replace('etapa (Stage), operacion (Operation), codigo tecnico (TechnicalCode) y detalle (TechnicalDetail)', 'etapa, operacion, codigo tecnico y detalle en errors[].Message del contrato Almacenamiento V1')
Check-Errors 'equivalent existing contract' $alternate
$rules = @(
    @('01/02','DIAGNOSTIC','BLOCKER'), @('03','CAUSE_PRESERVATION','BLOCKER'), @('04','SANITIZATION','BLOCKER'),
    @('05','CORRELATION','BLOCKER'), @('06','PRODUCTION','MAJOR'), @('07','COMPATIBILITY','BLOCKER'), @('08','TESTS','MAJOR')
)
foreach($rule in $rules) {
    $without = [regex]::Replace($valid, '(?m)^ERR-' + [regex]::Escape($rule[0]) + ':[^\r\n]*', '')
    Check-Errors "missing $($rule[0])" $without @("API_ERROR_$($rule[1])_REQUIRED") $rule[2]
}
Check-Errors 'unsafe raw message' ($valid + "`nPublicar ex.Message crudo al frontend.") @('API_ERROR_SANITIZATION_REQUIRED') 'BLOCKER'
Check-Errors 'unsafe ToString' ($valid + "`nDevolver ex.ToString() al frontend.") @('API_ERROR_SANITIZATION_REQUIRED') 'BLOCKER'
Check-Errors 'unsafe directive' ($valid + "`nSe debe devolver ex.Message al frontend.") @('API_ERROR_SANITIZATION_REQUIRED') 'BLOCKER'
Check-Errors 'missing public code' ($valid.Replace('errors[].Code estable', 'identificador')) @('API_ERROR_DIAGNOSTIC_REQUIRED') 'BLOCKER'
Check-Errors 'negated cause' ($valid.Replace('Preservar la causa', 'No preservar la causa')) @('API_ERROR_CAUSE_PRESERVATION_REQUIRED') 'BLOCKER'
Check-Errors 'optional cause' ($valid.Replace('Preservar la causa', 'Es opcional preservar la causa')) @('API_ERROR_CAUSE_PRESERVATION_REQUIRED') 'BLOCKER'
Check-Errors 'stdout only' ([regex]::Replace($valid, '(?m)^ERR-06:[^\r\n]*', 'ERR-06: Activar stdout como unica solucion.')) @('API_ERROR_PRODUCTION_REQUIRED') 'MAJOR'
$all = @($rules | ForEach-Object {"API_ERROR_$($_[1])_REQUIRED"})
Check-Errors 'keywords are not instructions' "## APLICABILIDAD / CONTRATO DE ERRORES`nTipo: API existente.`nStage Operation TechnicalCode TechnicalDetail RequestId sanitizacion causa repositorio servicio HTTP Production Network pruebas contrato compatibilidad" $all
foreach($kind in @('tooling','documentacion','frontend')) {
    Check-Errors "incidental $kind" "## OBJETIVO`nTipo: $kind. Actualizar el revisor local.`n## REFERENCIAS`nCrear API nueva de almacenamiento con manejo de errores."
}
Check-Errors 'ambiguous' "## OBJETIVO`nMejorar API de expedientes." @('API_ERROR_SCOPE_REVIEW_REQUIRED') 'MAJOR'
Check-Errors 'generic exemption' ($valid.Replace('ERR-04: Exigir sanitizacion antes de truncar.', 'ERR-04: No aplica sanitizacion antes de truncar.')) @('API_ERROR_SANITIZATION_REQUIRED') 'BLOCKER'
Check-Errors 'contradictory scope' ($valid.Replace('Tipo: API existente.', 'Tipo: API existente. Sin modificar contratos de API.')) @('API_ERROR_SCOPE_REVIEW_REQUIRED') 'MAJOR'
# Construct accented characters independently of Windows PowerShell's ANSI source decoding.
Check-Errors 'accents casing LF' ($valid.ToUpperInvariant().Replace('OPERACION',('OPERACI' + [char]0x00D3 + 'N')).Replace('SANITIZACION',('SANITIZACI' + [char]0x00D3 + 'N')).Replace("`r`n","`n"))
Check-Errors 'CRLF' ($valid.Replace("`r`n","`n").Replace("`n","`r`n"))
Write-Output "PASS API error prompt review: $script:cases cases (local AST functions; no network/runtime API)."
