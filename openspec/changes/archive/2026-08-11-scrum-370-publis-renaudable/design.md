## Context

- Jira: SCRUM-370 — PUBLIS-RENAUDABLE.
- Antecedente: SCRUM-369 agregó `orchestration-state.json` como fuente de verdad y `sync.md` como proyección compatible.
- Problema: la ruta histórica de `orchestrate:publish` clasifica desde el diff actual; después de un merge puede olvidar que un satélite ya tuvo implementación real.
- Alcance: tooling en `Tools/jira-open`, OpenSpec y documentación. No hay API, frontend, SQL ni cambio de repositorios de negocio.

## Decision

`opsxj:orchestrate:publish` conserva sin cambios la ruta invocada sin banderas. Las nuevas banderas activan una ruta separada y compatible:

```text
publish -Resume [ -AutoMerge ]
  -> leer orchestration-state.json
  -> ordenar nodos por dependsOn
  -> reconciliar PR, SHA y checks con GitHub
  -> persistir estado + proyectar sync.md después de cada transición
  -> versionar artefactos estabilizados una sola vez
```

Estados de PR admitidos:

```text
planned -> pr_created -> waiting_dependencies -> ci_pending
        -> ready_to_merge -> merged
                        -> ci_failed | blocked
```

## State Contract

Se mantiene `schemaVersion: "1.0"`. Por nodo se amplía `validation` de forma aditiva con:

| Campo | Uso |
|---|---|
| `dependencySha` | Huella ordenada de SHA de dependencias ya observadas. |
| `lastCheckedAtUtc` | Momento del último snapshot remoto. |
| `errorCode` | Código seguro `OPSXJ_*`; no incluye excepción cruda. |
| `nextAction` | Acción segura y accionable para el operador. |

GitHub es la fuente de verdad remota. Si el PR está fusionado, se conservan `impactType: implementation_required`, URL, número, SHA y fecha; nunca se degrada a `traceability_only` por carecer de diff o por una rama borrada.

Un nodo pasa a `traceability_only` únicamente si no tiene PR persistido, no tiene merge persistido y `Invoke-OrchestratedRepoPublish` confirma que no hay diff real.

## Dependency And CI Rules

1. Un nodo con dependencias no fusionadas queda `waiting_dependencies`; no se crea su PR.
2. Una dependencia fusionada aporta su SHA a `dependencySha`.
3. Si la huella cambia y el check entrega un run de GitHub Actions, se relanza una sola vez y el nodo pasa a `ci_pending`.
4. La misma huella no relanza CI otra vez.
5. Checks pendientes, fallidos o omitidos mantienen `ci_pending`/`ci_failed` y bloquean `-AutoMerge`.
6. `-AutoMerge` solo ejecuta el merge de un nodo `ready_to_merge` con todos los checks observados en `success`; sin la bandera se devuelve la siguiente acción.

## Remote Safety And Observability

- `Invoke-GitHubApi` usa timeout de 30 segundos y hasta tres intentos para fallos transitorios.
- Los errores remotos se normalizan a `OPSXJ_GITHUB_TRANSIENT` u `OPSXJ_GITHUB_REMOTE_FAILURE` y no exponen token, payload ni excepción técnica.
- Cada transición registra `flowRunId`, repo, PR, SHA, dependencia, `durationMs`, `errorCode` y `metaStatus`.
- El estado se escribe atómicamente con un respaldo temporal y `sync.md` se deriva inmediatamente desde ese estado.

## Non-Applicable Layers

| Capa | Decisión |
|---|---|
| Controller / API | No aplica: no se expone HTTP de negocio. |
| DTOs / Models | No aplica: solo contrato CLI/JSON interno versionado. |
| Services / Repositories / SQL | No aplica: no hay caso de uso de negocio ni persistencia. |
| DI | No aplica: el script PowerShell no registra servicios de aplicación. |
| E2E frontend | No aplica: las pruebas focales simulan GitHub y repos Git locales. |

## PR Composition Strategy

Strategy: single_repo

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

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | OPSXJ focal suite PASS |
