$ErrorActionPreference = "Stop"

function Assert-Contains {
    param(
        [string]$Value,
        [string]$Expected
    )
    if (-not $Value.Contains($Expected)) {
        throw "Expected output to contain '$Expected'. Actual: $Value"
    }
}

function Assert-ExitCode {
    param(
        [int]$Actual,
        [int]$Expected,
        [string]$Context,
        [string]$Output = ""
    )
    if ($Actual -ne $Expected) {
        throw "Expected exit code $Expected for $Context. Actual: $Actual. Output: $Output"
    }
}

function Run-PromptReview {
    param(
        [string]$RepoRoot,
        [string]$PromptInput
    )

    Push-Location $RepoRoot
    try {
        $previousEap = $ErrorActionPreference
        $ErrorActionPreference = "Continue"
        $output = & powershell -NoProfile -ExecutionPolicy Bypass -File "Tools/jira-open/opsxj.ps1" prompt-review $PromptInput 2>&1
        $exitCode = $LASTEXITCODE
        $ErrorActionPreference = $previousEap
        return [pscustomobject]@{
            exitCode = $exitCode
            output = (($output | ForEach-Object { "$_" }) -join "`n")
        }
    }
    finally {
        Pop-Location
    }
}

function Write-Prompt {
    param(
        [string]$Path,
        [string]$Content
    )
    Set-Content -Path $Path -Value $Content -NoNewline
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-prompt-review-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $repoRoot = Join-Path $tempRoot "repo"
    $toolDir = Join-Path $repoRoot "Tools/jira-open"
    $skillDir = Join-Path $repoRoot "Docs/Architecture/Core/Skills"
    $promptDir = Join-Path $repoRoot "Docs/Architecture/Core/Prompts"
    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path $skillDir -Force | Out-Null
    New-Item -ItemType Directory -Path $promptDir -Force | Out-Null
    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj.ps1") -Destination (Join-Path $toolDir "opsxj.ps1") -Force
    Set-Content -Path (Join-Path $skillDir "backend-architecture-review-skill-draft.md") -Value "skill draft" -NoNewline
    Set-Content -Path (Join-Path $repoRoot "README.md") -Value "prompt review test" -NoNewline

    Push-Location $repoRoot
    try {
        & git init | Out-Null
        & git config user.email "opsxj-test@example.com" | Out-Null
        & git config user.name "opsxj-test" | Out-Null
        & git add . | Out-Null
        & git commit -m "init" | Out-Null
    }
    finally {
        Pop-Location
    }

    $validPrompt = @'
## ROL ESPERADO
Actua como arquitecto senior.

## CONTEXTO
Se creara una API nueva critica.

## OBJETIVO
Implementar API nueva con Controller, DTO, Model, Service, Repository y DI.

## RESTRICCIONES CRITICAS
- No modificar contratos publicos sin documentacion.
- No SQL en controller.
- No acceso directo a repositories desde controller.
- Delegar a service/use case.
- No introducir Entity Framework.
- Prohibido SQL concatenado.

## ESTRUCTURA AFECTADA
- DocuArchi.Api/Controllers/<Dominio>/<Componente>/
- MiApp.DTOs/DTOs/<Dominio>/<Componente>/
- MiApp.Models/Models/<Dominio>/<Componente>/
- MiApp.Services/Service/<Dominio>/<Componente>/
- MiApp.Repository/Repositorio/<Dominio>/<Componente>/

## RUTA ESPERADA
- DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
- builder.Services.Add<Modulo>(builder.Configuration)

## FLUJO OFICIAL
Controller con [ApiController], [Authorize], ruta HTTP coherente y AppResponses<T>.
Swagger/OpenAPI debe documentar request, response success/error, codigos HTTP y OperationFilter si hay archivos.
API critica debe usar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests de catalogo, Tests de controller y Sanitizacion.
Debe incluir requestId, usuarioId, fase/stage, durationMs, errorCode, metaStatus, Code y UserMessage.
No ex.Message crudo hacia frontend; usar mensaje tecnico sanitizado y UserMessage.
No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
Repository debe usar DapperCrudEngine + QueryOptions.

## PRUEBAS OBLIGATORIAS
Ejecutar build, unit, focal, contract, DI, repository y E2E en Tools/e2e-agent/ para flujo completo.
Ejecutar e2e:inventory y registrar evidencia de la exploracion E2E antes de crear una prueba nueva.

## DOCUMENTACION TECNICA
Crear Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ con:
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
Diagramas con Mermaid.
Documentar funciones, parametros, retorno y errores.
Si es FIX, ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

## CRITERIOS DE ACEPTACION
Sin blockers.

## ENTREGABLE FINAL
Archivos, pruebas, reporte y riesgos.
'@

    $validPrompt += "`n" + (Get-Content (Join-Path $PSScriptRoot 'fixtures/prompt-review/api-error-compliant.md') -Raw -Encoding UTF8).Replace('Tipo: API existente. Modificar el manejo de errores de POST /api/ejemplo.', 'Tipo: API nueva.')
    $validPrompt += "`n" + (Get-Content (Join-Path $PSScriptRoot 'fixtures/prompt-review/legibilidad-compliant.md') -Raw -Encoding UTF8)
    & (Join-Path $PSScriptRoot 'test-legibilidad-prompt-review.ps1')
    & (Join-Path $PSScriptRoot 'test-api-error-prompt-review.ps1')
    & (Join-Path $PSScriptRoot 'test-api-error-implementation-review.ps1')
    $validPath = Join-Path $promptDir "PROMPT-valid.md"
    Write-Prompt -Path $validPath -Content $validPrompt
    $valid = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-valid.md"
    Assert-ExitCode -Actual $valid.exitCode -Expected 0 -Context "valid enterprise prompt" -Output $valid.output
    Assert-Contains -Value $valid.output -Expected "PASS prompt-review"

    foreach ($legCase in @(
        @('NORMA','LEG_NORM_REQUIRED'), @('NOMBRES','LEG_NAMES_REQUIRED'), @('ALCANCE','LEG_SCOPE_REQUIRED'),
        @('XML','LEG_XML_REQUIRED'), @('EXCEPCIONES','LEG_NAME_EXCEPTIONS_REQUIRED'), @('EVIDENCIA','LEG_SEMANTIC_REVIEW_REQUIRED')
    )) {
        $withoutLeg = [regex]::Replace($validPrompt, '(?m)^LEG-' + $legCase[0] + ':[^\r\n]*', '')
        $legPath = Join-Path $promptDir ('PROMPT-missing-leg-' + $legCase[0] + '.md')
        Write-Prompt -Path $legPath -Content $withoutLeg
        $legResult = Run-PromptReview -RepoRoot $repoRoot -PromptInput $legPath
        Assert-ExitCode -Actual $legResult.exitCode -Expected 1 -Context ('missing LEG ' + $legCase[0]) -Output $legResult.output
        Assert-Contains -Value $legResult.output -Expected $legCase[1]
    }

    $legAmbiguousPath = Join-Path $promptDir 'PROMPT-leg-ambiguous.md'
    Write-Prompt -Path $legAmbiguousPath -Content ($validPrompt.Replace('Implementar API nueva con Controller, DTO, Model, Service, Repository y DI.', 'Mejorar legibilidad C# del modulo.'))
    $legAmbiguous = Run-PromptReview -RepoRoot $repoRoot -PromptInput $legAmbiguousPath
    Assert-ExitCode -Actual $legAmbiguous.exitCode -Expected 0 -Context 'LEG ambiguous scope keeps MAJOR exit contract' -Output $legAmbiguous.output
    Assert-Contains -Value $legAmbiguous.output -Expected 'LEG_SCOPE_REVIEW_REQUIRED'

    $accentPath = Join-Path $promptDir 'PROMPT-accent-variant.md'
    Write-Prompt -Path $accentPath -Content ($validPrompt.ToUpperInvariant().Replace('SANITIZACION', ('SANITIZACI' + [char]0x00D3 + 'N')).Replace("`r`n", "`n"))
    $accent = Run-PromptReview -RepoRoot $repoRoot -PromptInput $accentPath
    Assert-ExitCode -Actual $accent.exitCode -Expected 0 -Context 'CLI accents casing and LF' -Output $accent.output
    $accentText = [IO.File]::ReadAllText($accentPath)
    [IO.File]::WriteAllText($accentPath, $accentText, [Text.UTF8Encoding]::new($false))
    $accentNoBom = Run-PromptReview -RepoRoot $repoRoot -PromptInput $accentPath
    Assert-ExitCode -Actual $accentNoBom.exitCode -Expected 0 -Context 'CLI accented UTF8 without BOM' -Output $accentNoBom.output

    $majorPath = Join-Path $promptDir 'PROMPT-major-only.md'
    Write-Prompt -Path $majorPath -Content ([regex]::Replace($validPrompt, '(?m)^ERR-06:[^\r\n]*', ''))
    $majorOnly = Run-PromptReview -RepoRoot $repoRoot -PromptInput $majorPath
    Assert-ExitCode -Actual $majorOnly.exitCode -Expected 0 -Context 'MAJOR does not change exit contract' -Output $majorOnly.output
    Assert-Contains -Value $majorOnly.output -Expected 'API_ERROR_PRODUCTION_REQUIRED'
    $majorReport = Get-Content (Join-Path $repoRoot 'Tools/jira-open/.opsxj/reports/prompt-review-report.json') -Raw | ConvertFrom-Json
    if (($majorReport.PSObject.Properties.Name | Sort-Object) -join ',' -ne 'findings,promptPath,reviewedAtUtc,skillSource,status,summary') { throw 'Report schema changed' }
    if ($majorReport.summary.blockers -ne 0 -or $majorReport.summary.major -ne 1) { throw 'Unexpected MAJOR summary' }

    $unsafePath = Join-Path $promptDir 'PROMPT-unsafe-detail.md'
    Write-Prompt -Path $unsafePath -Content ($validPrompt + "`nPublicar ex.ToString() al frontend.")
    $unsafe = Run-PromptReview -RepoRoot $repoRoot -PromptInput $unsafePath
    Assert-ExitCode -Actual $unsafe.exitCode -Expected 1 -Context 'unsafe detail blocked' -Output $unsafe.output
    Assert-Contains -Value $unsafe.output -Expected 'API_ERROR_SANITIZATION_REQUIRED'
    if ($unsafe.output -match 'API_BASE_ERROR_SANITIZATION_REQUIRED|API_RAW_EXCEPTION_FORBIDDEN_REQUIRED') { throw 'Duplicate sanitization finding' }

    $missingExplorationPrompt = $validPrompt.Replace(
        "Ejecutar e2e:inventory y registrar evidencia de la exploracion E2E antes de crear una prueba nueva.",
        ""
    )
    $missingExplorationPath = Join-Path $promptDir "PROMPT-missing-e2e-exploration.md"
    Write-Prompt -Path $missingExplorationPath -Content $missingExplorationPrompt
    $missingExploration = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-missing-e2e-exploration.md"
    Assert-ExitCode -Actual $missingExploration.exitCode -Expected 1 -Context "large prompt without E2E exploration" -Output $missingExploration.output
    Assert-Contains -Value $missingExploration.output -Expected "E2E_EXPLORATION_REQUIRED"

    $validSubcomponentPrompt = $validPrompt.Replace(
        "Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/",
        "Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/"
    )
    $validSubcomponentPath = Join-Path $promptDir "PROMPT-valid-subcomponent-docs.md"
    Write-Prompt -Path $validSubcomponentPath -Content $validSubcomponentPrompt
    $validSubcomponent = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-valid-subcomponent-docs.md"
    Assert-ExitCode -Actual $validSubcomponent.exitCode -Expected 0 -Context "valid enterprise prompt with subcomponent documentation path" -Output $validSubcomponent.output
    Assert-Contains -Value $validSubcomponent.output -Expected "PASS prompt-review"

    $missingRolePath = Join-Path $promptDir "PROMPT-missing-role.md"
    Write-Prompt -Path $missingRolePath -Content "## CONTEXTO`nPrompt incompleto."
    $missingRole = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-missing-role.md"
    Assert-ExitCode -Actual $missingRole.exitCode -Expected 1 -Context "prompt without role/objective" -Output $missingRole.output
    Assert-Contains -Value $missingRole.output -Expected "ENTERPRISE_SECTION_REQUIRED"

    $apiWithoutSwaggerPath = Join-Path $promptDir "PROMPT-api-no-swagger.md"
    Write-Prompt -Path $apiWithoutSwaggerPath -Content @'
## ROL ESPERADO
Arquitecto.
## CONTEXTO
API nueva.
## OBJETIVO
Crear API nueva con controller nuevo.
## RESTRICCIONES CRITICAS
No SQL.
## DOCUMENTACION TECNICA
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
## CRITERIOS DE ACEPTACION
Validado.
## ENTREGABLE FINAL
Reporte.
'@
    $apiWithoutSwagger = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-api-no-swagger.md"
    Assert-ExitCode -Actual $apiWithoutSwagger.exitCode -Expected 1 -Context "API prompt without Swagger" -Output $apiWithoutSwagger.output
    Assert-Contains -Value $apiWithoutSwagger.output -Expected "SWAGGER_REQUIRED"

    $apiWithoutBaseErrorContractPath = Join-Path $promptDir "PROMPT-api-no-base-error-contract.md"
    Write-Prompt -Path $apiWithoutBaseErrorContractPath -Content @'
## ROL ESPERADO
Arquitecto.
## CONTEXTO
API nueva.
## OBJETIVO
Crear API nueva con controller nuevo.
## RESTRICCIONES CRITICAS
No SQL.
No acceso directo a repositories desde controller.
Delegar a service/use case.
## ESTRUCTURA AFECTADA
- DocuArchi.Api/Controllers/<Dominio>/<Componente>/
## FLUJO OFICIAL
Controller con [ApiController], [Authorize], ruta HTTP coherente y AppResponses<T>.
Swagger/OpenAPI debe documentar request y response.
## DOCUMENTACION TECNICA
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
Documentar funciones, parametros, retorno y errores.
## CRITERIOS DE ACEPTACION
Validado.
## ENTREGABLE FINAL
Reporte.
'@
    $apiWithoutBaseErrorContract = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-api-no-base-error-contract.md"
    Assert-ExitCode -Actual $apiWithoutBaseErrorContract.exitCode -Expected 1 -Context "API prompt without base error contract" -Output $apiWithoutBaseErrorContract.output
    Assert-Contains -Value $apiWithoutBaseErrorContract.output -Expected "API_BASE_ERROR_CONTRACT_REQUIRED"

    $repositoryPath = Join-Path $promptDir "PROMPT-repository-no-dapper.md"
    Write-Prompt -Path $repositoryPath -Content @'
## ROL ESPERADO
Arquitecto.
## CONTEXTO
Repository nuevo.
## OBJETIVO
Crear repositorio.
## RESTRICCIONES CRITICAS
No Entity Framework.
## DOCUMENTACION TECNICA
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
## CRITERIOS DE ACEPTACION
Validado.
## ENTREGABLE FINAL
Reporte.
'@
    $repository = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-repository-no-dapper.md"
    Assert-ExitCode -Actual $repository.exitCode -Expected 1 -Context "repository prompt without DapperCrudEngine" -Output $repository.output
    Assert-Contains -Value $repository.output -Expected "REPOSITORY_DAPPERCRUD_REQUIRED"

    $diPath = Join-Path $promptDir "PROMPT-di-program.md"
    Write-Prompt -Path $diPath -Content @'
## ROL ESPERADO
Arquitecto.
## CONTEXTO
DI.
## OBJETIVO
Registrar DI.
## RESTRICCIONES CRITICAS
Permite registrar AddScoped directamente en Program.cs.
## DOCUMENTACION TECNICA
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
## CRITERIOS DE ACEPTACION
Validado.
## ENTREGABLE FINAL
Reporte.
'@
    $di = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-di-program.md"
    Assert-ExitCode -Actual $di.exitCode -Expected 1 -Context "DI direct Program.cs prompt" -Output $di.output
    Assert-Contains -Value $di.output -Expected "DI_PROGRAM_REGISTRATION_FORBIDDEN"

    $fixPath = Join-Path $promptDir "PROMPT-fix-no-doc.md"
    Write-Prompt -Path $fixPath -Content @'
## ROL ESPERADO
Arquitecto.
## CONTEXTO
FIX.
## OBJETIVO
Corregir deuda tecnica.
## RESTRICCIONES CRITICAS
Mantener comportamiento.
## DOCUMENTACION TECNICA
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
## CRITERIOS DE ACEPTACION
Validado.
## ENTREGABLE FINAL
Reporte.
'@
    $fix = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-fix-no-doc.md"
    Assert-ExitCode -Actual $fix.exitCode -Expected 1 -Context "FIX prompt without existing docs update" -Output $fix.output
    Assert-Contains -Value $fix.output -Expected "FIX_DOC_UPDATE_REQUIRED"

    $largePath = Join-Path $promptDir "PROMPT-large-no-e2e.md"
    Write-Prompt -Path $largePath -Content @'
## ROL ESPERADO
Arquitecto.
## CONTEXTO
Implementacion grande.
## OBJETIVO
Implementacion grande de flujo completo.
## RESTRICCIONES CRITICAS
Mantener contratos.
## DOCUMENTACION TECNICA
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
## PRUEBAS OBLIGATORIAS
build, unit, focal.
## CRITERIOS DE ACEPTACION
Validado.
## ENTREGABLE FINAL
Reporte.
'@
    $large = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-large-no-e2e.md"
    Assert-ExitCode -Actual $large.exitCode -Expected 1 -Context "large prompt without E2E" -Output $large.output
    Assert-Contains -Value $large.output -Expected "E2E_REQUIRED"

    $missing = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/NO-EXISTE.md"
    Assert-ExitCode -Actual $missing.exitCode -Expected 2 -Context "missing prompt path" -Output $missing.output
    Assert-Contains -Value $missing.output -Expected "ERROR prompt-review"

    $emptyPath = Join-Path $promptDir "PROMPT-empty.md"
    Write-Prompt -Path $emptyPath -Content ""
    $empty = Run-PromptReview -RepoRoot $repoRoot -PromptInput "Docs/Architecture/Core/Prompts/PROMPT-empty.md"
    Assert-ExitCode -Actual $empty.exitCode -Expected 2 -Context "empty prompt" -Output $empty.output
    Assert-Contains -Value $empty.output -Expected "Prompt file is empty"

    $reportPath = Join-Path $repoRoot "Tools/jira-open/.opsxj/reports/prompt-review-report.json"
    if (-not (Test-Path -LiteralPath $reportPath)) {
        throw "Prompt review JSON report was not created."
    }
}
finally {
    Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Output "PASS: opsxj:prompt-review validates prompts and exit codes."
