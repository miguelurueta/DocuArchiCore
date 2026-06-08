# SCRUM-260 - Implementacion Tecnica Workspace Guard

## Resumen Ejecutivo

SCRUM-260 implementa el comando base:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

El objetivo tecnico es crear un guard local, verificable y no integrado aun como bloqueo obligatorio, capaz de detectar regresiones arquitectonicas multi-repo antes de que lleguen a `orchestrate:publish`, CI o Codespaces.

Este cambio corresponde al Prompt 2A. No implementa todavia Prompt 2B, 2C, 2D ni Prompt 3.

## Problema Que Corrige

El ecosistema DocuArchi conserva arquitectura multi-repo. Antes de SCRUM-260 existian decisiones documentadas, pero no habia un comando ejecutable que:

- leyera el catalogo multi-repo versionado;
- validara dependencias reales contra dependencias permitidas;
- detectara `ProjectReference` indebidos;
- detectara `Compile Include`, `None Include`, `Content Include` y `Link` cruzados;
- detectara referencias backend hacia `DocuArchiCore.Web`;
- diferenciara deuda historica aceptada de deuda nueva;
- ofreciera salida JSON para tooling futuro;
- tuviera pruebas automatizadas del contrato.

El riesgo era que la deuda tecnica siguiera creciendo aunque el proyecto conservara multi-repo.

## Decision De Implementacion

Se implemento un guard PowerShell en el repo coordinador `DocuArchiCore`, expuesto por `package.json`, para que pueda ejecutarse igual desde Windows local, Codespaces o automatizaciones futuras.

La decision clave es:

```text
repo-catalog.json
    ↓
workspace-guard.ps1
    ↓
output humano / output JSON
```

El guard no reemplaza el catalogo. Lo consume.

## Artefactos Creados

| Artefacto | Tipo | Proposito |
|---|---|---|
| `Tools/jira-open/workspace-guard.ps1` | Script PowerShell | Implementa el guard base, reglas, baseline, output y runtime validation. |
| `Tools/jira-open/test-workspace-guard.ps1` | Script PowerShell de pruebas | Ejecuta pruebas focalizadas en workspaces temporales. |
| `openspec/context/workspace-guard-baseline.json` | Configuracion versionada | Define baseline formal de deuda historica aceptada. |
| `Docs/Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Rules.md` | Documentacion tecnica | Documenta reglas, severidad, baseline, comandos y limites. |
| `Docs/Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Implementation.md` | Documentacion tecnica | Documenta implementacion interna, flujo, decisiones, pruebas y artefactos. |

## Artefactos Modificados

| Artefacto | Cambio | Mejora | Riesgo Controlado |
|---|---|---|---|
| `Tools/jira-open/package.json` | Agrega `opsxj:workspace:guard` y `opsxj:test-workspace-guard`. | Expone comando oficial y runner de pruebas desde npm. | Evita comandos manuales no estandarizados. |
| `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md` | Agrega seccion SCRUM-260. | Conecta auditoria arquitectonica con guard implementado. | Evita que la exploracion quede desconectada del tooling. |
| `openspec/changes/scrum-260-implementacion-workspace-guard/proposal.md` | Refina alcance real del cambio. | Sustituye plantilla generica por propuesta de guard multi-repo. | Evita implementar una API o alcance equivocado. |
| `openspec/changes/scrum-260-implementacion-workspace-guard/design.md` | Define arquitectura del guard. | Documenta consumo de catalogo, baseline, reglas, output y limites. | Evita duplicar reglas fuera del catalogo. |
| `openspec/changes/scrum-260-implementacion-workspace-guard/tasks.md` | Marca tareas implementadas y validadas. | Deja trazabilidad de ejecucion. | Evita cierre incompleto del cambio. |
| `openspec/changes/scrum-260-implementacion-workspace-guard/sync.md` | Ajusta impacto por repo. | Declara satelites sin cambio de codigo. | Evita publicar cambios innecesarios en repos satelite. |
| `openspec/changes/scrum-260-implementacion-workspace-guard/specs/jira-scrum-260/spec.md` | Agrega requisitos testeables. | Cubre catalogo, baseline, reglas, JSON, ChangedOnly y no-regresion. | Evita criterios ambiguos. |

