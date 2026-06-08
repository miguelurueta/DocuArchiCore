# SCRUM-261 - Workspace Guard CLI Gates

## Resumen

SCRUM-261 integra `opsxj:workspace:guard` como gate oficial dentro del CLI `opsxj`.

Este cambio implementa la fase `PROMPT 3A - CLI gates`:

```text
repo-catalog.json
        ↓
workspace-guard.ps1
        ↓
opsxj:orchestrate:new / publish / archive
```

El CLI no duplica reglas. Solo invoca el guard creado en SCRUM-260.

## Artefactos Modificados

| Artefacto | Cambio | Mejora |
|---|---|---|
| `Tools/jira-open/opsxj.ps1` | Agrega `Invoke-WorkspaceGuardGate` e integra llamadas en `orchestrate:new`, `orchestrate:publish` y `orchestrate:archive`. | El flujo oficial queda protegido por el guard. |
| `Tools/jira-open/package.json` | Agrega `opsxj:test-workspace-guard-cli`. | Permite validar el gate CLI con npm. |
| `Tools/jira-open/test-opsxj-workspace-guard-cli-flow.ps1` | Nueva prueba focal. | Verifica que publish se bloquea cuando el guard falla. |
| `Tools/jira-open/test-opsxj-orchestrate-publish-flow.ps1` | Activa test hook de guard exitoso. | Mantiene prueba existente enfocada en publish satelite. |
| `Tools/jira-open/test-opsxj-orchestrate-archive-flow.ps1` | Activa test hook de guard exitoso. | Mantiene prueba existente enfocada en archive. |
| `Tools/jira-open/test-opsxj-orchestrate-worktree-flow.ps1` | Activa test hook de guard exitoso. | Mantiene prueba existente enfocada en worktrees. |

## Comportamiento Implementado

| Flujo | Guard | Bloquea | Motivo |
|---|---|---|---|
| `orchestrate:new` | `-Mode advisory` | No | Debe permitir exploracion e inicio de OpenSpec. |
| `orchestrate:publish` | `-Mode strict -ChangedOnly` | Si | No debe publicar deuda nueva. |
| `orchestrate:archive` | `-Mode strict` | Si | No debe archivar ni cerrar Jira con deuda nueva. |

## Helper Principal

Funcion:

```powershell
Invoke-WorkspaceGuardGate
```

Responsabilidades:

- validar precondiciones;
- detectar workspace mode;
- invocar `Tools/jira-open/workspace-guard.ps1`;
- capturar stdout, stderr y exit code;
- usar JSON del guard si parsea;
- registrar `GuardExecutionContext`;
- bloquear solo cuando el flujo es strict requerido.

## Precondiciones

| Archivo | Requerido |
|---|---|
| `openspec/context/repo-catalog.json` | Si |
| `openspec/context/workspace-guard-baseline.json` | Si |
| `Tools/jira-open/workspace-guard.ps1` | Si |
| `Tools/jira-open/package.json` con `opsxj:workspace:guard` | Si |

Si faltan en `orchestrate:new`, se registra warning y continua.

Si faltan en `orchestrate:publish` o `orchestrate:archive`, el flujo falla.

## Workspace Modes

| Modo | Definicion |
|---|---|
| `FULL` | Todos los repos requeridos por `repo-catalog.json` existen. |
| `PARTIAL` | Algunos repos requeridos existen y otros faltan. |
| `CATALOG_ONLY` | No se puede validar grafo completo; solo catalogo/baseline/documentacion. |

SCRUM-261 detecta el modo para observabilidad. La decision de bloqueo sigue dependiendo del exit code del guard.

## GuardExecutionContext

Se registra con `Write-OpsxjLog`.

Campos:

| Campo | Descripcion |
|---|---|
| `guardRunId` | Id unico de ejecucion. |
| `guardMode` | `advisory` o `strict`. |
| `changedOnly` | `true` en publish. |
| `workspaceMode` | `FULL`, `PARTIAL` o `CATALOG_ONLY`. |
| `repoCatalogVersion` | Version del catalogo si esta disponible. |
| `baselineVersion` | Version/schema del baseline. |
| `guardDurationMs` | Duracion. |
| `baselineMatches` | Baseline hits si el JSON lo expone. |
| `newViolations` | Errores no baselined si el JSON los expone. |
| `warnings` | Conteo de warnings. |
| `errors` | Conteo de errores. |
| `exitCode` | Exit code del guard. |

## JSON Y Fallback

El helper invoca el guard con:

```powershell
-Output json
```

Si parsea:

- usa `status`;
- usa `summary.warnings`;
- usa `summary.baselineHits`;
- cuenta errores no baselined desde `violations`.

Si no parsea:

- conserva output humano;
- usa exit code como fuente de verdad;
- bloquea strict si exit code es distinto de cero.

## Testing

Prueba nueva:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard-cli
```

Valida:

- `orchestrate:publish` invoca gate strict;
- un fallo del guard bloquea publish;
- no se publican PRs si el guard falla;
- el mensaje conserva regla/problema/expected del guard.

Tambien se mantienen pruebas existentes:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-publish
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-archive
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-worktree
```

Estas pruebas activan un test hook con guard exitoso para preservar su foco original.

## Limites

SCRUM-261 no implementa:

- CI enforcement obligatorio;
- Codespaces enforcement obligatorio;
- secret scanner enterprise;
- `ChangedOnly` con merge-base;
- bootstrap/doctor de repos;
- cambios en repos satelite;
- cambios en `.sln` o `.csproj` productivos.

## Relacion Con Prompts

| Prompt | Relacion |
|---|---|
| Prompt 1 / SCRUM-259 | Provee `repo-catalog.json`. |
| Prompt 2A / SCRUM-260 | Provee `workspace-guard.ps1`. |
| Prompt 2B | Futuro `ChangedOnly` avanzado con merge-base. |
| Prompt 2C | Futuro secret scanner enterprise. |
| Prompt 2D | Futuro enforcement CI/Codespaces. |
| Prompt 3A / SCRUM-261 | Integra gates en CLI. |

## Troubleshooting

| Sintoma | Causa probable | Accion |
|---|---|---|
| `workspace guard preconditions missing` | Falta catalogo, baseline, script o package script. | Ejecutar/mergear Prompt 1 y Prompt 2A antes. |
| Publish falla con `workspace guard failed` | El guard retorno exit code distinto de cero. | Revisar Rule/File/Problem/Expected en salida. |
| Archive falla antes de mover OpenSpec | Guard strict detecto error. | Resolver deuda o baseline vigente. |
| `new` muestra warning pero continua | Advisory no bloqueante. | Revisar warning antes de implementar. |

## Validacion Recomendada

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard-cli
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard
openspec.cmd validate scrum-261-implementacion-workspace-guard-cli --strict
```
