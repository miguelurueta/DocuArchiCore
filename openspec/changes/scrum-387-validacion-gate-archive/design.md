## Context

- Jira issue key: SCRUM-387
- Jira summary: VALIDACION-GATE-ARCHIVE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-387

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT 15 - `validation-gate` y archive sin reconstrucción redundante

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Modelo RF-30, RF-31, RF-35, RNF-05/RNF-08 y etapas 10-11 |
| Tipo | Gate de merge, evidencia y archive |
| Prioridad | 5 |
| Dependencia | Prompts 10 a 14 |
| Desbloquea | Activación administrativa de protección de rama |
| Ámbito | `opsxj.ps1`, workflows, pruebas de archive/estado/evidencia y documentación |

## Prompt

````text
Actúa como implementador senior de GitHub Actions, PowerShell, OpenSpec y gobernanza de merge. Crea un cambio OpenSpec independiente para implementar `validation-gate` y alinear `opsxj:orchestrate:archive` con la atestación remota del Prompt 14.

Lee en especial la etapa 10 y 11 del modelo, el flujo actual de `Invoke-OrchestrateArchive`, `Invoke-PreparedArchiveResume`, `Ensure-ArchivePullRequest`, los tests de archive y el plan/atestación del Prompt 14.

## Resultado requerido

Un PR sólo puede fusionarse si su HEAD conserva una atestación remota exitosa y compatible para su unidad funcional. Un commit posterior de evidencia, métricas, `sync.md`, revisión o archive permitido puede usar esa atestación, pero no puede inventarla ni reemplazarla.

El archive puede conservar su PR separado por trazabilidad y protección de la rama principal, pero dicho PR debe ejecutar sólo detector + gate liviano cuando su diff esté dentro de la allowlist y la unidad previamente fusionada tenga atestación válida. Nunca debe iniciar restore, build ni pruebas completas sólo porque abre/sincroniza el PR de archive.

## `validation-gate`

Implementar un check siempre visible que:

1. resuelva el plan del PR actual;
2. compare `validationUnitId`, `functionalSha`, digest, perfil y SHA materializados contra la atestación remota;
3. inspeccione los cambios posteriores a `functionalSha` y aplique allowlist explícita;
4. acepte `skipped` sólo cuando el plan declare el job no aplicable;
5. bloquee atestación ausente, pendiente, cancelada, fallida, de otra unidad o con checks omitidos;
6. emita código y acción correctiva legibles.

El gate no recompila, no crea atestaciones y no hace merge automático.

## Corrección quirúrgica de archive

Mantener la seguridad actual: worktree dedicado, PR de archive idempotente, verificación remota antes de Jira y protección del checkout llamador. Cambiar únicamente lo necesario para:

- consultar y referenciar la `validationUnitId` ya aprobada;
- versionar `operationalSnapshot.json` y `flow-metrics.json` como evidencia permitida;
- evitar commits funcionales y evitar un segundo commit de evidencia si puede preparar los artefactos antes de abrir el PR;
- hacer que cualquier commit posterior de archive sea clasificado como evidencia permitida y reutilice la atestación, no una nueva reconstrucción;
- no repetir gates que requieren artefactos activos cuando el archive ya esté preparado;
- pasar Jira a Done sólo después de merge y verificación de archive remoto.

Si el PR de archive no puede conservar la atestación por un cambio fuera de allowlist, bloquearlo con causa concreta; no degradarlo a verde documental.

## Administración de GitHub

Preparar, sin aplicar automáticamente, instrucciones verificables para configurar `validation-gate` como check requerido, habilitar permisos mínimos de lectura y migrar cambios legacy. La protección de rama sólo se activa tras evidencia de estabilidad y autorización explícita.

## Pruebas obligatorias

- evidencia permitida posterior a una atestación válida pasa gate sin build;
- la misma evidencia sin atestación queda bloqueada;
- archivo `.cs`, manifest, solución, perfil o workflow posterior invalida la unidad;
- abrir, actualizar y fusionar PR archive no ejecuta reconstrucción pesada para evidencia permitida;
- archive no duplica rama, worktree, PR, commit ni transición Jira al reintentar;
- gate distingue atestación de otro SHA/digest/perfil;
- `skipped` permitido y `skipped` indebido;
- el checkout de desarrollo continúa en misma rama, HEAD y estado;
- pruebas de CI verifican las tres rutas: PR archive, sincronización del PR y push posterior a main.

Entregar resultados de pruebas, contrato del gate, tabla de allowlist y pasos administrativos pendientes. No aplicar cambios de visibilidad de repositorios ni protección de ramas sin autorización.
````

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-387-validacion-gate-archive.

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