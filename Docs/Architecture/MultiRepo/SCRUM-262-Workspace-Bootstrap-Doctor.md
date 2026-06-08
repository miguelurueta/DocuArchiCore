# SCRUM-262 - Workspace Bootstrap & Doctor

## Resumen

SCRUM-262 implementa los dos comandos base para reconstruir y diagnosticar el workspace backend multi-repo sin depender de conocimiento tribal:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Ambos comandos consumen `openspec/context/repo-catalog.json` como fuente de verdad. No duplican listas de repos, rutas ni reglas de dependencias.

## Artefactos Creados O Modificados

| Artefacto | Tipo | Cambio | Mejora / Correccion |
|---|---|---|---|
| `Tools/jira-open/workspace-bootstrap.ps1` | Script | Nuevo comando de materializacion de repos requeridos. | Permite reconstruir el layout multi-repo desde catalogo sin pisar cambios locales. |
| `Tools/jira-open/workspace-doctor.ps1` | Script | Nuevo comando de diagnostico no mutante. | Explica si el workspace esta `FULL`, `PARTIAL` o `CATALOG_ONLY` y reporta problemas antes del build. |
| `Tools/jira-open/package.json` | Tooling | Agrega scripts npm de bootstrap, doctor y pruebas. | Los comandos quedan disponibles por el flujo oficial `npm.cmd --prefix Tools/jira-open run ...`. |
| `Tools/jira-open/test-workspace-bootstrap.ps1` | Pruebas | Pruebas con repos temporales y bare remotes locales. | Valida clonacion sin usar GitHub real, Web opcional, carpetas no Git, remote mismatch y dirty repos. |
| `Tools/jira-open/test-workspace-doctor.ps1` | Pruebas | Pruebas con fixtures controlados. | Valida workspace modes, Web opcional, referencias prohibidas, secretos dummy y Swagger liviano. |
| `Tools/jira-open/.opsxj/reports/workspace-bootstrap-report.json` | Runtime | Reporte generado por bootstrap. | Evidencia auditable de repos existentes, clonados, omitidos, warnings y errores. |
| `Tools/jira-open/.opsxj/reports/workspace-doctor-report.json` | Runtime | Reporte generado por doctor. | Evidencia auditable del estado del workspace y resumen del guard. |
| `Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-User-Guide.md` | Manual | Guia de uso diario. | Desarrolladores, testers y responsables IIS pueden operar sin leer codigo. |
| `Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-Runbook.md` | Runbook | Guia de diagnostico no destructivo. | Define pasos seguros para errores frecuentes. |

## Arquitectura Interna

### Fuente De Verdad

Los comandos leen:

```text
openspec/context/repo-catalog.json
```

Campos usados:

| Campo | Uso |
|---|---|
| `workspace.solutionRelativePath` | Ubica la solucion principal para restore/diagnostico. |
| `repos[].name` | Identificador canonico del repo. |
| `repos[].relativePath` | Ruta relativa desde `DocuArchiCore`. |
| `repos[].remoteUrl` | Origin esperado. |
| `repos[].projectFile` | Proyecto esperado en el repo. |
| `repos[].requiredForBackendBuild` | Decide si el repo es requerido para backend. |
| `repos[].optional` | Decide si se puede omitir por defecto. |
| `repos[].materializeOnlyOnExplicitImpact` | Evita materializar UI legacy sin impacto explicito. |
| `allowedProjectReferences` | Matriz permitida para validar dependencias reales. |

`DocuArchiCore.Web` se mantiene opcional:

```json
{
  "requiredForBackendBuild": false,
  "optional": true,
  "materializeOnlyOnExplicitImpact": true
}
```

## `workspace-bootstrap.ps1`

### Responsabilidad

Preparar fisicamente el workspace desde el catalogo.

No es un sincronizador completo. No hace pull avanzado, no cambia ramas y no corrige remotos. Ese alcance queda para prompts posteriores.

### Parametros

| Parametro | Uso |
|---|---|
| `-RepoRoot` | Ruta del repo coordinador `DocuArchiCore`. Por defecto se calcula desde `Tools/jira-open`. |
| `-WorkspaceRoot` | Carpeta padre que contiene los repos hermanos. Por defecto `..` desde `RepoRoot`. |
| `-Materialization required|on_demand` | `required` clona solo repos requeridos. `on_demand` permite opcionales solicitados. |
| `-IncludeOptionalRepos` | Lista de repos opcionales a incluir explicitamente. |
| `-DryRun` | Genera plan sin clonar. |
| `-SkipRestore` | Omite `dotnet restore`. |
| `-Output human|json` | Salida humana o JSON estable. |

### Flujo

1. Resolver `RepoRoot` y `WorkspaceRoot`.
2. Leer `repo-catalog.json`.
3. Validar Git, dotnet, Node y npm.
4. Resolver rutas absolutas de cada repo.
5. Validar que cada ruta queda dentro de `WorkspaceRoot`.
6. Omitir repos opcionales por defecto.
7. Si el target existe y no es Git, reportar error y no sobrescribir.
8. Si el repo existe con origin distinto, reportar warning y no modificar remote.
9. Si el repo existe con cambios locales, reportar warning y no hacer pull/checkout.
10. Si el repo requerido falta, clonar usando `remoteUrl`.
11. Ejecutar `dotnet restore` solo si no se omite, no es dry-run, el workspace queda `FULL` y no hay errores.
12. Escribir reporte JSON.

