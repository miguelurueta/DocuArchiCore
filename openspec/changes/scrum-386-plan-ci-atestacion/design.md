## Context

- Jira issue key: SCRUM-386
- Jira summary: PLAN-CI-ATESTACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-386

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT 14 - Plan de CI y atestación remota por unidad inmutable

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Modelo RF-26 a RF-32, RNF-07/RNF-08 y etapa 9 |
| Tipo | Clasificación, GitHub Actions y atestación |
| Prioridad | 4 |
| Dependencia | Prompts 10 a 13 |
| Desbloquea | Prompt 15 |
| Ámbito | `ci-pr-validation.ps1`, workflows multi-repo, artefactos y pruebas |

## Prompt

````text
Actúa como implementador senior de GitHub Actions, PowerShell, Git y CI reproducible. Crea un cambio OpenSpec independiente para reemplazar la clasificación escalar actual por un plan de validación y una atestación remota inmutables.

Lee el modelo arquitectónico, los contratos del Prompt 10, el comando local del Prompt 13, `.github/workflows/multirepo-backend-build.yml`, `reusable-multirepo-backend-build.yml`, `ci-pr-validation.ps1` y sus pruebas.

## Problema específico

Un `pull_request` no debe asumir que `github.event.before` existe o representa un rango fiable. La implementación actual cae por ello en `full_reconstruct` incluso para archive/evidencia. A la vez, usar sólo el diff completo del PR para programar costo repetiría la reconstrucción tras cada commit documental.

## Objetivo

El detector debe responder dos preguntas separadas:

1. ¿Cuál es la unidad funcional efectiva del PR actual y qué checks exige?
2. ¿El evento entrante aporta una unidad funcional nueva o sólo evidencia permitida de una unidad ya atestada?

Generar un `validation-plan` normalizado con base/head del PR, `functionalSha`, manifiesto/digest, `validationUnitId`, versión de clasificador, perfiles/checks requeridos, allowlist posterior y razones. El plan local y remoto debe ser idéntico para el mismo fixture Git.

## Reglas de detección

- Para `push`, usar `before..after` sólo cuando el rango exista y sea verificable.
- Para PR, obtener explícitamente `base.sha` y `head.sha`; no depender de un campo inexistente o ambiguo. Si no puede determinarse el cambio entrante, evaluar el PR completo y consultar atestaciones compatibles antes de decidir costo.
- Determinar el snapshot funcional mediante manifiesto y diff completo PR; cambios posteriores sólo pueden reutilizarlo si pertenecen a la allowlist.
- `.cs`, `.csproj`, `.sln`, props/targets, NuGet, lock, manifest, solución, reconstrucción y workflow de build invalidan la unidad previa.
- `Tools/jira-open/**` exige perfil OPSXJ; `Tools/e2e-agent/**` exige Node; documentación, evidencia y archive permitido sólo pueden ser livianos si existe atestación compatible.
- Rango ausente, manifiesto ambiguo, SHA inexistente o clasificación insuficiente nunca producen un verde artificial: la unidad queda bloqueada o exige validación explícita.

## Atestación remota

Tras una validación CI exitosa publicar un artefacto JSON inmutable conforme al Prompt 10, con `origin=remote`, `runId`, SHA funcional, digest, perfiles, comandos, conclusiones y heads materializados. Debe ser recuperable por el gate del Prompt 15 y no debe sobrescribirse por commits de evidencia.

## Workflows

- El detector y el futuro gate se crean para todo PR; no usar filtros `paths` que dejen checks requeridos pendientes.
- La validación pesada se ejecuta sólo para una unidad funcional sin atestación compatible.
- Los jobs invocan el mismo perfil canónico del Prompt 13 y reconstruyen por manifiesto.
- La concurrencia pesada se agrupa por `validationUnitId`; los commits documentales no cancelan una validación funcional de esa misma unidad.
- Separar la concurrencia liviana de gate por PR.
- Capacidad, cuota o secreto faltante se registran como `blocked`, nunca como `docs_only` exitoso.

## Pruebas obligatorias

- payload de apertura, sincronización, reapertura y push a main con fixtures realistas;
- archive/evidencia en PR con atestación compatible: detector+gate, sin build;
- archive/evidencia sin atestación: bloqueo visible, no verde;
- cambio funcional posterior: nueva unidad y nueva atestación;
- manifest y SHA de satélites exactos en el artefacto remoto;
- perfiles backend, OPSXJ y Node; unión de perfiles;
- concurrencia de dos PR y de dos eventos del mismo PR;
- ausencia de `before` en PR no provoca una reconstrucción redundante si el gate puede verificar la atestación compatible.

No activar todavía una protección de rama administrativa: reportar su nombre y prerequisitos para el Prompt 15.
````

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-386-plan-ci-atestacion.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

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