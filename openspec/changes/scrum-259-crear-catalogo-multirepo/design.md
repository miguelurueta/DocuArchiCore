## Context

- Jira issue key: SCRUM-259
- Jira summary: CREAR-CATALOGO-MULTIREPO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-259
- Source prompt: `Docs/Architecture/MultiRepo/Prompts/PROMPT-01-crear-catalogo-multi-repo-versionado.md`
- Architecture audit: `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`
- Backend rules: `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

DocuArchi se mantiene como multi-repo, pero el workspace backend real funciona con un layout fisico de repos hermanos. Ese contrato existe de forma implicita en `DocuArchiCore.sln`, referencias `.csproj`, scripts, documentacion y conocimiento operativo. La ausencia de una fuente versionada produce drift entre local, Codespaces, CI y `opsxj`.

El problema a resolver en SCRUM-259 no es automatizar todo el workspace todavia. El objetivo es crear el contrato versionado minimo que permita gobernar esos flujos en tickets posteriores sin duplicar reglas.

## Decision

Crear `openspec/context/repo-catalog.json` como fuente de verdad pasiva del workspace backend multi-repo. El catalogo describe repos, roles, rutas relativas, remotos esperados, proyectos, ramas base, comandos de validacion, banderas de materializacion y dependencias permitidas.

Este ticket no cambia el comportamiento runtime de `opsxj`. El catalogo convivira con la logica hardcoded actual hasta que un ticket posterior migre `opsxj`, guard, doctor, bootstrap, CI y Codespaces a consumirlo.

## Non Goals

- No migrar a mono-repo.
- No cambiar estructura fisica de carpetas.
- No modificar `DocuArchiCore.sln`.
- No cambiar referencias `.csproj`.
- No cambiar deteccion de impacto de `opsxj`.
- No cambiar creacion de ramas, PRs, archive o publish.
- No implementar `workspace:guard`.
- No implementar bootstrap.
- No implementar doctor.
- No hacer que CI productivo dependa todavia del catalogo.

## Catalog Location

```text
openspec/context/repo-catalog.json
```

El archivo debe ser portable:

- sin secretos;
- sin tokens;
- sin connection strings;
- sin rutas absolutas locales;
- sin valores dependientes de un usuario;
- consumible desde PowerShell con `ConvertFrom-Json`.

## JSON Contract

Estructura esperada:

```json
{
  "schemaVersion": "1.0.0",
  "catalogVersion": "2026.06.07",
  "workspace": {
    "name": "DocuArchi Backend Workspace",
    "layout": "sibling-repositories",
    "coordinatorRepo": "DocuArchiCore",
    "solution": "DocuArchiCore.sln",
    "solutionRelativePath": "DocuArchiCore.sln",
    "defaultBaseBranch": "main"
  },
  "repos": [],
  "allowedProjectReferences": []
}
```

### Required repo fields

Cada repo debe declarar:

- `name`
- `canonicalName`
- `role`
- `relativePath`
- `remoteUrl`
- `projectFile`
- `requiredForBackendBuild`
- `optional`
- `materializeOnlyOnExplicitImpact`
- `allowedBaseBranches`
- `validationCommands`

`projectFile` puede ser `null` si el repo no tiene `.csproj` directo confirmado. No debe inventarse un proyecto inexistente solo para completar el campo.

## Repos Required In Catalog

El catalogo debe declarar como minimo:

| Repo | Rol esperado | Backend build | Opcional | Materializacion |
|---|---|---:|---:|---|
| `DocuArchiCore` | coordinator-api-core | true | false | siempre requerido para coordinacion |
| `DocuArchi.Api` | api-boundary | true | false | requerido para API backend |
| `DocuArchiCore.Abstractions` | abstractions-contracts | true | false | requerido si existe como repo hermano |
| `MiApp.DTOs` | dto-contracts | true | false | requerido |
| `MiApp.Models` | domain-data-models | true | false | requerido |
| `MiApp.Repository` | persistence | true | false | requerido |
| `MiApp.Services` | application-services | true | false | requerido |
| `DocuArchiCore.Web` | legacy-ui-shell | false | true | solo impacto UI explicito |

## Layout Contract

El layout esperado es de repos hermanos bajo un mismo workspace padre:

```text
GestorDocumental/
  DocuArchiCore/
    DocuArchiCore/
      DocuArchiCore.sln
  DocuArchi.Api/
  DocuArchiCore.Abstractions/
  MiApp.DTOs/
  MiApp.Models/
  MiApp.Repository/
  MiApp.Services/
  DocuArchiCore.Web/
