## Context

- Jira issue key: SCRUM-274
- Jira summary: OPTIMISAR-WORKFLOW-GIT
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-274

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT ARQUITECTÓNICO — GITHUB WORKFLOW OPTIMIZATION SCRUMCORE-[ID] — OPTIMIZAR CI MULTI-REPO USANDO PR COMPOSITION STRATEGY ROL ESPERADO Actúa como Arquitecto Senior DevOps / GitHub Actions / .NET Enterprise / Platform Engineering. Tu responsabilidad es optimizar el workflow multi-repo de GitHub Actions sin debilitar la garantía principal: todo merge a main debe poder reconstruir el workspace multi-repo desde Git y compilar la solución backend

## PRECONDICIÓN

Este cambio depende de la fase 1:

OPSXJ PR Composition Strategy

Debe existir metadata generada por opsxj que declare:

strategy
prType
validationMode
finalIntegration
fullReconstructRequired

Fuente esperada:

.opsxj/pr-validation.json

Ejemplo:

{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Services",
  "prType": "consumer",
  "validationMode": "repo_build",
  "finalIntegration": false,
  "fullReconstructRequired": false
}

Si esta metadata no existe, el workflow debe conservar el comportamiento actual.

## CONTEXTO

Actualmente el workflow:

.github/workflows/multirepo-backend-build.yml
.github/workflows/reusable-multirepo-backend-build.yml

ejecuta validación pesada:

workspace:reconstruct
dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln

Esto protege main, pero genera alto consumo en PRs intermedios de SCRUMs multi-repo.

Caso observado:

SCRUM-269
Models bridge
Services migration
Models cleanup
Core coordinator/archive

Todos los PRs tienden a pagar el costo del reconstruct completo, aunque solo el PR final necesita garantizar reconstrucción completa.

## OBJETIVO

Optimizar GitHub Actions para ejecutar validaciones proporcionales al tipo de PR declarado por OPSXJ.

Resultado esperado:

docs_only
→ no build backend

fast_check
→ guards livianos

repo_build
→ restore/build del proyecto afectado

architecture_guard
→ rg/static checks + build focal

full_reconstruct
→ workspace:reconstruct + restore/build solución completa

## PRINCIPIO ARQUITECTÓNICO

GitHub Actions no debe inferir intención por heurística frágil.

Debe usar:

.opsxj/pr-validation.json

como fuente de intención cuando exista.

Si no existe metadata:

mantener comportamiento actual

## ARCHIVOS AFECTADOS

Modificar:

.github/workflows/multirepo-backend-build.yml
.github/workflows/reusable-multirepo-backend-build.yml

Crear si aplica:

.github/workflows/reusable-dotnet-repo-build.yml
.github/workflows/reusable-architecture-guard.yml

Actualizar documentación:

