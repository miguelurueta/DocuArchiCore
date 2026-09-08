# Contrato y allowlist

## Entrada del gate

`Tools/jira-open/validation-gate.ps1` recibe:

| Parámetro | Descripción |
|---|---|
| `PlanPath` | Plan serializado del `HEAD` actual. |
| `AttestationPath` | Atestación remota descargada por Actions. |
| `RemoteRunStatus` | Estado observado del run que originó la atestación. |
| `RemoteRunConclusion` | Conclusión observada del mismo run. |
| `Output` | `json` o `github`. |

Su salida incluye `status`, `failureCode`, `nextAction`, `reason`,
`validationUnitId` y si se reutilizó atestación. Ninguno de esos campos contiene
tokens, secretos ni rutas de desarrollo.

## Atestación schema 2

Una atestación válida tiene `origin=remote` y los siguientes campos:

```text
validationUnitId, functionalSha, manifestDigest, profiles,
requiredChecks, checkResults, runId, conclusion, snapshotHeadSha,
materializedHeads
```

`materializedHeads` representa exactamente los siete repositorios del manifest.
Cada elemento de `checkResults` tiene `name`, `conclusion` y `applicable`. Todo
check requerido debe existir, ser aplicable y concluir `success`. `skipped` sólo
es válido en una entrada no aplicable y nunca satisface un check requerido.

Los artefactos schema 1 se preservan como historial, pero no autorizan merges:
carecen de resultados por check.

## Allowlist posterior al snapshot

| Ruta | ¿Reutiliza atestación? |
|---|---|
| `Docs/**`, `docs/**` | Sí |
| `openspec/changes/archive/**` | Sí |
| `openspec/specs/<capacidad>/spec.md` | Sí, únicamente cuando el plan está marcado como evidencia de archive y sincroniza ese archive. |
| `openspec/**/sync.md` | Sí |
| `openspec/**/architecture-review.json` | Sí |
| `openspec/**/validation-evidence.json` | Sí |
| `openspec/**/operationalSnapshot.json` | Sí |
| `openspec/**/flow-metrics.json` | Sí |
| `openspec/**/orchestration-state.json` | Sí |
| Código, `.sln`, proyecto, manifest, perfil, `Tools/**`, workflow | No |

Una ruta fuera de esta tabla devuelve
`OPSXJ_PLAN_POST_SNAPSHOT_NOT_ALLOWLISTED` o
`OPSXJ_GATE_POST_SNAPSHOT_NOT_ALLOWLISTED`; el operador debe generar una unidad
funcional y atestación nuevas.