```

El catalogo debe usar rutas relativas desde el repo coordinador o desde el workspace conceptual, pero no rutas absolutas de maquina. Si se adopta `relativePath` desde el coordinador, los satelites se representan como `../MiApp.Services`, `../DocuArchi.Api`, etc. `DocuArchiCore` se representa como `.`.

## DocuArchiCore.Web Rule

`DocuArchiCore.Web` debe declararse con:

```json
{
  "requiredForBackendBuild": false,
  "optional": true,
  "materializeOnlyOnExplicitImpact": true
}
```

La regla tecnica es estricta: el backend build principal no debe depender de `DocuArchiCore.Web`. El repo Web puede existir fisicamente, pero no debe ser requerido por `DocuArchiCore.sln`, `opsxj:orchestrate:new` ni validaciones backend de este ticket.

## Dependency Contract

`allowedProjectReferences` debe representar dependencias permitidas por repo/proyecto. Es un contrato declarativo para futuros guardrails; no debe modificar referencias reales en este ticket.

Dependencias base esperadas:

| From | To permitido |
|---|---|
| `DocuArchiCore` | `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services` |
| `DocuArchi.Api` | `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services` |
| `MiApp.Services` | `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` |
| `MiApp.Repository` | `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models` |
| `MiApp.Models` | `MiApp.DTOs` |
| `MiApp.DTOs` | none |
| `DocuArchiCore.Abstractions` | none |
| `DocuArchiCore.Web` | none for backend governance |

Reglas criticas:

- `MiApp.Repository -> MiApp.Services` no esta permitido.
- Backend -> `DocuArchiCore.Web` no esta permitido.
- El catalogo no autoriza `Compile Include` cruzado; esa regla queda para `workspace:guard`, pero SCRUM-259 debe dejar la base declarativa.

## Passive Validator

Crear un script pasivo:

```text
Tools/jira-open/test-repo-catalog.ps1
```

Validaciones minimas:

- existe `openspec/context/repo-catalog.json`;
- parsea con `ConvertFrom-Json`;
- contiene `schemaVersion`, `catalogVersion`, `workspace`, `repos`, `allowedProjectReferences`;
- declara todos los repos requeridos;
- cada repo contiene campos obligatorios;
- `DocuArchiCore.Web` queda opcional y fuera de backend build;
- `MiApp.Repository` no permite `MiApp.Services`;
- no hay rutas absolutas locales tipo `C:\` o `D:\`;
- no hay secretos obvios: `password`, `token`, `secret`, `apikey`, `apiKey`, `bearer`, `connectionString`, `privateKey`, `clientSecret`;
- salida humana clara y exit code distinto de cero en fallo.

Si se agrega entrada npm, debe ser:

```json
"opsxj:test-repo-catalog": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-repo-catalog.ps1"
```

## Compatibility With Existing Code

SCRUM-259 es compatible con el codigo existente porque:

- el catalogo es pasivo;
- no cambia runtime de `opsxj`;
- no cambia `.sln`;
- no cambia `.csproj`;
- no cambia DI, controllers, services ni repositories;
- no cambia build backend;
- no obliga a clonar ni materializar `DocuArchiCore.Web`;
- no reemplaza la deteccion actual de repos impactados;
- solo agrega una fuente versionada que tickets posteriores consumiran.

## Versioning Rules

- `schemaVersion` cambia cuando cambia la forma del JSON.
- `catalogVersion` cambia cuando cambia contenido de repos, roles, referencias o comandos.
- Cambios de compatibilidad menor deben mantener `schemaVersion`.
- Tickets posteriores deben documentar migraciones si requieren `schemaVersion` nuevo.

## Future Consumption Plan

Tickets posteriores deben migrar gradualmente:

1. `workspace:guard` consume `repo-catalog.json`.
2. `opsxj:doctor` compara workspace fisico contra catalogo.
3. `workspace:bootstrap` materializa repos requeridos desde catalogo.
4. CI/Codespaces ejecutan validacion del catalogo.
5. `opsxj:orchestrate:new` usa catalogo para resolver impacto/materializacion.

## Risks

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| Catalogo aun no gobierna runtime | El drift puede continuar temporalmente | Documentar convivencia y ejecutar Prompt 2/3 despues |
| URLs remotas pueden requerir ajuste | Bootstrap futuro podria apuntar mal | Usar remotos reales si estan confirmados; `TODO_REMOTE_URL` solo con deuda explicita |
| Catalogo puede quedar desactualizado | Guardrails futuros perderian valor | Agregar validacion pasiva ahora y CI en ticket posterior |
| Reglas duplicadas siguen en `opsxj` | No se elimina deuda completa | SCRUM-259 es precondicion, no cierre total |
