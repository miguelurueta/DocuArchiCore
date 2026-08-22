## Why

Los siete proyectos backend se restauran con el SDK fijado en `global.json`, pero hoy no existe `NuGet.config` versionado ni archivos `packages.lock.json`. Por tanto, un mismo manifiesto Git puede resolver distintas versiones transitivas según la fuente disponible y el momento de la restauración.

## What Changes

- Versionar `NuGet.config` con la fuente pública autorizada y política de mapeo explícita.
- Versionar lock files únicamente para los proyectos con dependencias de paquete: `DocuArchiCore`, `TramiteDiasVencimiento.Tests`, `DocuArchi.Api`, `MiApp.Services` y `MiApp.Repository`.
- Activar la creación y el uso de lock files mediante una política MSBuild versionada en cada repositorio afectado.
- Hacer que el perfil canónico, el preflight local y el workflow reutilizable de CI usen `dotnet restore ... --locked-mode --configfile NuGet.config`.
- Informar la identidad SHA-256 de los lock files en el reporte de validación y documentar la actualización intencional de dependencias.

## Capabilities

### New Capabilities
- jira-scrum-388: Restore NuGet reproducible y bloqueado por unidad de integración multi-repo.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-388
- OpenSpec change path: openspec/changes/scrum-388-lock-files-nuget/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Canonical local validation profile: Docs/Architecture/MultiRepo/Prompts/Implementacion-Integracion-MultiRepo/PROMPT-13-validacion-local-canonica-unidad-integracion.md
- Remote CI attestation profile: Docs/Architecture/MultiRepo/Prompts/Implementacion-Integracion-MultiRepo/PROMPT-14-plan-ci-atestacion-remota-unidad-validacion.md
