## Context

- Jira issue key: `SCRUM-261`
- Jira summary: `IMPLEMENTACION-WORKSPACE-GUARD-CLI`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-261
- Fase: `PROMPT 3A - CLI gates`
- Dependencias ya implementadas:
  - Prompt 1 / SCRUM-259: `openspec/context/repo-catalog.json`
  - Prompt 2A / SCRUM-260: `Tools/jira-open/workspace-guard.ps1`

## Problem Statement

`opsxj:workspace:guard` existe, pero el CLI oficial todavia no lo usa para proteger el flujo real.

El problema a resolver no es crear nuevas reglas de arquitectura. El problema es hacer que el flujo oficial ejecute el guard en el momento correcto:

| Flujo | Modo requerido | Bloquea |
|---|---|---|
| `orchestrate:new` | `advisory` | No |
| `orchestrate:publish` | `strict -ChangedOnly` | Si |
| `orchestrate:archive` | `strict` | Si |

## Preconditions

La implementacion debe fallar temprano si falta alguna precondicion:

| Artefacto | Regla |
|---|---|
| `openspec/context/repo-catalog.json` | Obligatorio para publish/archive. |
| `openspec/context/workspace-guard-baseline.json` | Obligatorio para strict. |
| `Tools/jira-open/workspace-guard.ps1` | Obligatorio para cualquier gate. |
| `Tools/jira-open/package.json` script `opsxj:workspace:guard` | Obligatorio para ejecucion uniforme. |

`orchestrate:new` puede continuar con warning si el guard no puede ejecutarse, porque su objetivo es abrir exploracion. `orchestrate:publish` y `orchestrate:archive` deben fallar.

## Architecture

La integracion debe vivir en `Tools/jira-open/opsxj.ps1`.

El helper recomendado:

```text
Invoke-WorkspaceGuardGate
```

Responsabilidades:

1. Verificar precondiciones.
2. Detectar modo de workspace.
3. Construir argumentos del guard.
4. Ejecutar `workspace-guard.ps1` o script npm equivalente.
5. Capturar stdout/stderr/exit code.
6. Intentar parsear JSON si se usa `-Output json`.
7. Registrar un `GuardExecutionContext` en logs `opsxj`.
8. Bloquear solo cuando el gate sea obligatorio y el guard falle.

Prohibido:

- duplicar reglas de `ProjectReference`;
- duplicar reglas de `Compile Include`;
- duplicar allowed project references;
- crear una segunda matriz de repos fuera del catalogo;
- convertir este ticket en CI/Codespaces enforcement.

## Workspace Modes

SCRUM-261 debe definir y detectar los modos base:

### FULL

Todos los repos requeridos por `repo-catalog.json` existen fisicamente.

Uso:

- `orchestrate:new`: advisory normal.
- `orchestrate:publish`: strict `-ChangedOnly`.
- `orchestrate:archive`: strict full.

### PARTIAL

Algunos repos requeridos faltan.

Uso:

- `orchestrate:new`: continuar con warning.
- `orchestrate:publish`: bloquear si el guard strict falla.
- `orchestrate:archive`: bloquear si el guard strict falla.

### CATALOG_ONLY

Solo se puede validar catalogo, baseline y documentacion/OpenSpec.

Uso:

- `orchestrate:new`: continuar con warning.
- `orchestrate:publish`: permitir solo si el cambio es documental/catalog-only y el guard no reporta errores.
- `orchestrate:archive`: permitir solo si el cambio documental/catalog-only ya fue validado y el guard no reporta errores.

Nota: en SCRUM-261 no se implementa un clasificador enterprise de archivos. Si el guard 2A no tiene informacion suficiente, el CLI debe preferir bloquear publish/archive antes que publicar deuda nueva.

## Guard Commands

### orchestrate:new

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

Comportamiento:

- registrar salida;
- continuar con findings advisory;
- no impedir la creacion del OpenSpec.

### orchestrate:publish

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Comportamiento:

- ejecutar antes de publicar PRs o hacer push final;
- si falla, detener publish;
- mostrar salida humana del guard;
- registrar log `opsxj`.