Docs/Architecture/MultiRepo/*
Docs/Codex-Agent-Strategy.md
Tools/jira-open/README.md

Actualizar pruebas/harness si existe:

Tools/jira-open/test-*.ps1

## MODOS DE VALIDACIÓN

### docs_only

Debe ejecutarse cuando:

"validationMode": "docs_only"

Debe hacer:

- checkout
- validar formato básico si existe
- opcional openspec validate <change> si aplica

No debe hacer:

- workspace:reconstruct
- dotnet restore
- dotnet build

### fast_check

Debe hacer:

- checkout
- validaciones rápidas
- guards de archivos
- rg de restricciones si aplica

No debe hacer reconstruct.

### repo_build

Debe hacer:

- checkout repo afectado
- restore del proyecto afectado
- build del proyecto afectado

Ejemplos:

MiApp.Models -> dotnet build MiApp.Models.csproj
MiApp.Services -> dotnet build MiApp.Services.csproj
MiApp.Repository -> dotnet build MiApp.Repository.csproj
DocuArchi.Api -> dotnet build DocuArchi.Api.csproj

No debe ejecutar full reconstruct salvo que:

"fullReconstructRequired": true

### architecture_guard

Debe hacer:

- rg de reglas arquitectónicas declaradas
- build focal si aplica
- no reconstruct completo

Ejemplo para Models:

rg "MiApp.DTOs" MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental -g "*.cs"

### full_reconstruct

Debe conservar comportamiento actual:

npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -SyncMode fetch `
  -SkipApiValidation `
  -NonInteractive

dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008

## REGLA DE DEFAULT

Si .opsxj/pr-validation.json no existe:

usar comportamiento actual

Esto es obligatorio para compatibilidad hacia atrás.

## REGLA DE MAIN

En eventos:

push to main

debe ejecutarse siempre:

full_reconstruct

Aunque metadata indique otra cosa.

## REGLA DE FINAL INTEGRATION

Si metadata contiene:

"finalIntegration": true

o:

"fullReconstructRequired": true

debe ejecutarse:

full_reconstruct

## REGLA DE SATELLITE PR

Para PRs en repos satélite:

MiApp.Models
MiApp.Services
MiApp.Repository
MiApp.DTOs
DocuArchi.Api
DocuArchiCore.Abstractions

debe permitirse:

repo_build
architecture_guard
full_reconstruct

según metadata.

## DETECCIÓN DE METADATA

Agregar paso inicial:

- name: Read OPSXJ PR validation metadata

Debe producir outputs:

validation_mode
strategy
repo
pr_type
final_integration
full_reconstruct_required
metadata_found

Si JSON inválido:

fallar el workflow

Mensaje esperado:

Invalid .opsxj/pr-validation.json

## MATRIZ DE DECISIÓN

 Evento       Metadata      validationMode                  Acción
━━━━━━━━━━━  ━━━━━━━━━━━━  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━  ━━━━━━━━━━━━━━━━━━━━━━━
 push main    cualquiera    cualquiera                      full_reconstruct
───────────  ────────────  ──────────────────────────────  ───────────────────────
 PR           no existe     n/a                             comportamiento actual
───────────  ────────────  ──────────────────────────────  ───────────────────────
 PR           existe        docs_only                       docs_only
───────────  ────────────  ──────────────────────────────  ───────────────────────
 PR           existe        fast_check                      fast_check
───────────  ────────────  ──────────────────────────────  ───────────────────────
 PR           existe        repo_build                      build proyecto
───────────  ────────────  ──────────────────────────────  ───────────────────────
 PR           existe        architecture_guard              guards + build focal
───────────  ────────────  ──────────────────────────────  ───────────────────────
 PR           existe        full_reconstruct                full_reconstruct
───────────  ────────────  ──────────────────────────────  ───────────────────────
 PR           existe        finalIntegration=true           full_reconstruct
───────────  ────────────  ──────────────────────────────  ───────────────────────
 PR           existe        fullReconstructRequired=true    full_reconstruct

## OPTIMIZACIÓN DEL CHECKOUT

Reducir costo donde sea seguro:

### Para full_reconstruct

Mantener reconstrucción completa.

Evaluar cambiar:

fetch-depth: 0

a:

fetch-depth: 1

solo si no rompe:

- branch checkout
- reconstruct
- diff detection
- archive validation

Si no hay seguridad, documentar y no cambiar.

### Para repo_build

Usar checkout focal del repo afectado.

No clonar todos los repos si no es necesario.

## BUILD FOCAL POR REPO

Implementar mapping:

DocuArchiCore -> DocuArchiCore.sln o DocuArchiCore.csproj
DocuArchi.Api -> DocuArchi.Api.csproj
DocuArchiCore.Abstractions -> DocuArchiCore.Abstractions.csproj
MiApp.DTOs -> MiApp.DTOs.csproj
MiApp.Models -> MiApp.Models.csproj
MiApp.Repository -> MiApp.Repository.csproj
MiApp.Services -> MiApp.Services.csproj

Si el proyecto focal requiere referencias de otros repos:

- usar reconstruct mínimo
- o documentar que ese repo requiere full_reconstruct

No usar hacks de rutas.

## GUARDS ARQUITECTÓNICOS

Permitir metadata opcional:

{
  "guards": [
    {
      "name": "models_no_storage_dtos",
      "command": "rg \"MiApp.DTOs\" MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental -g \"*.cs\"",
      "expect": "no_matches"
    }
  ]
}

Reglas:

- comandos permitidos deben ser limitados
- no ejecutar comandos arbitrarios sin allowlist
- soportar inicialmente solo guards predefinidos

Guards predefinidos mínimos:

models_no_storage_dtos
program_no_storage_di
no_project_reference_missing

## TESTS

Agregar pruebas de workflow logic si existe harness.

Si no existe harness, agregar documentación y pruebas PowerShell para validar metadata parsing.

Casos mínimos:

### Metadata missing

Debe usar:

full_reconstruct / comportamiento actual

### docs_only

No ejecuta:

workspace:reconstruct
dotnet build

### repo_build

Ejecuta:

dotnet build <repo>.csproj

No ejecuta reconstruct.

### finalIntegration true

Ejecuta full reconstruct aunque validationMode sea repo_build.

### push main

Ejecuta full reconstruct siempre.

### JSON inválido

Falla con mensaje claro.

## DOCUMENTACIÓN OBLIGATORIA

Actualizar documentación con:

CI Validation Modes
OPSXJ Metadata Contract
Full Reconstruct Guarantee
Fast PR Feedback
Satellite Repo Validation
Final Integration PR

Incluir ejemplo SCRUM-269:

{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Models",
  "prType": "cleanup",
  "validationMode": "architecture_guard",
  "finalIntegration": false,
  "fullReconstructRequired": false,
  "guards": ["models_no_storage_dtos"]
}

Y PR final:

{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "DocuArchiCore",
  "prType": "final_integration",
  "validationMode": "full_reconstruct",
  "finalIntegration": true,
  "fullReconstructRequired": true
}

## RESTRICCIONES CRÍTICAS

Prohibido:

- eliminar full reconstruct
- cambiar push main para que use fast check
- aceptar JSON inválido
- permitir comandos arbitrarios desde metadata
- permitir merge final sin full reconstruct
- romper compatibilidad si metadata no existe
- depender de companion branches
- ocultar fallas de build
- ignorar MSB9008
- modificar secretos
- cambiar branch protection automáticamente

## CRITERIOS DE ACEPTACIÓN

- PR sin metadata conserva comportamiento actual.
- PR con docs_only evita reconstruct/build.
- PR con repo_build ejecuta build focal.
- PR con architecture_guard ejecuta guards predefinidos.
- PR con finalIntegration=true ejecuta full reconstruct.
- Push a main siempre ejecuta full reconstruct.
- Metadata inválida falla.
- Documentación actualizada.
- Ejemplo SCRUM-269 documentado.
- No se debilita la garantía de reconstrucción final.

## ENTREGABLE FINAL

Entregar:

- workflows modificados
- contrato JSON documentado
- matriz de decisión
- pruebas ejecutadas
- evidencia de caso docs_only
- evidencia de caso repo_build
- evidencia de caso full_reconstruct
- riesgos residuales
- recomendaciones de branch protection

## INSTRUCCIÓN FINAL

Optimizar GitHub Actions para consumir la metadata de OPSXJ PR Composition Strategy, reduciendo el costo de PRs intermedios sin debilitar la
garantía obligatoria: todo merge a main debe poder reconstruir el workspace multi-repo desde Git y compilar la solución backend completa.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-274-optimisar-workflow-git.

## PR Composition Strategy

Strategy: pending

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |