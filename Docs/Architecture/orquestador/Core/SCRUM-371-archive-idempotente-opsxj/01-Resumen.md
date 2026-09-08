# SCRUM-371 — Archive idempotente OPSXJ

## Objetivo

Cerrar cambios OpenSpec sin repetir compuertas ni depender de archivos locales:
la evidencia viaja versionada, el archive se puede reanudar y las métricas quedan
en el directorio archivado.

## Alcance

| Elemento | Decisión |
|---|---|
| Repo con cambio | `DocuArchiCore` |
| Rutas | `Tools/jira-open/opsxj.ps1`, pruebas de tooling y workflow CI |
| Satélites | `traceability_only`; no se modifican |
| API / frontend | `no_aplica` |
| Persistencia de negocio | `no_aplica` |

Repos impactados: `DocuArchiCore`; los satélites son solo trazabilidad.
Endpoint: `no_aplica`; el punto de entrada es la CLI OPSXJ.

## Flujo resultante

1. `validation:evidence` escribe `openspec/changes/<change>/validation-evidence.json` y la caché compatible.
2. Archive prepara un worktree administrado, mueve el cambio y crea o reutiliza un PR.
3. `-Resume` consulta el PR y devuelve su estado sin volver a evaluar el cambio activo.
4. `-AutoMerge` solo fusiona con checks exitosos.
5. Después de verificar el archive remoto y la ausencia de cambio activo, se confirma Jira.

La evidencia, el `orchestration-state.json` y `flow-metrics.json` se archivan
juntos. El estado remoto posterior al merge se consulta de forma no mutante.