## Flujo Interno Del Guard

El script `Tools/jira-open/workspace-guard.ps1` ejecuta este flujo:

```text
1. Resolver RepoRoot
2. Leer openspec/context/repo-catalog.json
3. Leer openspec/context/workspace-guard-baseline.json
4. Calcular ChangedSet si aplica -ChangedOnly
5. Validar contrato del catalogo
6. Validar contrato del baseline
7. Validar repos requeridos
8. Cargar .csproj declarados por el catalogo
9. Aplicar reglas sobre ProjectReference e Includes
10. Validar .sln
11. Detectar copias Tools/jira-open en satelites
12. Detectar marcadores basicos de secretos
13. Marcar baseline hits
14. Calcular status PASS/WARN/FAIL
15. Emitir output humano o JSON
16. Retornar exit code segun modo y severidad
```

## Parametros Implementados

| Parametro | Valores | Comportamiento |
|---|---|---|
| `-Mode` | `advisory`, `strict` | `advisory` reporta sin bloquear; `strict` falla si hay errores nuevos no cubiertos por baseline. |
| `-Output` | `human`, `json` | `human` imprime reporte legible; `json` genera JSON limpio para tooling. |
| `-ChangedOnly` | switch | Evalua archivos cambiados contra `HEAD` local por repo materializado. |
| `-RepoRoot` | ruta opcional | Permite probar workspaces temporales sin depender del repo real. |

## Contrato De Exit Code

| Modo | Condicion | Exit code |
|---|---|---:|
| `advisory` | Sin errores fatales de PowerShell | `0` |
| `strict` | Sin violaciones `error` nuevas | `0` |
| `strict` | Una o mas violaciones `error` nuevas | `1` |
| `strict` | Solo warnings | `0` |

La salida `WARN` no bloquea en SCRUM-260. Esto es intencional porque el scanner enterprise y el baseline avanzado pertenecen a Prompt 2C.

## Catalogo Consumido

El guard consume:

```text
openspec/context/repo-catalog.json
```

Campos usados:

| Campo | Uso |
|---|---|
| `workspace.solutionRelativePath` | Ubicar la solucion principal. |
| `repos[].name` | Identificar repo canonico. |
| `repos[].relativePath` | Resolver ubicacion fisica esperada. |
| `repos[].projectFile` | Ubicar `.csproj` por repo. |
| `repos[].requiredForBackendBuild` | Validar ausencia de repos requeridos. |
| `repos[].optional` | Confirmar comportamiento de `DocuArchiCore.Web`. |
| `repos[].materializeOnlyOnExplicitImpact` | Confirmar que Web solo se materializa con impacto UI. |
| `allowedProjectReferences[]` | Validar referencias reales permitidas. |

## Baseline Implementado

Archivo:

```text
openspec/context/workspace-guard-baseline.json
```

Contenido inicial:

```json
{
  "schemaVersion": "1.0",
  "entries": []
}
```

El baseline existe desde el inicio aunque este vacio. Esto evita que cada implementacion futura invente su propio formato.

Campos validados por entrada:

| Campo | Validacion |
|---|---|
| `rule` | Requerido, no vacio. |
| `file` | Requerido, no vacio. |
| `reason` | Requerido, no vacio. |
| `owner` | Requerido, no vacio. |
| `acceptedUntil` | Requerido, formato `yyyy-MM-dd`. |
| `severity` | Requerido, uno de `error`, `warning`, `info`. |

En modo `strict`, una entrada vencida falla con regla `expired-baseline`.

## Reglas Implementadas En Codigo

