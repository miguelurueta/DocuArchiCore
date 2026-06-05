# PROMPTS - Correccion Deuda Tecnica Multi-Repo

## Metadata

| Campo | Valor |
| --- | --- |
| Area | MultiRepo / DevWorkflow / Build hygiene |
| Fuente tecnica | `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md` |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |
| Alcance | Prompts tecnicos para crear cambios OpenSpec/Jira orientados a reducir deuda multi-repo |

## Decision

Se conserva la estrategia multi-repo, pero el crecimiento del proyecto debe quedar protegido por comandos CLI y reglas automaticas.

La deuda tecnica no debe depender de revision manual. Todo nuevo ticket que toque estructura, referencias, build, tooling o configuracion multi-repo debe pasar por:

- catalogo versionado de repos;
- matriz de dependencias permitidas;
- `workspace:guard`;
- `workspace:doctor`;
- `workspace:bootstrap`;
- validaciones en `orchestrate:publish`;
- validaciones en CI.

Los prompts de este documento estan preparados para abrir cambios tecnicos incrementales. Cada prompt debe producir un OpenSpec con `proposal.md`, `design.md`, `tasks.md`, `sync.md` y specs verificables.

## Evidence

### Estado actual confirmado

El backend principal conserva una solucion multi-repo con proyectos hermanos:

```text
DocuArchiCore/
  DocuArchiCore/
  DocuArchi.Api/
  DocuArchiCore.Abstractions/
  MiApp.DTOs/
  MiApp.Models/
  MiApp.Repository/
  MiApp.Services/
```

`DocuArchiCore.Web` queda fuera del build principal. Debe tratarse como shell/UI legacy independiente y solo materializarse cuando exista impacto UI explicito.

### Deuda critica pendiente

La deuda mas peligrosa para conservar multi-repo es:

```text
MiApp.Repository.csproj
  Compile Include="..\MiApp.Services\Service\Radicacion\Tramite\..."
```

Ese patron rompe la frontera entre repos y permite que la deuda crezca sin bloqueo automatico.

### Necesidad CLI

El documento de auditoria ya define que `bootstrap/doctor` no son suficientes. Hace falta un comando bloqueante:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

Ese comando debe impedir que entren nuevas referencias cruzadas, secretos versionados, proyectos fuera de catalogo, clones ambiguos y dependencias no permitidas.

## Reference Graph

### Grafo objetivo permitido

```text
DocuArchi.Api
  +-- DocuArchiCore.Abstractions
  +-- MiApp.DTOs
  +-- MiApp.Models
  +-- MiApp.Repository
  +-- MiApp.Services

DocuArchiCore
  +-- DocuArchiCore.Abstractions
  +-- MiApp.DTOs
  +-- MiApp.Models
  +-- MiApp.Repository
  +-- MiApp.Services

MiApp.Services
  +-- DocuArchiCore.Abstractions
  +-- MiApp.DTOs
  +-- MiApp.Models
  +-- MiApp.Repository

MiApp.Repository
  +-- DocuArchiCore.Abstractions
  +-- MiApp.DTOs
  +-- MiApp.Models

MiApp.Models
  +-- MiApp.DTOs

MiApp.DTOs
  +-- sin dependencias de proyecto

DocuArchiCore.Abstractions
  +-- sin dependencias de proyecto
```

### Grafo prohibido

```text
MiApp.Repository
  -X-> MiApp.Services

Proyecto backend activo
  -X-> DocuArchiCore.Web

Cualquier proyecto activo
  -X-> Compile/None/Content Include hacia archivo fisico de otro repo sin allowlist
```

## Project Decision Table

