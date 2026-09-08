# Cambios técnicos

| Ubicación | Pieza | Responsabilidad | Entrada | Salida |
|---|---|---|---|---|
| `Tools/jira-open/opsxj.ps1` | Estado persistido | Leer, validar y escribir JSON de forma atómica | Cambio OpenSpec, Jira, PR Plan | `orchestration-state.json` válido |
| `Tools/jira-open/opsxj.ps1` | Proyección | Derivar filas de `sync.md` desde el estado | Estado validado | `sync.md` compatible |
| `Tools/jira-open/opsxj.ps1` | Grafo | Resolver dependencias desde PR Plan o plantilla declarativa | `design.md`, `sync.md` | `dependsOn` por repo |
| `Tools/jira-open/test-opsxj-orchestration-state.ps1` | Prueba focal | Verificar creación, idempotencia y bloqueos | Fixture Git/Jira/GitHub | PASS/FAIL |

`Write-ChangeArtifacts` conserva artefactos ya existentes en reintentos. Esto evita perder refinamientos humanos, el estado persistido o la trazabilidad del PR.

La única plantilla admitida es `dto-service-api-core`. Solo se aplica cuando el PR Plan no declara dependencias. Si ambos mecanismos declaran el grafo, el flujo se bloquea con `OPSXJ_TOPOLOGY_PLAN_CONFLICT`.