### Estados Por Repo

| Estado | Significado |
|---|---|
| `planned` | Se clonaria en `-DryRun`. |
| `cloned` | Repo clonado. |
| `existing` | Repo presente y limpio. |
| `dirty` | Repo con cambios locales; no se toca. |
| `warning` | Repo presente con advertencia, por ejemplo remote mismatch. |
| `skipped` | Repo opcional no solicitado. |
| `failed` | Error controlado para ese repo. |

## `workspace-doctor.ps1`

### Responsabilidad

Diagnosticar el workspace sin modificar nada.

Doctor no clona, no hace pull, no cambia ramas, no borra carpetas y no imprime secretos.

### Parametros

| Parametro | Uso |
|---|---|
| `-RepoRoot` | Repo coordinador. |
| `-WorkspaceRoot` | Carpeta padre del workspace. |
| `-Mode local|ci` | `local` permite warnings; `ci` falla si faltan repos requeridos. |
| `-ValidateSwagger` | Validacion liviana de presencia de API y `launchSettings.json`; no arranca la API. |
| `-SkipGuard` | Omite invocacion advisory del guard, usado en pruebas. |
| `-Output human|json` | Salida humana o JSON estable. |

### Flujo

1. Validar prerequisitos Git, dotnet, Node y npm.
2. Leer y validar `repo-catalog.json`.
3. Detectar `workspaceMode`.
4. Validar presencia de repos requeridos.
5. Validar existencia de `.csproj` por repo presente.
6. Validar `DocuArchiCore.sln`.
7. Revisar SDK con `dotnet --list-sdks` y advertir si no aparece .NET 10.
8. Leer `ProjectReference` de `.csproj` presentes.
9. Comparar referencias contra `allowedProjectReferences`.
10. Bloquear referencia backend hacia `DocuArchiCore.Web`.
11. Detectar clones ambiguos basicos como `*.scrum*`, `*.clean*`, `*.local*`.
12. Detectar marcadores basicos de secretos sin imprimir valores.
13. Ejecutar `workspace-guard.ps1 -Mode advisory -Output json` y agregar resumen al reporte.
14. Si `-ValidateSwagger`, validar solo configuracion basica de `DocuArchi.Api`; no iniciar proceso.
15. Escribir reporte JSON.

## Workspace Modes

| Modo | Definicion | Implicacion |
|---|---|---|
| `FULL` | Todos los repos requeridos existen. | Se puede diagnosticar grafo completo. |
| `PARTIAL` | Faltan algunos repos requeridos. | Local informa warning; CI puede fallar. |
| `CATALOG_ONLY` | Solo existe catalogo/coordinador sin satelites requeridos. | Permite plan de bootstrap, no build completo. |

## Reportes

Los reportes se generan en:

```text
Tools/jira-open/.opsxj/reports/
```

Archivos:

```text
workspace-bootstrap-report.json
workspace-doctor-report.json
```

Campos principales:

| Campo | Descripcion |
|---|---|
| `status` | `PASS`, `WARN` o `FAIL`. |
| `workspaceMode` | `FULL`, `PARTIAL`, `CATALOG_ONLY` o `UNKNOWN`. |
| `catalogVersion` | Version del catalogo. |
| `repos` | Estado por repo. |
| `warnings` | Hallazgos no bloqueantes. |
| `errors` | Hallazgos bloqueantes. |
| `guard` | Resumen de `workspace:guard` en doctor. |
| `swagger` | Resultado de validacion liviana si aplica. |

## Exit Codes

| Comando | Estado | Exit code |
|---|---|---|
| Bootstrap | `PASS` o `WARN` | `0` |
| Bootstrap | `FAIL` | `1` |
| Doctor local | `PASS` o `WARN` | `0` |
| Doctor local | `FAIL` | `1` |
| Doctor CI | `PASS` o `WARN` sin repos requeridos faltantes | `0` |
| Doctor CI | `FAIL` o repos requeridos faltantes | `1` |

## Limites Del Ticket

SCRUM-262 no implementa:

- `opsxj:api:run` completo.
- Secret scanner enterprise con baseline avanzado.
- Enforcement CI/Codespaces.
- Limpieza o eliminacion automatica de clones historicos.
- `workspace:sync`.
- Pull/fetch avanzado.

## Riesgos Residuales

| Riesgo | Estado |
|---|---|
| GitHub remoto inaccesible durante bootstrap real | Se reporta `clone_failed`; no hay retry avanzado. |
| Repos presentes en branch incorrecto | Queda fuera de alcance; debe tratarse en `workspace:sync` o Prompt 9. |
| Secret scanner basico produce falsos positivos | Intencional en este ticket; scanner enterprise queda para Prompt 7/2C. |
| Swagger real no se valida si API no esta corriendo | Intencional; `api:run` debe cubrir lifecycle de proceso. |

## Validaciones Ejecutables

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-doctor
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci
```

