# Manual de Usuario Opsxj

## Proposito

`opsxj` es el conjunto de comandos usados para coordinar tickets Jira, cambios OpenSpec, Pull Requests de GitHub y operacion multi-repo del workspace DocuArchiCore.

Este manual es la entrada principal para uso diario. Los documentos tecnicos originales siguen existiendo como referencia detallada.

## Ubicacion y forma de ejecucion

Ejecutar los comandos desde la raiz de `DocuArchiCore`:

```powershell
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
```

Formato estandar:

```powershell
npm.cmd --prefix Tools/jira-open run <comando> -- <parametros>
```

Ejemplo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

## Prerrequisitos

- `git` disponible en PATH.
- `node` y `npm` disponibles en PATH.
- SDK `.NET` requerido por la solucion.
- `openspec.cmd` disponible en PATH para flujos OpenSpec.
- Credenciales Jira y GitHub configuradas.
- Repositorios ubicados bajo el workspace multi-repo esperado.

Configuracion local relacionada:

- `Tools/jira-open/.jira-open.env`: credenciales Jira/GitHub y variables de impacto.
- `.env.local.template`: plantilla de variables locales del backend.
- `appsettings.Development.example.json`: ejemplo de configuracion local ASP.NET.
- `appsettings.Local.example.json`: ejemplo de configuracion local adicional.

No versionar secretos reales.

## Reconstruir workspace desde cero

Desde `D:\imagenesda\GestorDocumental`:

```powershell
git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore -SyncMode none
```

`workspace:reconstruct`:

- carga `openspec/context/repo-catalog.json`;
- audita higiene del workspace;
- clona repos requeridos si faltan;
- ejecuta `dotnet restore` si aplica;
- ejecuta `workspace:guard` en modo advisory;
- ejecuta `workspace:doctor`;
- puede ejecutar `dotnet build --no-restore`;
- puede validar la API con `api:run -ValidateOnly -NoBrowser`.

No ejecuta `npm install` ni `npm ci` para paquetes Node. Si algun paquete Node lo requiere, instalarlo aparte en su carpeta.

## Comandos de workspace

Preparar repos requeridos y restaurar dependencias .NET:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
```

Diagnosticar estado del workspace:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Reconstruir workspace completo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct
```

Auditar reglas arquitectonicas:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
```

Auditar clones o worktrees ambiguos sin borrar nada:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene
```

Validar API y Swagger:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -NoBrowser
```

## Parametros frecuentes

| Parametro | Uso |
|---|---|
| `-WorkspaceRoot <path>` | Define la raiz fisica del workspace multi-repo. |
| `-DryRun` | Simula sin modificar repos. |
| `-Output json` | Devuelve salida estructurada. |
| `-SkipRestore` | Omite `dotnet restore`. |
| `-SkipBuild` | Omite build posterior. |
| `-SkipApiValidation` | Omite validacion de API. |
| `-SyncMode none` | No hace `git fetch` ni `git pull`. Default seguro. |
| `-SyncMode fetch` | Ejecuta fetch explicito. |
| `-SyncMode pull` | Ejecuta pull explicito si el repo esta limpio. |
| `-NonInteractive` | Bloquea prompts interactivos y exige credenciales/configuracion previa. |

## Flujo Jira/OpenSpec repo unico

Crear cambio desde ticket Jira:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:new -- SCRUM-123
```

Trabajar codigo y documentacion.

Archivar despues de merge:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:archive -- SCRUM-123 -NonInteractive
```

## Flujo Jira/OpenSpec multi-repo

Crear flujo orquestado desde `DocuArchiCore`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-123 -NonInteractive
```

Implementar cambios en los repos impactados.

Publicar PRs satelite con diff real:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-123 -NonInteractive
```

Archivar despues de merge de PRs impactados:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-123 -NonInteractive
```

### Reconciliacion local al finalizar archive