| Regla | Implementacion | Resultado |
|---|---|---|
| `invalid-repo-catalog` | `Test-CatalogContract` | Error si el catalogo no cumple contrato minimo o rompe invariantes criticas. |
| `invalid-baseline` | `Test-BaselineContract` | Error si el baseline no cumple formato. |
| `expired-baseline` | `Test-BaselineContract` | Error en `strict` si `acceptedUntil` vencio. |
| `no-disallowed-project-reference` | `Test-CsprojRules` | Error si un `.csproj` referencia un repo no permitido. |
| `no-cross-repo-compile-include` | `Test-CsprojRules` | Error si `Compile Include` apunta a otro repo. |
| `no-cross-repo-none-include` | `Test-CsprojRules` | Error si `None Include` apunta a otro repo. |
| `no-cross-repo-content-include` | `Test-CsprojRules` | Error si `Content Include` apunta a otro repo. |
| `no-cross-repo-link` | `Test-CsprojRules` | Error si un item con origen cruzado usa `Link`. |
| `no-backend-reference-to-web` | `Test-CsprojRules` | Error si backend referencia `DocuArchiCore.Web`. |
| `no-missing-sln-project` | `Test-SolutionProjects` | Error si `.sln` apunta a proyecto inexistente. |
| `no-missing-required-repo` | `Test-RequiredRepos` | Error si falta repo requerido por build backend. |
| `no-satellite-tools-jira-open-copy` | `Test-SatelliteToolingCopies` | Warning si satelite contiene copia de tooling. |
| `no-obvious-secret-marker` | `Test-SecretMarkers` | Warning por marcadores basicos en archivos de configuracion/tooling. |
| `runtime-validation` | `catch` global | Error si falla carga o ejecucion del guard. |

## Implementacion De ChangedOnly

`-ChangedOnly` esta implementado para SCRUM-260 como modo local base.

El guard:

1. Recorre el repo coordinador.
2. Recorre cada repo materializado declarado en el catalogo.
3. Si el repo tiene `.git`, ejecuta:

```powershell
git diff --name-only HEAD
git ls-files --others --exclude-standard
```

4. Normaliza las rutas resultantes.
5. Evalua solo archivos cambiados o no versionados.

Detalle tecnico importante:

Git puede escribir advertencias LF/CRLF en `stderr`. Como PowerShell usa `$ErrorActionPreference = "Stop"`, esas advertencias podian interrumpir la deteccion de cambios. El guard cambia temporalmente `ErrorActionPreference` a `Continue` dentro de la funcion que llama Git y restaura el valor original en `finally`.

Esto evita falsos negativos en `ChangedOnly`.

## Parsing De Proyectos

Los `.csproj` se parsean con XML de PowerShell:

```powershell
[xml](Get-Content -LiteralPath $projectPath -Raw)
```

La busqueda de linea se hace por texto con `Get-LineNumber`. Se preserva linea cuando es razonablemente posible. Se corrigio el caso de archivos de una sola linea forzando:

```powershell
$lines = @(Get-Content -LiteralPath $Path)
```

Sin esto, PowerShell podia tratar el contenido como caracteres y romper la deteccion.

## Parsing De Solucion

La solucion se lee como texto y se buscan entradas:

```text
Project(...) = "...", "...\.csproj"
```

Cada ruta de proyecto se resuelve relativa a la solucion. Si el archivo no existe, el guard emite:

```text
no-missing-sln-project
```

## Output Humano

Ejemplo:

```text
FAIL workspace:guard

Mode: strict
ChangedOnly: True
Violations: 1
BaselineHits: 0

Rule:
no-cross-repo-compile-include
Severity:
error
File:
../MiApp.Repository/MiApp.Repository.csproj
Line:
25
Problem:
MiApp.Repository includes file from MiApp.Services.
Expected:
Move the file to the owning repo or an approved shared project.
Baseline:
False
```

## Output JSON

Contrato:

```json
{
  "status": "PASS",
  "mode": "strict",
  "changedOnly": false,
  "summary": {
    "violations": 0,
    "baselineHits": 0,
    "warnings": 0
  },
  "violations": []
}
```

`-Output json` no escribe logs humanos. Esta propiedad es necesaria para que Prompt 3 pueda integrar el guard en `orchestrate:publish` sin parseos fragiles.

## Pruebas Implementadas

Archivo:

```text
Tools/jira-open/test-workspace-guard.ps1
```

Estrategia:

- crea workspaces temporales en `%TEMP%`;
- genera catalogo minimo valido;
- genera baseline minimo valido;
- genera repos hermanos temporales;
- ejecuta `workspace-guard.ps1` en proceso PowerShell hijo;
- valida exit code y JSON;
- elimina el workspace temporal al finalizar cada caso.

