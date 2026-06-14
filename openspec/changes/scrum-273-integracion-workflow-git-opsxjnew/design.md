## Context

- Jira issue key: SCRUM-273
- Jira summary: INTEGRACION-WORKFLOW-GIT-OPSXJNEW
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-273

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT ARQUITECTÓNICO — OPSXJ + GITHUB WORKFLOW INTEGRATION SCRUMCORE-[ID] — INTEGRAR ESTRATEGIA DE COMPOSICIÓN DE PRS ENTRE OPSXJ Y GITHUB ACTIONS ROL ESPERADO Actúa como Arquitecto Senior DevOps / .NET Enterprise / Platform Engineering. Tu responsabilidad es implementar una integración controlada entre: opsxj:orchestrate:new opsxj:orchestrate:publish opsxj:orchestrate:archive GitHub Actions multi-repo backend workflow sin debilitar la garantía principal: todo merge a main debe poder reconstruir el workspace multi-repo desde Git y compilar la solución backend

## CONTEXTO

Actualmente el workflow de GitHub ejecuta validación multi-repo completa:

workspace:reconstruct
dotnet restore
dotnet build DocuArchiCore.sln

Esto protege correctamente main, pero en SCRUMs multi-repo genera alto consumo porque todos los PRs intermedios ejecutan validación pesada
aunque solo sean pasos de una migración compatible.

Caso observado:

SCRUM-269
Models bridge
Services migration
Models cleanup
Core coordinator/archive

El workflow fue correcto, pero el proceso no tenía una estrategia formal de composición de PRs declarada desde opsxj.

## OBJETIVO

Implementar una regla formal para que opsxj:orchestrate:new genere y exija una estrategia de composición de PRs.

La estrategia debe ser consumible por:

- el agente
- el desarrollador
- opsxj:orchestrate:publish
- documentación técnica
- GitHub Actions mediante metadata simple

Resultado esperado:

opsxj define intención y estrategia
GitHub Actions ejecuta validación según esa intención

## PRINCIPIO ARQUITECTÓNICO

GitHub Actions NO debe adivinar si un PR es:

- puente
- consumidor
- cleanup
- coordinador
- final integration

Esa intención debe venir declarada desde opsxj.

## ESTRUCTURA ESPERADA

Actualizar artefactos generados por:

npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-[ID] -NonInteractive

para incluir una sección obligatoria:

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

 Order    Repo       PR Type    Validation Mode    Depends On    Merge Gate
━━━━━━━  ━━━━━━━━━  ━━━━━━━━━  ━━━━━━━━━━━━━━━━━  ━━━━━━━━━━━━  ━━━━━━━━━━━━
 1        pending    pending    pending            pending       pending

## VALORES PERMITIDOS

### Strategy

docs_only
single_repo
multi_repo_independent
multi_repo_compatible_sequence
multi_repo_breaking_sequence

### PR Type

coordinator
bridge
consumer
cleanup
implementation
final_integration
documentation

### Validation Mode

docs_only
fast_check
repo_build
architecture_guard
full_reconstruct

### Full Reconstruct Policy

not_required
final_pr_only
every_backend_pr
manual_dispatch_only

## REGLAS OBLIGATORIAS

### docs_only

Debe cumplir:

Validation Mode = docs_only
Full Reconstruct Policy = not_required

Prohibido:

abrir PRs satélite

### single_repo

Debe cumplir:

un solo repo implementation_required
Validation Mode mínimo = repo_build

Si toca backend runtime:

Full Reconstruct Policy = final_pr_only

### multi_repo_independent

Debe cumplir:

varios repos implementation_required
sin dependencia de orden entre PRs

Cada PR puede usar:

repo_build
architecture_guard

El PR coordinador debe usar:

full_reconstruct

### multi_repo_compatible_sequence

Debe cumplir:

orden de PRs obligatorio
cada PR debe compilar contra main
no puede requerir companion branch

Debe declarar:

bridge
consumer
cleanup
final_integration

### multi_repo_breaking_sequence

Debe cumplir:

bridge obligatorio
cleanup obligatorio
final_integration obligatorio

Prohibido:

mergear un PR que deje main roto
depender de ramas cruzadas para compilar main

## CAMBIOS EN OPSXJ

Actualizar:

Tools/jira-open/opsxj.ps1
Tools/jira-open/README.md
Tools/jira-open/test-*.ps1
openspec/specs/opsxj-orchestrated-flow/spec.md

## CAMBIO 1 — ORCHESTRATE:NEW

opsxj:orchestrate:new debe:

1. Crear sección PR Composition Strategy.
2. Dejar Strategy: pending.
3. Incluir tabla PR Plan.
4. Agregar instrucciones explícitas en design.md y/o sync.md.
5. No bloquear la creación inicial del cambio si está pending.

## CAMBIO 2 — ORCHESTRATE:PUBLISH

opsxj:orchestrate:publish debe bloquear si:

Strategy: pending
Final integration PR: pending
Full reconstruct policy: pending
PR Plan vacío

Mensaje esperado:

Policy enforced: PR Composition Strategy must be completed before opsxj:orchestrate:publish.