### orchestrate:archive

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict
```

Comportamiento:

- ejecutar antes de archivar OpenSpec, cerrar Jira o cleanup final;
- si falla, detener archive;
- no reemplazar la validacion de merge multi-repo;
- no agregar una nueva validacion de ancestry que rompa squash merge.

## GuardExecutionContext

Registrar como hashtable o JSON log liviano:

| Campo | Descripcion |
|---|---|
| `guardRunId` | Identificador por ejecucion. |
| `guardMode` | `advisory` o `strict`. |
| `changedOnly` | Boolean. |
| `workspaceMode` | `FULL`, `PARTIAL`, `CATALOG_ONLY`. |
| `repoCatalogVersion` | Version del catalogo si existe. |
| `baselineVersion` | Version/schema del baseline si existe. |
| `guardDurationMs` | Duracion. |
| `baselineMatches` | Conteo si el JSON lo expone. |
| `newViolations` | Conteo de errores no baselined si el JSON lo expone. |
| `warnings` | Conteo de warnings. |
| `errors` | Conteo de errores. |
| `exitCode` | Exit code del guard. |

## JSON Strategy

Si `workspace-guard.ps1` soporta `-Output json`, el helper puede usarlo internamente.

Reglas:

- Si el JSON parsea, usar `summary` para logs.
- Si el JSON no parsea, usar exit code y output humano.
- No bloquear la implementacion si el JSON actual es minimo.
- No mezclar logs humanos cuando se solicite JSON al guard.

## Logging

Usar el mecanismo actual de `Write-OpsxjLog`.

Eventos esperados:

| Step | Estado |
|---|---|
| `workspace_guard_start` | Inicio del gate. |
| `workspace_guard_result` | Resultado PASS/WARN/FAIL. |
| `workspace_guard_blocked` | Publish/archive bloqueado por strict. |
| `workspace_guard_advisory_warning` | Advisory genero hallazgos pero continuo. |

## Testing Strategy

Agregar o extender pruebas PowerShell en `Tools/jira-open` para cubrir:

- `orchestrate:new` invoca advisory y continua;
- `orchestrate:publish` invoca strict `-ChangedOnly`;
- `orchestrate:publish` falla si el guard falla;
- `orchestrate:archive` invoca strict;
- `orchestrate:archive` falla si el guard falla;
- repo-catalog faltante bloquea publish/archive;
- baseline invalido bloquea publish/archive;
- warning no bloqueante no detiene publish/archive si exit code es 0;
- squash merge no queda afectado por una validacion nueva de ancestry.

Las pruebas deben evitar llamadas reales a Jira/GitHub. Usar variables de entorno, mocks o rutas temporales siguiendo los patrones existentes de `Tools/jira-open/test-*.ps1`.

## Documentation

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-261-Workspace-Guard-CLI-Gates.md
```

Debe documentar:

- comportamiento en `orchestrate:new`;
- comportamiento en `orchestrate:publish`;
- comportamiento en `orchestrate:archive`;
- baseline;
- workspace modes;
- ChangedOnly 2A;
- relacion con Prompt 2B/2C/2D;
- troubleshooting;
- limitacion de CI/Codespaces fuera de alcance.

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

## Validation

Comandos esperados:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard
openspec.cmd validate scrum-261-implementacion-workspace-guard-cli --strict
```

Si solo se toca tooling PowerShell y documentacion, `dotnet build` no aplica y debe documentarse.

## Risk Analysis

| Riesgo | Mitigacion |
|---|---|
| Bloquear `orchestrate:new` y frenar exploracion. | `new` solo usa advisory y continua con warnings. |
| Duplicar reglas en `opsxj`. | `opsxj` solo invoca el guard. |
| Romper publish por warnings. | Publish/archive bloquean por exit code del guard, no por texto. |
| Romper archive con squash merge. | No agregar nueva validacion de ancestry; mantener comportamiento existente o corregirlo aparte. |
| Bloquear por scanner de secretos incompleto. | Secret scanner enterprise queda fuera; warnings no bloquean si exit code es 0. |
