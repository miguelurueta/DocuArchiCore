## Context

- Jira issue key: `SCRUM-271`
- Jira summary: `CI-MULTI-REPO-GITHUB`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-271
- Prompt fuente: `Docs/Architecture/Core/Prompts/PROMPT-MultiRepo-CI-GitHub-Actions.md`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Tools/jira-open/workspace-reconstruct.ps1`
- `Tools/jira-open/workspace-doctor.ps1`
- `Tools/jira-open/workspace-hygiene.ps1`

## Problem Statement

El backend no es un unico repositorio. La solucion `DocuArchiCore.sln` depende de repos hermanos mediante `ProjectReference`.

Repos obligatorios:

```text
DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

Riesgo actual:

- Un cambio puede ser mergeado en un repo satelite sin validar el build integrado.
- `-SyncMode none` puede dejar un workspace local sin actualizar.
- Un repo remoto vacio o una rama desalineada puede romper `ProjectReference`.
- El desarrollador puede compilar localmente porque tiene carpetas no publicadas en Git.

La validacion debe ocurrir en GitHub desde repos publicados, no desde el estado local de una maquina.

## Design Goals

- Validar el workspace multi-repo completo antes de mergear.
- Reusar un workflow central para evitar YAML divergente en cada repo.
- Permitir que cada repo satelite dispare el build integrado.
- Usar la rama/SHA del PR solo para el repo que dispara el evento.
- Usar `main` para los repos hermanos.
- Fallar si falta un repo, `.csproj`, `ProjectReference`, restore o build.
- Publicar artifacts de diagnostico.
- Documentar configuracion manual de GitHub.

## Non Goals

- No ejecutar `Tools/e2e-agent`.
- No levantar API.
- No requerir base de datos.
- No configurar branch protection via API.
- No crear tokens automaticamente.
- No hacer push desde CI.
- No modificar codigo funcional.

## Architecture

### Central Reusable Workflow

Crear:

```text
.github/workflows/reusable-multirepo-backend-build.yml
```

Responsabilidades:

- recibir `changed_repo`, `changed_ref`, `dotnet_version`, `node_version`;
- recibir secret `MULTIREPO_READ_TOKEN`;
- configurar `windows-latest`, .NET 10 y Node 22;
- configurar Git para repos privados;
- materializar `DocuArchiCore`;
- ejecutar `workspace:reconstruct`;
- aplicar checkout del repo que cambio cuando sea satelite;
- ejecutar `dotnet restore`;
- ejecutar `dotnet build`;
- publicar artifacts.

### Local Caller For DocuArchiCore

Crear:

```text
.github/workflows/multirepo-backend-build.yml
```

Eventos:

```text
pull_request -> main
push -> main
workflow_dispatch
```

Debe llamar el reusable local con:

```text
changed_repo = DocuArchiCore
changed_ref = github.sha
```

### Satellite Caller Template

Crear:

```text
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
```

Debe servir para:

```text
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

Cada repo satelite debe reemplazar:

```text
<REPO_NAME>
```

por su nombre real. Mientras GitHub bloquee reusable workflows privados entre repos por plan/configuracion, el satelite debe ejecutar un workflow autocontenido con el mismo contrato operativo del reusable central.

## Workflow Flow

```text
PR en MiApp.Services
  -> workflow satelite autocontenido MiApp.Services
  -> checkout workspace
  -> DocuArchiCore/main
  -> DocuArchi.Api/main
  -> MiApp.Services/PR_SHA
  -> MiApp.Repository/main
  -> MiApp.Models/main
  -> MiApp.DTOs/main
  -> DocuArchiCore.Abstractions/main
  -> dotnet restore DocuArchiCore.sln
  -> dotnet build DocuArchiCore.sln
```

## Security

Secret obligatorio:

```text
MULTIREPO_READ_TOKEN
```

Permisos minimos:

```text
Contents: Read
Metadata: Read
```

Repos autorizados:

```text
DocuArchiCore
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
```

Restricciones:

- no imprimir token;
- no hardcodear token;
- no usar permisos de escritura;
- no usar rutas locales;
- no usar `git pull` sin control;
- no hacer merge dentro del workflow.

## OPSXJ Integration

El workflow debe usar los comandos existentes:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -SyncMode fetch `
  -SkipApiValidation `
  -NonInteractive
```

Validaciones adicionales esperadas:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:hygiene -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -Output json
```

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- `
  -WorkspaceRoot "${{ github.workspace }}" `
  -Output json
```

Si `doctor` no es viable inicialmente por validacion API o configuracion no disponible en CI, debe documentarse y mantenerse como minimo bloqueante:

```text
workspace:reconstruct -SkipApiValidation
dotnet restore
dotnet build
```

## Build Contract

Comandos obligatorios:

```powershell
dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008
```

El workflow debe fallar si:

- falta `DocuArchiCore.Abstractions.csproj`;
- falta cualquier repo obligatorio;
- hay `ProjectReference` invalido;
- falla restore;
- falla build;
- falta .NET SDK esperado;
- falla resolucion de paquetes.

`MSB9008` debe tratarse como error porque un `ProjectReference` inexistente puede quedar como warning en MSBuild y aun asi permitir un build verde.

## Tests

Los tests unitarios/integracion se pueden ejecutar si el entorno CI tiene configuracion suficiente:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj `
  --configuration Release `
  --no-build `
  --logger "trx;LogFileName=test-results.trx"
```

Si no se ejecutan tests por falta de DB/secrets/configuracion, debe quedar documentado como riesgo residual. No se deben ocultar fallos si se habilitan.

`Tools/e2e-agent` queda fuera de alcance en esta fase.

## Required GitHub Evidence

Antes de cerrar el cambio se debe evidenciar:

- `workflow_dispatch` real en `DocuArchiCore`;
- PR o draft PR real en `DocuArchiCore`;
- PR o draft PR real en un repo satelite, minimo `MiApp.Services`;
- validacion de que el repo satelite usa la rama/SHA del PR;
- validacion de que los repos hermanos usan `main`;
- fallo controlado por `ProjectReference` roto en rama temporal;
- branch protection bloqueando merge cuando falla el check, o evidencia explicita de bloqueo por plan GitHub cuando no se pueda activar;
- artifacts publicados.

## Documentation

Crear:

```text
Docs/Architecture/Core/CI/MultiRepo-GitHub-Actions.md
Docs/Architecture/Core/CI/GitHub-Branch-Protection-Guide.md
Docs/Architecture/Core/CI/Templates/satellite-multirepo-backend-build.yml
```

Actualizar o enlazar si aplica:

```text
Docs/Architecture/MultiRepo/*
Docs/Opsxj/*
```

## Risks

- `MULTIREPO_READ_TOKEN` mal configurado puede impedir clonar repos privados.
- Branch protection debe configurarse manualmente en cada repo.
- El nombre exacto del required check puede variar en GitHub.
- Tests completos pueden requerir configuracion adicional no disponible en CI.
- Callers satelite deben copiarse y configurarse repo por repo.

## Rollback

- Deshabilitar temporalmente branch protection required check si bloquea merges por error de configuracion.
- Revertir workflows en `DocuArchiCore`.
- Retirar callers satelite si fueron copiados y fallan por configuracion.
- Mantener build local y `workspace:reconstruct` como diagnostico temporal.
