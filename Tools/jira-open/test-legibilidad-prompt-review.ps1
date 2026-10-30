$ErrorActionPreference = 'Stop'
$tokens = $null
$parseErrors = $null
$ast = [Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot 'opsxj.ps1'), [ref]$tokens, [ref]$parseErrors)
if ($parseErrors.Count) { throw ($parseErrors | Out-String) }
foreach ($name in @('New-PromptReviewFinding','Add-PromptReviewFinding','ConvertTo-ErrorReviewText','Obtener-AlcanceLegibilidadPrompt','Test-RequisitosLegibilidadPrompt')) {
    $node = $ast.Find({ param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name }, $true)
    if (-not $node) { throw "Falta funcion $name" }
    . ([scriptblock]::Create($node.Extent.Text))
}
$script:legCases = 0
function Comprobar-HallazgosLegibilidad {
    param([string]$Nombre, [string]$Texto, [string[]]$Codigos = @(), [string]$Severidad = 'BLOCKER')
    $findings = @(Test-RequisitosLegibilidadPrompt (Obtener-AlcanceLegibilidadPrompt $Texto))
    $actual = @($findings | ForEach-Object { $_.code } | Sort-Object) -join ','
    $expected = @($Codigos | Sort-Object) -join ','
    if ($actual -ne $expected) { throw "${Nombre}: esperaba [$expected], obtuvo [$actual]." }
    foreach ($finding in $findings) {
        if ($finding.severity -ne $Severidad -or -not $finding.expected -or -not $finding.evidence -or -not $finding.message) { throw "${Nombre}: hallazgo no accionable o severidad incorrecta." }
    }
    $script:legCases++
}
$instructions = Get-Content (Join-Path $PSScriptRoot 'fixtures/prompt-review/legibilidad-compliant.md') -Raw -Encoding UTF8
$objective = "## OBJETIVO`nCrear funciones C# de produccion para Radicacion.`n"
$valid = $objective + $instructions
Comprobar-HallazgosLegibilidad 'conforme nuevas' $valid
Comprobar-HallazgosLegibilidad 'modificadas .NET' ($valid.Replace('Crear funciones C#', 'Modificar metodos .NET'))
Comprobar-HallazgosLegibilidad 'backend API implicita' ($valid.Replace('Crear funciones C# de produccion', 'Implementar API nueva backend'))
Comprobar-HallazgosLegibilidad 'constructores' ($valid.Replace('Crear funciones C#', 'Agregar constructores C#'))
Comprobar-HallazgosLegibilidad 'debe crear' ($valid.Replace('Crear funciones C#', 'Se debe crear funciones C#'))
$rules = @(
    @('NORMA','LEG_NORM_REQUIRED'), @('NOMBRES','LEG_NAMES_REQUIRED'), @('ALCANCE','LEG_SCOPE_REQUIRED'),
    @('XML','LEG_XML_REQUIRED'), @('EXCEPCIONES','LEG_NAME_EXCEPTIONS_REQUIRED'), @('EVIDENCIA','LEG_SEMANTIC_REVIEW_REQUIRED')
)
foreach ($rule in $rules) {
    $pattern = '(?m)^LEG-' + $rule[0] + ':[^\r\n]*'
    Comprobar-HallazgosLegibilidad ('falta ' + $rule[0]) ([regex]::Replace($valid, $pattern, '')) @($rule[1])
    $negated = [regex]::Replace($valid, $pattern, { param($m) 'No exigir ' + $m.Value })
    Comprobar-HallazgosLegibilidad ('negada ' + $rule[0]) $negated @($rule[1])
    $optional = [regex]::Replace($valid, $pattern, { param($m) 'Es opcional ' + $m.Value })
    Comprobar-HallazgosLegibilidad ('opcional ' + $rule[0]) $optional @($rule[1])
}
$allCodes = @($rules | ForEach-Object { $_[1] })
Comprobar-HallazgosLegibilidad 'palabras sin instrucciones' ($objective + 'LEG-01 LEG-08 REGLA-LEGIBILIDAD-METODOS.md nombres descriptivos espanol verbo objeto Async XML summary param returns interfaces constructores primarios hash codeReadabilityReview') $allCodes
Comprobar-HallazgosLegibilidad 'solo enlace' ($objective + 'Aplicar LEG-01 a LEG-08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md.') @($rules | Select-Object -Skip 1 | ForEach-Object { $_[1] })
foreach ($kind in @('documentacion','frontend','tooling')) {
    Comprobar-HallazgosLegibilidad ('referencias ' + $kind) ("## OBJETIVO`nTipo: $kind. Actualizar la guia.`n## REFERENCIAS`nCrear funciones C# de produccion.")
}
Comprobar-HallazgosLegibilidad 'tooling CSharp excluido' "## OBJETIVO`nTipo: tooling. Crear funciones C# para el analizador local."
Comprobar-HallazgosLegibilidad 'frontend TypeScript' "## OBJETIVO`nCrear funciones TypeScript para React."
Comprobar-HallazgosLegibilidad 'documentar sin tipo' "## OBJETIVO`nDocumentar las funciones C# existentes."
Comprobar-HallazgosLegibilidad 'dispensa contradice obligacion' ($valid + "`nNo exigir XML.") @('LEG_XML_REQUIRED')
Comprobar-HallazgosLegibilidad 'parametros sin correspondencia' ($valid.Replace('param reales no vacios', 'param de ejemplo')) @('LEG_XML_REQUIRED')
Comprobar-HallazgosLegibilidad 'summary sin proposito' ($valid.Replace('summary del proposito', 'summary de fecha')) @('LEG_XML_REQUIRED')
Comprobar-HallazgosLegibilidad 'ejemplo no cuenta' ($objective + "## EJEMPLOS`n" + $instructions.Replace('## LEGIBILIDAD', '### LEGIBILIDAD')) $allCodes
$fenced = $objective + "``````text`n" + $instructions + "`n``````"
Comprobar-HallazgosLegibilidad 'bloque codigo no cuenta' $fenced $allCodes
Comprobar-HallazgosLegibilidad 'ambiguo' "## OBJETIVO`nMejorar legibilidad C# del modulo." @('LEG_SCOPE_REVIEW_REQUIRED') 'MAJOR'
Comprobar-HallazgosLegibilidad 'contradictorio' "## OBJETIVO`nTipo: documentacion. Crear funciones C# de produccion." @('LEG_SCOPE_REVIEW_REQUIRED') 'MAJOR'
Comprobar-HallazgosLegibilidad 'acentos mayusculas LF' ($valid.ToUpperInvariant().Replace('ESPANOL', ('ESPA' + [char]0x00D1 + 'OL')).Replace('METODOS', ('M' + [char]0x00C9 + 'TODOS')).Replace("`r`n", "`n"))
Comprobar-HallazgosLegibilidad 'CRLF' ($valid.Replace("`r`n", "`n").Replace("`n", "`r`n"))
Write-Output "PASS LEG prompt review: $script:legCases casos locales AST, sin servicios externos."
