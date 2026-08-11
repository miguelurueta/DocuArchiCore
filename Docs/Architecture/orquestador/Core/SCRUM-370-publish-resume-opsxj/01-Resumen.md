# SCRUM-370 — Publish reanudable OPSXJ

## Objetivo

Permitir que `opsxj:orchestrate:publish -Resume` recupere el estado real de PRs, merges y CI sin degradar implementaciones históricas a trazabilidad por la ausencia de un diff local.

## Alcance

- `Tools/jira-open/opsxj.ps1`.
- Prueba focal de publish y estado versionado OpenSpec.
- Coordinador `DocuArchiCore`; los satélites se observan mediante GitHub, no reciben cambios de código en este SCRUM.

## Repos

| Repositorio | Responsabilidad |
|---|---|
| `DocuArchiCore` | Implementa OPSXJ, pruebas y documentación. |
| Satélites | Solo fuente de estado remoto; sin modificación en este SCRUM. |

## Endpoint

No aplica endpoint HTTP. La entrada es el comando `opsxj:orchestrate:publish -Resume`; no hay controller ni Swagger.

## Resultado

La ruta sin banderas se conserva. `-Resume` usa `orchestration-state.json`, `sync.md` como proyección y GitHub como fuente de verdad remota. `-AutoMerge` queda explícitamente opt-in.
