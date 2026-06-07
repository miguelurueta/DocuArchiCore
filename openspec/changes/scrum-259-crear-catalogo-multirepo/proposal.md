## Why

El ecosistema DocuArchi conserva una arquitectura multi-repo, pero el conocimiento real del workspace backend esta distribuido entre scripts, documentacion, `.sln`, `.csproj`, reglas hardcoded de `opsxj`, configuracion local y conocimiento manual del equipo. Esa dispersion hace que un clon nuevo no sea reproducible, que `DocuArchiCore.Web` pueda materializarse sin necesidad, que CI/Codespaces no tengan una fuente comun y que nuevas reglas de dependencias se dupliquen en varios puntos.

SCRUM-259 introduce una fuente de verdad versionada y pasiva para describir el workspace backend multi-repo sin cambiar todavia el comportamiento runtime de `opsxj`.

## What Changes

- Crear `openspec/context/repo-catalog.json` como catalogo versionado del workspace backend.
- Declarar repos backend principales, roles, rutas relativas esperadas, remotos, proyectos, ramas base, comandos de validacion y banderas de materializacion.
- Declarar `DocuArchiCore.Web` como opcional, no requerido para build backend y materializable solo con impacto UI explicito.
- Declarar `allowedProjectReferences` como contrato inicial de dependencias permitidas entre repos/proyectos.
- Agregar validacion pasiva del catalogo con PowerShell.
- Agregar script npm de validacion si encaja con el patron `Tools/jira-open/package.json`.
- Mantener intacto el runtime actual de `Tools/jira-open/opsxj.ps1`: no se reemplaza la deteccion de repos, no se modifica bootstrap, no se cambia CI productivo y no se alteran referencias de proyectos.

## Out Of Scope

- Migrar a mono-repo.
- Reestructurar carpetas fisicas del workspace.
- Modificar `DocuArchiCore.sln` o referencias `.csproj`.
- Cambiar deteccion de impacto en `opsxj`.
- Cambiar clonacion/materializacion de repos.
- Implementar `workspace:guard` completo.
- Implementar bootstrap/doctor desde catalogo.
- Forzar CI productivo con este catalogo.

## Capabilities

### New Capabilities

- `jira-scrum-259`: Catalogo multi-repo versionado y validacion pasiva para el workspace backend DocuArchi.

### Modified Capabilities

- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-259
- OpenSpec change path: `openspec/changes/scrum-259-crear-catalogo-multirepo/`
- Catalog target: `openspec/context/repo-catalog.json`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Architecture audit reference: `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`

