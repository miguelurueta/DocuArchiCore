## Context

- Jira issue key: SCRUM-371
- Jira summary: ARCHIVO-IDEMPONENTE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-371

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT-09 - Archive idempotente, evidencia versionada y metricas de flujo

## ROL ESPERADO

Actua como arquitecto e implementador senior de OPSXJ. Continua sobre PROMPT-05, PROMPT-06, PROMPT-07 y PROMPT-08. El objetivo es cerrar cambios multi-repo sin pasos manuales, conservando las compuertas de GitHub, OpenSpec y Jira.

## Problemas confirmados

1. La evidencia de validacion se escribe en `Tools/jira-open/.opsxj/reports`, ubicacion local que puede no viajar en el PR ni existir en el worktree de archive.
2. El primer `orchestrate:archive` prepara correctamente un archive y su PR. Un segundo comando con `-AutoMerge` vuelve a ejecutar gates que esperan artefactos activos, aunque el cambio ya fue movido al archive en el worktree persistido.
3. No existe una metrica durable por fase; despues del cierre se debe reconstruir el tiempo desde PRs y logs.

## Objetivo

Hacer `orchestrate:archive --resume` y `-AutoMerge` idempotentes, verificables y medibles.

## Implementacion requerida

### 1. Evidencia versionada

- Mover o duplicar la evidencia al cambio: `openspec/changes/<change>/validation-evidence.json`.
- Al archivar, el archivo debe viajar dentro de `openspec/changes/archive/<fecha>-<change>/`.
- La evidencia debe contener issue, change, SHA, checks, origen, timestamps y resultado.
- `orchestrate:status` y los gates deben leer primero la evidencia del cambio; la ruta `.opsxj/reports` queda solo como cache/artefacto de CI compatible.

### 2. Archive reanudable

- Persistir en `orchestration-state.json`: `archive.state`, `worktreePath` solo si es seguro/local, `branch`, `prUrl`, `prNumber`, `archiveCommitSha`, `preparedAtUtc` y `remoteVerifiedAtUtc`.
- Antes de gates de cambio activo, detectar si `archive.state` es `prepared` o si el worktree contiene ya el cambio archivado.
- En ese caso, no exigir `proposal.md`, `tasks.md` o `specs` en una ruta activa; validar el contenido archivado y el PR de archive existente.
- `-Resume` debe devolver `archive_pr_pending`, `ci_pending`, `ready_to_merge`, `remote_verification_pending` o `completed` sin crear worktree/PR duplicado.
- `-AutoMerge` debe consultar checks requeridos del PR antes de intentar merge. Con checks pendientes o fallidos debe salir sin actualizar Jira.
- Solo despues de merge, `Test-ArchivePresentOnRemoteMain` PASS y ausencia de cambio activo remoto se puede ejecutar `Set-JiraIssueToDone`.

### 3. CI y metricas

- Agregar `concurrency` al workflow multi-repo por repositorio/PR para cancelar ejecuciones obsoletas sin cancelar PRs diferentes.
- Publicar un resumen de CI con run ID, SHA, timestamps, modo de validacion y conclusion.
- Crear `flow-metrics.json` en el archive con inicio/fin/duracion de: planificacion, publicacion, espera de dependencias, CI, merge, evidencia, archive y Jira.
- `orchestrate:status -Output json` debe incluir esas metricas cuando el cambio este archivado.

## Reglas

- No borrar ni degradar el archive existente durante un reintento.
- No modificar Jira hasta verificar archive remoto.
- No fusionar un PR de archive solo por estar abierto: checks requeridos deben ser PASS.
- Mantener soporte de ramas borradas despues del merge mediante PR URL y merge SHA.
- Mantener el checkout original intacto; los worktrees temporales deben limpiarse solo al llegar a `completed` o mediante recuperacion explicita.

## Pruebas obligatorias

1. Primer archive crea exactamente un worktree, una rama y un PR.
2. `archive --resume` reutiliza el worktree/PR preparado y no exige artefactos activos.
3. `-AutoMerge` con CI pendiente no hace merge ni Jira Done.
4. `-AutoMerge` con CI PASS fusiona, verifica remoto y mueve Jira a Done.
5. Reejecutar tras `completed` es idempotente y reporta el archive existente.
6. Evidencia versionada viaja al archive y coincide con el SHA validado.
7. Status de un cambio archivado incluye metricas y estado Jira sin requerir variables de review activas.
8. Concurrencia cancela solamente la ejecucion obsoleta del mismo PR.
9. Suites existentes de archive, status, validation evidence, workflow y tooling governance siguen pasando.