| Proyecto | Rol | Permitido | Prohibido | Guardrail requerido |
| --- | --- | --- | --- | --- |
| `DocuArchiCore` | Orquestador, MVC principal, OpenSpec, tooling | Referenciar capas backend permitidas | Depender de `DocuArchiCore.Web` | `workspace:guard` debe bloquear regresion |
| `DocuArchi.Api` | API ASP.NET Core | Swagger, controllers, DI, capas backend permitidas | Depender de UI legacy | `api:run` debe validar Swagger |
| `MiApp.Services` | Logica de aplicacion | Usar Repository | Ser compilado por Repository como fuente externa | Guard de enlaces cruzados |
| `MiApp.Repository` | Acceso a datos | Usar DTOs/Models/Abstractions | Usar Services directa o indirectamente | Refactor dedicado |
| `MiApp.DTOs` | Contratos | Sin dependencias de proyecto | Logica, repositorios, servicios | Guard de dependencias |
| `MiApp.Models` | Modelos compartidos | DTOs si es necesario | Services/Repository/API | Guard de dependencias |
| `DocuArchiCore.Abstractions` | Contratos compartidos | Sin dependencias de proyecto | Cualquier capa concreta | Guard de dependencias |
| `DocuArchiCore.Web` | Shell UI legacy independiente | Solo tickets UI explicitos | Build backend principal | Catalogo debe marcarlo opcional |

## Prompts Tecnicos

Cada prompt se separo en un archivo independiente para facilitar su uso como entrada de Jira/OpenSpec.

| # | Prompt | Uso |
| --- | --- | --- |
| 1 | [Crear catalogo multi-repo versionado](Prompts/PROMPT-01-crear-catalogo-multi-repo-versionado.md) | Prompt separado para OpenSpec/Jira |
| 2 | [Implementar `opsxj:workspace:guard`](Prompts/PROMPT-02-implementar-opsxj-workspace-guard.md) | Prompt separado para OpenSpec/Jira |
| 3 | [Integrar `workspace:guard` en `orchestrate:publish` y CI](Prompts/PROMPT-03-integrar-workspace-guard-en-orchestrate-publish-y-ci.md) | Prompt separado para OpenSpec/Jira |
| 4 | [Implementar `workspace:bootstrap` y `workspace:doctor`](Prompts/PROMPT-04-implementar-workspace-bootstrap-y-workspace-doctor.md) | Prompt separado para OpenSpec/Jira |
| 5 | [Implementar `opsxj:api:run` y validacion Swagger](Prompts/PROMPT-05-implementar-opsxj-api-run-y-validacion-swagger.md) | Prompt separado para OpenSpec/Jira |
| 6 | [Eliminar acoplamiento `MiApp.Repository` compilando archivos de `MiApp.Services`](Prompts/PROMPT-06-eliminar-acoplamiento-miapp-repository-compilando-archivos-de-miapp-services.md) | Prompt separado para OpenSpec/Jira |
| 7 | [Sanitizar secretos y configuracion local multi-repo](Prompts/PROMPT-07-sanitizar-secretos-y-configuracion-local-multi-repo.md) | Prompt separado para OpenSpec/Jira |
| 8 | [Limpiar clones/worktrees historicos y gobernar workspaces](Prompts/PROMPT-08-limpiar-clones-worktrees-historicos-y-gobernar-workspaces.md) | Prompt separado para OpenSpec/Jira |
| 9 | [Reconstruir workspace completo desde repos Git](Prompts/PROMPT-09-reconstruir-workspace-completo-desde-repos-git.md) | Prompt separado para OpenSpec/Jira |

## Residual Risks

| Riesgo | Mitigacion |
| --- | --- |
| El equipo conserve multi-repo pero no implemente guardrails | Priorizar `repo-catalog` y `workspace:guard` antes de nuevos tickets grandes |
| La deuda historica bloquee todos los PRs | Usar baseline temporal con owner y fecha objetivo |
| CI no tenga todos los repos | Checkout multi-repo guiado por catalogo o guard parcial sobre cambios |
| Los comandos dupliquen reglas | `repo-catalog.json` debe ser fuente de verdad |
| Se agreguen excepciones permanentes | Baseline solo puede reducirse; nuevas excepciones requieren OpenSpec |
| Swagger siga fallando por proyecto equivocado | Implementar `api:run` con validacion Swagger |
| Repository/Services siga acoplado | Crear cambio dedicado para eliminar `Compile Include` cruzado |
