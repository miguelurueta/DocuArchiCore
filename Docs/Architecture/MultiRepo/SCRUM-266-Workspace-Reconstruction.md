# SCRUM-266 - Workspace Reconstruction

## Objetivo

SCRUM-266 agrega el comando oficial de reconstruccion operativa del workspace backend multi-repo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct
```

El comando empaqueta el flujo correcto para un equipo nuevo o un workspace local inconsistente, partiendo del repo coordinador `DocuArchiCore` y consumiendo `openspec/context/repo-catalog.json` como fuente de verdad.

## Cambio Implementado

| Artefacto | Tipo | Cambio | Mejora | Correccion |
|---|---|---|---|---|
| `Tools/jira-open/workspace-reconstruct.ps1` | CLI PowerShell | Nuevo orquestador de reconstruccion | Unifica bootstrap, hygiene, guard, doctor, build y API validation | Evita depender de conocimiento tribal para reconstruir el workspace |
| `Tools/jira-open/test-workspace-reconstruct.ps1` | Pruebas | Nueva suite focal | Valida defaults seguros, reportes y casos de error sin clonar GitHub real | Previene regresiones en `SyncMode`, API validation y `DocuArchiCore.Web` opcional |
| `Tools/jira-open/package.json` | Tooling npm | Agrega `opsxj:workspace:reconstruct` y `opsxj:test-workspace-reconstruct` | Expone el comando por la superficie oficial `npm.cmd --prefix` | Evita invocar scripts manualmente |
| `Tools/jira-open/README.md` | Manual operativo | Agrega comandos y guia rapida | Mejora onboarding para desarrolladores/testers | Aclara diferencia entre bootstrap y reconstruct |
| `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md` | Arquitectura | Registra SCRUM-266 como cierre operativo de reconstruccion | Mantiene trazabilidad de la estrategia multi-repo | Documenta limites y deuda visible |
| `openspec/changes/scrum-266-reconstruir-workspace-completo/*` | OpenSpec | Refinamiento de proposal/design/tasks/spec/sync | Evita que el SCRUM se implemente como API de negocio | Corrige plantilla generica de Controllers/Services/Repositories |

## Comando Principal

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct
```

Parametros soportados:

| Parametro | Uso |
|---|---|
| `-WorkspaceRoot` | Ruta raiz donde viven los repos hermanos. |
| `-DryRun` | Planea y diagnostica sin clonar, compilar ni validar API. |
| `-Materialization required\|on_demand` | Define si materializa solo requeridos o tambien opcionales solicitados. |
| `-IncludeOptionalRepos` | Lista de repos opcionales a materializar cuando se usa `on_demand`. |
| `-SkipRestore` | Evita restore delegado a `workspace:bootstrap`. |
| `-SkipBuild` | Evita `dotnet build` posterior al bootstrap. |
| `-SkipApiValidation` | Evita `api:run -ValidateOnly -NoBrowser`. |
| `-NonInteractive` | Falla en mismatch de remote en vez de pedir intervencion. |
| `-SyncMode none\|fetch\|pull` | Controla sincronizacion Git explicita. Default: `none`. |
| `-Output json` | Salida machine-readable para tooling/CI. |

## Flujo Para Equipo Nuevo

Desde una maquina limpia:

```powershell
cd D:\imagenesda\GestorDocumental

git clone https://github.com/miguelurueta/DocuArchiCore.git DocuArchiCore\DocuArchiCore

cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore

npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore -SyncMode none
```

Para solo revisar el plan sin tocar repos:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -DryRun -Output json
```

## Diferencia Entre Bootstrap Y Reconstruct

| Comando | Responsabilidad |
|---|---|
| `workspace:bootstrap` | Materializa repos requeridos desde `repo-catalog.json` y ejecuta restore si aplica. |
| `workspace:hygiene` | Audita clones/worktrees ambiguos sin borrar nada. |
| `workspace:guard` | Evalua reglas arquitectonicas en modo advisory o strict. |
| `workspace:doctor` | Diagnostica estado del workspace materializado. |
| `api:run` | Arranca/valida `DocuArchi.Api` y Swagger. |
| `workspace:reconstruct` | Orquesta los comandos anteriores en el orden seguro y genera un reporte unico. |

`workspace:reconstruct` no reemplaza los comandos existentes. Es una capa de experiencia operativa para no depender de memoria humana.

## Orden Interno

```text
workspace:reconstruct
  -> cargar repo-catalog.json
  -> validar WorkspaceRoot
  -> sync Git seguro si se solicito explicitamente
  -> workspace:hygiene advisory
  -> workspace:bootstrap
  -> workspace:guard advisory
  -> workspace:doctor
  -> dotnet build --no-restore si aplica
  -> api:run -ValidateOnly -NoBrowser si aplica
  -> workspace-reconstruction-report.json
```

En `-DryRun`:

- no se ejecuta `doctor`;
- no se ejecuta build;
- no se ejecuta API validation;
- los hallazgos de bootstrap se reportan como warning porque no se modifica el workspace.

## Defaults Seguros

| Regla | Comportamiento |
|---|---|
| `SyncMode` | Default `none`; no ejecuta `git pull` automaticamente. |
| Repos dirty | No reciben pull ni checkout; se reportan como warning. |
| Remote mismatch | En `-NonInteractive` falla antes de bootstrap. |
| `DocuArchiCore.Web` | No se materializa por defecto. |
| Secrets en remotes | Se sanitizan antes de imprimir. |
| Clones historicos | Se reportan mediante hygiene; no se eliminan. |

## Reporte

El comando genera:

```text
Tools/jira-open/.opsxj/reports/workspace-reconstruction-report.json
```

Campos principales:

| Campo | Descripcion |
|---|---|
| `status` | `PASS`, `WARN` o `FAIL`. |
| `workspaceMode` | `FULL`, `PARTIAL`, `CATALOG_ONLY` o `UNKNOWN`. |
| `syncMode` | Modo Git solicitado. |
| `reposCloned` | Repos materializados por bootstrap. |
| `reposExisting` | Repos ya presentes. |
| `reposDirty` | Repos con cambios locales. |
| `reposFailed` | Repos con error de materializacion. |
| `hygiene` | Resultado de `workspace:hygiene`. |
| `bootstrap` | Resultado de `workspace:bootstrap`. |
| `guard` | Resultado de `workspace:guard advisory`. |
| `doctor` | Resultado de `workspace:doctor`. |
| `build` | Resultado de build o skip. |
| `apiValidation` | Resultado de `api:run` o skip. |
| `warnings` / `errors` | Diagnosticos accionables. |

## Casos De Uso

### Onboarding Local Windows

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -WorkspaceRoot D:\imagenesda\GestorDocumental\DocuArchiCore
```

### Ver Plan Sin Cambios

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -DryRun -Output json
```

### Sincronizar Solo Fetch

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -SyncMode fetch
```

### Pull Explicito

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -SyncMode pull
```

`pull` solo se ejecuta si el repo esta limpio y el remote coincide con el catalogo.

### Omitir Validacion API

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -SkipApiValidation
```

## Codespaces

En Codespaces el comando debe usarse con el mismo principio:

- clonar `DocuArchiCore`;
- ejecutar `workspace:reconstruct`;
- revisar el reporte;
- abrir puertos/API mediante `api:run` cuando aplique.

Si el entorno no tiene permisos para clonar o restaurar dependencias, el reporte debe indicar el paso fallido sin ocultar el diagnostico.

## Troubleshooting

| Sintoma | Causa probable | Accion |
|---|---|---|
| `remote_mismatch` | La carpeta existe pero apunta a otro origin. | Revisar si es clon historico; en `-NonInteractive` falla por seguridad. |
| `dirty_repo` | Hay cambios locales. | Commit/stash/manual review antes de `SyncMode pull`. |
| `bootstrap_dry_run_findings` | Dry-run encontro carpetas no Git o repos faltantes. | Revisar `workspace-bootstrap-report.json`; no se modifico nada. |
| `hygiene_warning` | Hay clones/worktrees ambiguos. | Revisar `workspace-hygiene-report.json`. |
| `api_validation_failed` | `api:run` no pudo validar Swagger. | Revisar `api-run-report.json`; normalmente es configuracion, SDK, DB o runtime API. |
| `doctor_failed` | Workspace no cumple diagnostico minimo. | Revisar `workspace-doctor-report.json`. |

## Validaciones

Validaciones esperadas del SCRUM:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-reconstruct
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -DryRun -Output json
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -ChangedOnly
openspec.cmd validate scrum-266-reconstruir-workspace-completo --strict
```

## Riesgos Residuales

| Riesgo | Estado |
|---|---|
| Workspace local actual contiene clones historicos y carpetas no Git. | Reportado como warning/dry-run finding; no se borra automaticamente. |
| Build/API real depende de SDK .NET 10, secretos y MySQL local. | El comando lo reporta; no corrige configuracion sensible. |
| CI obligatorio no queda activado aqui. | Pertenece a Prompt 2D/gates CI. |