Cuando el archive ya esta confirmado en la rama remota, el flujo limpia el worktree dedicado de `.tmp/opsxj-archive/`, elimina exclusivamente su metadata coincidente y deja el checkout coordinador en la rama base actualizada, normalmente `main`. Esto evita que OpenSpec local siga mostrando el cambio archivado como activo.

La misma regla se ejecuta con `-Resume`, incluso si el archive se completo antes de actualizar esta herramienta:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-123 -NonInteractive -Resume
```

Si hay cambios locales efectivos en el worktree dedicado o en el checkout coordinador, o si `main` divergio de `origin/main`, el archive remoto y Jira se conservan como completados. La salida reporta `Archive local reconciliation: pending` con el motivo y no descarta cambios ni fuerza referencias. Resolver la condicion y repetir `-Resume` completa la normalizacion.

## Gate obligatorio antes de publish/archive

Antes de publicar o archivar:

- `tasks.md` no debe tener items pendientes `- [ ]`.
- `proposal.md`, `design.md`, `specs/*/spec.md`, `tasks.md` y `sync.md` deben estar revisados.
- La revision OpenSpec debe confirmarse mediante variables de entorno cuando el flujo lo exige.

Ejemplo PowerShell:

```powershell
$env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED="1"
$env:OPSXJ_OPENSPEC_REVIEWED_BY="Codex"
```

## Clasificacion de impacto

La matriz `sync.md` distingue:

- `implementation_required`: requiere branch, commit, PR y merge.
- `traceability_only`: queda trazado, pero no abre PR si no hay diff funcional.
- `no_code_change`: queda explicitamente fuera del cambio.

Plantilla:

```text
openspec/context/REPO_IMPACT_TEMPLATE.md
```

## Reportes

Los comandos de workspace generan reportes en:

```text
Tools/jira-open/.opsxj/reports/
```

Reportes frecuentes:

- `workspace-bootstrap-report.json`
- `workspace-doctor-report.json`
- `workspace-hygiene-report.json`
- `workspace-reconstruction-report.json`
- `api-run-report.json`

## Troubleshooting rapido

| Error o hallazgo | Accion |
|---|---|
| `missing_required_repo` | Ejecutar `opsxj:workspace:bootstrap` o `workspace:reconstruct`. |
| `dirty_repo` | Revisar, commitear o guardar cambios antes de sincronizar. |
| `remote_mismatch` | Verificar `origin` contra `repo-catalog.json`. |
| `restore_failed` | Revisar SDK .NET, NuGet, solucion y conectividad. |
| `build_failed` | Revisar errores de compilacion despues del restore. |
| `api_validation_failed` | Revisar `api-run-report.json`, configuracion, DB y runtime API. |
| Jira no cambia estado | Validar credenciales, transiciones disponibles y estado actual del ticket. |
| PR no se crea | Validar `GITHUB_TOKEN`, remoto GitHub y branch del cambio. |

## Pruebas de tooling

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-jira
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-doctor
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct
npm.cmd --prefix Tools/jira-open run opsxj:test-api-run
```

## Documentos relacionados

- [Guia Opsxj Multi-Repo](../Guia_Opsxj_MultiRepo.md)
- [Codex Agent Strategy](../Codex-Agent-Strategy.md)
- [OpenSpec Contexto Operativo](../OpenSpec_Contexto_Operativo.md)
- [Tools/jira-open README](../../Tools/jira-open/README.md)
- [Workspace Reconstruction](../Architecture/MultiRepo/SCRUM-266-Workspace-Reconstruction.md)
- [Workspace Bootstrap & Doctor - Guia de Usuario](../Architecture/MultiRepo/Workspace-Bootstrap-Doctor-User-Guide.md)
- [Workspace Bootstrap & Doctor - Runbook](../Architecture/MultiRepo/Workspace-Bootstrap-Doctor-Runbook.md)
- [Api Run Lifecycle](../Architecture/MultiRepo/SCRUM-263-ApiRun-Lifecycle.md)
- [Workspace Guard](../Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Implementation.md)
- [Workspace Hygiene](../Architecture/MultiRepo/SCRUM-265-Workspace-Hygiene.md)