Debe validar:

- Strategy pertenece a valores permitidos.
- PR Type pertenece a valores permitidos.
- Validation Mode pertenece a valores permitidos.
- Full Reconstruct Policy pertenece a valores permitidos.
- Si strategy es multi-repo, existe más de un repo impactado o se documenta excepción.
- Si strategy es compatible/breaking sequence, existe columna Order coherente.

## CAMBIO 3 — ORCHESTRATE:ARCHIVE

opsxj:orchestrate:archive debe validar que:

- PRs declarados en PR Plan estén mergeados o justificados como traceability_only.
- El PR marcado como final_integration tenga evidencia de full_reconstruct.
- sync.md y PR Composition Strategy no se contradigan.

## CAMBIO 4 — GITHUB ACTIONS METADATA

Sin cambiar el comportamiento pesado por defecto, agregar soporte para metadata futura:

Archivo sugerido:

.opsxj/pr-validation.json

Formato:

{
  "strategy": "multi_repo_compatible_sequence",
  "repo": "MiApp.Services",
  "prType": "consumer",
  "validationMode": "repo_build",
  "finalIntegration": false,
  "fullReconstructRequired": false
}

Regla:

- Si el archivo no existe, comportamiento actual.
- Si existe, GitHub Actions puede usarlo para decidir si ejecuta fast check o full reconstruct.
- En esta implementación inicial puede quedar documentado sin cambiar todavía el workflow pesado.

## CAMBIO 5 — DOCUMENTACIÓN

Actualizar documentación técnica:

Docs/Architecture/MultiRepo/*
Docs/Codex-Agent-Strategy.md
Tools/jira-open/README.md

Agregar sección:

PR Composition Strategy

Documentar:

- quién define la estrategia
- cuándo se completa
- cómo afecta publish
- cómo afecta archive
- cómo se relaciona con GitHub Actions
- ejemplos reales

Incluir ejemplo SCRUM-269:

Strategy: multi_repo_compatible_sequence

1. MiApp.Models — bridge — repo_build
2. MiApp.Services — consumer — repo_build
3. MiApp.Models — cleanup — repo_build + architecture_guard
4. DocuArchiCore — final_integration — full_reconstruct

## PRUEBAS OBLIGATORIAS

Agregar o actualizar pruebas PowerShell existentes:

Tools/jira-open/test-opsxj-orchestrate-*.ps1

Casos mínimos:

### orchestrate:new

- genera PR Composition Strategy
- deja Strategy: pending
- no bloquea creación inicial

### orchestrate:publish

Debe fallar si:

- Strategy: pending
- Final integration PR: pending
- Full reconstruct policy: pending
- tabla PR Plan vacía
- strategy inválida
- validation mode inválido

Debe pasar si:

- strategy válida
- PR plan completo
- repos impactados coherentes con sync.md

### orchestrate:archive

Debe fallar si:

- falta PR final
- final integration no tiene evidencia de full reconstruct
- PR plan contradice sync.md

Debe pasar si:

- PR plan completo
- PRs mergeados
- final integration validado

## VALIDACIONES MANUALES

Ejecutar:

npm.cmd --prefix Tools/jira-open test

Ejecutar:

npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-TEST -NonInteractive

Validar que genera:

PR Composition Strategy

Ejecutar publish con strategy pending y confirmar bloqueo.

Ejecutar publish con strategy completa y confirmar paso.

## RESTRICCIONES CRÍTICAS

Prohibido:

- debilitar el full reconstruct actual por defecto
- permitir merge de PRs que solo compilan con companion branches
- eliminar validación multi-repo
- convertir fast check en única protección
- cambiar contratos de Jira
- romper compatibilidad de sync.md
- abrir PRs vacíos
- ocultar repos impactados como no impactados
- modificar secretos
- cambiar branch protection automáticamente

## CRITERIOS DE ACEPTACIÓN

- orchestrate:new genera estrategia de composición de PRs.
- orchestrate:publish bloquea si la estrategia sigue incompleta.
- orchestrate:archive valida coherencia entre estrategia, PRs y sync.md.
- La documentación explica cómo confluyen opsxj y GitHub Actions.
- Hay ejemplo SCRUM-269.
- Hay pruebas automatizadas.
- El comportamiento actual del full reconstruct sigue siendo default.
- No se debilita protección de main.

## ENTREGABLE FINAL

Entregar:

- archivos modificados
- explicación de la nueva estrategia
- pruebas ejecutadas
- ejemplos de sync.md
- evidencia de bloqueo publish con strategy pending
- evidencia de publish exitoso con strategy completa
- riesgos residuales
- recomendaciones para una fase 2 de fast checks en GitHub Actions

## INSTRUCCIÓN FINAL

Implementar la integración entre opsxj y GitHub Actions desde la capa de intención arquitectónica: opsxj debe declarar la estrategia de
composición de PRs y GitHub Actions debe conservar el full reconstruct como garantía final, dejando preparada la metadata para optimizaciones
futuras sin debilitar la protección de main.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-273-integracion-workflow-git-opsxjnew.