## Entrega

Reportar el contrato de estado de archive, cambios de workflow, evidencia versionada, metricas, pruebas de reintento y una demostracion de `archive --resume -AutoMerge` sin fallback manual.

## CONTEXTO Y LIMITES DE CAPA

Este cambio solo opera `Tools/jira-open`, OpenSpec, GitHub Actions, GitHub PR y Jira. No crea ni modifica APIs, controllers, DTOs, modelos, tablas, migraciones o repositories de negocio. Si una ampliación posterior requiere API, se deberá abrir otro cambio con ruta física canónica, `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI y errores `AppResponses<T>` con `errors[].Code`, `errors[].UserMessage` y `requestId` sanitizado. Nunca exponer `ex.Message`, SQL, stack traces, tokens o secretos; controller sin SQL ni acceso directo a repository y delegación a service/use case.

Si excepcionalmente se toca un repository, usar `DapperCrudEngine + QueryOptions`, SQL parametrizado y allowlists existentes; no EF ni SQL concatenado.

## RESTRICCIONES CRITICAS

- Jira solo cambia a Done/Finalizado después de merge y verificación del archive en `origin/main`.
- Reintentar archive no puede requerir artefactos activos si ya existe archive preparado; debe reutilizar estado, PR y worktree compatibles.
- `-AutoMerge` consulta checks requeridos PASS antes de mergear.
- No duplicar PR, worktree, rama, spec consolidada ni transición Jira.
- No hacer push directo a main, force push, reset, clean, restore, stash ni checkout destructivo.
- No loguear tokens, passwords, connection strings, contenido documental o SQL sensible.

## DOCUMENTACION TECNICA

Crear o actualizar `Docs/Architecture/orquestador/Core/SCRUM-[ID]-archive-idempotente-opsxj/` con `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Observabilidad.md`, `09-Riesgos-Y-Compatibilidad.md` y `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Los documentos API/frontend deben registrar `no_aplica` y el contrato CLI/JSON de archive.

Documentar funciones, parámetros, retorno, errores, estados de reintento, condiciones de Jira y retención de métricas.

## PRUEBAS Y OBSERVABILIDAD

Ejecutar build, pruebas unitarias y focales de tooling; contract/DI/repository/E2E según aplique y justificar los no aplicables. Los logs/metricas deben incluir `requestId` o `flowRunId`, `usuarioId` cuando exista, `durationMs`, `errorCode`, `metaStatus`, archivo, PR, SHA, estado Jira y causa de bloqueo.

## CRITERIOS DE ACEPTACION

- Un archive preparado puede finalizar con `--resume -AutoMerge` sin fallback manual.
- Archive remoto, estado OpenSpec y Jira son consistentes después de cada reintento.
- Evidencia y métricas viajan en el cambio archivado y no dependen de archivos locales ignorados.
- No se crean APIs ni se modifican repositories de negocio fuera de alcance.
- Todas las pruebas existentes y nuevas pasan.

## ENTREGABLE FINAL

Entregar contrato de estado, archivos y workflows modificados, evidencia versionada, métricas, build/unit/focal, documentación, riesgos y demostración completa de reintento.

## PLANTILLA ENTERPRISE TRANSVERSAL

La ruta obligatoria de documentación es `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/` o `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`. Para un FIX se debe ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

Rutas esperadas: `Tools/jira-open/opsxj.ps1`, `Tools/jira-open/ci-pr-validation.ps1`, `Tools/jira-open/test-opsxj-*.ps1` y `.github/workflows/reusable-multirepo-backend-build.yml`. No crear componentes fuera de ellas. Si otro cambio habilita una API, usar `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `[ApiController]`, `[Authorize]`, `AppResponses<T>`, Swagger/OpenAPI, `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.

La Sanitizacion debe cubrir SQL, rutas, secretos, stack trace y excepciones técnicas. No ex.Message crudo hacia frontend. No SQL, no acceso directo a repositories, delegar a service/use case. La DI debe estar en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; `Program.cs` solo conserva `builder.Services.Add<Modulo>(builder.Configuration)`.

Toda prueba E2E debe ejecutarse en `Tools/e2e-agent/` o contar con justificación formal. Si aplica repository, usar `DapperCrudEngine + QueryOptions`.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-371-archivo-idemponente.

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