Casos cubiertos:

| Caso | Que valida |
|---|---|
| Catalogo y baseline validos | JSON limpio, status `PASS`, exit code `0`. |
| Catalogo inexistente | `runtime-validation`, exit code distinto de `0`. |
| Baseline vencido e invalido | `expired-baseline` e `invalid-baseline`. |
| Includes cruzados | `Compile`, `None`, `Content` y `Link`. |
| ProjectReference prohibido | `no-disallowed-project-reference`. |
| Backend hacia Web | `no-backend-reference-to-web`. |
| Repo requerido ausente | `no-missing-required-repo`. |
| Proyecto faltante en `.sln` | `no-missing-sln-project`. |
| ChangedOnly multi-repo local | Detecta cambio en repo hermano contra `HEAD`. |

## Validaciones Ejecutadas

| Comando | Resultado |
|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory` | `WARN`, exit code `0`. |
| `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json` | `WARN`, exit code `0`, JSON limpio. |
| `npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly` | `PASS`, exit code `0`. |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-guard` | `PASS`. |
| `openspec.cmd validate scrum-260-implementacion-workspace-guard --strict` | Cambio valido. |

Nota: `openspec.cmd validate` mostro errores de telemetria PostHog por red bloqueada despues de validar. No invalida el cambio porque la salida principal fue:

```text
Change 'scrum-260-implementacion-workspace-guard' is valid
```

## Hallazgos Del Workspace Actual

El guard base reporta warnings historicos, no bloqueantes:

| Tipo | Cantidad observada | Motivo |
|---|---:|---|
| `no-satellite-tools-jira-open-copy` | 5 | Existen copias de `Tools/jira-open` en repos satelite. |
| `no-obvious-secret-marker` | 14 | Hay marcadores basicos en archivos de configuracion/tooling. |

Estos warnings no fallan `strict` porque SCRUM-260 no es el enforcement enterprise. La limpieza o baseline avanzado pertenece a prompts posteriores.

## No Regresion

Confirmado:

| Area | Resultado |
|---|---|
| `orchestrate:new` | No modificado. |
| `orchestrate:publish` | No modificado. |
| `orchestrate:archive` | No modificado. |
| `.sln` productiva | No modificada. |
| `.csproj` productivos | No modificados. |
| CI/Codespaces | No se activa enforcement obligatorio. |
| Build .NET | No aplica; el cambio toca tooling PowerShell, OpenSpec, baseline y documentacion. |

## Limites Del Cambio

| Tema | Estado En SCRUM-260 | Siguiente Prompt |
|---|---|---|
| `ChangedOnly` con merge-base | No implementado. Usa `HEAD` local por repo. | Prompt 2B. |
| Secret scanner enterprise | No implementado. Solo marcadores basicos warning. | Prompt 2C. |
| Enforcement CI/Codespaces | No implementado. | Prompt 2D. |
| Bloqueo en `orchestrate:publish` | No implementado. | Prompt 3. |
| Baseline avanzado | No implementado. Contrato base formal. | Prompt 2C / Prompt 3. |

## Criterios De Aceptacion Cumplidos

| Criterio | Estado |
|---|---|
| Comando `opsxj:workspace:guard` existe. | Cumplido. |
| Consume `repo-catalog.json`. | Cumplido. |
| Baseline formal existe. | Cumplido. |
| Soporta `advisory` y `strict`. | Cumplido. |
| Soporta `-Output json`. | Cumplido. |
| Soporta `-ChangedOnly` local. | Cumplido. |
| Detecta referencias no permitidas. | Cumplido. |
| Detecta includes cruzados. | Cumplido. |
| Detecta backend hacia Web. | Cumplido. |
| Tiene pruebas focalizadas. | Cumplido. |
| OpenSpec valida en strict. | Cumplido. |
| No altera flujo de orquestacion. | Cumplido. |

## Recomendacion Operativa

Para uso actual:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

Antes de publicar cambios de tooling o arquitectura:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Para integracion futura:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json
```

No se recomienda bloquear PRs todavia con el modo full hasta cerrar la estrategia de baseline avanzado, secret scanner enterprise y enforcement CI/Codespaces.
