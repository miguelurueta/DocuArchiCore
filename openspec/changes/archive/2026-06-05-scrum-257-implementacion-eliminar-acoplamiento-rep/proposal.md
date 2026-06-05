## Why

`MiApp.Repository` conserva un acoplamiento fisico critico hacia `MiApp.Services`: `MiApp.Repository.csproj` compila archivos ubicados bajo `..\MiApp.Services\Service\Radicacion\Tramite\...` mediante `Compile Include`.

Ese patron rompe la frontera multi-repo y hace que `MiApp.Repository` no sea autonomo. Tambien oculta una dependencia prohibida: aunque no exista `ProjectReference MiApp.Repository -> MiApp.Services`, Repository depende del arbol fisico de Services para compilar.

La decision arquitectonica vigente es conservar multi-repo. Para que ese modelo sea sostenible, Repository no puede compilar codigo de Services ni simular dependencias inversas con archivos enlazados.

## What Changes

- Inventariar todos los `Compile Include` desde `MiApp.Repository.csproj` hacia `MiApp.Services`.
- Clasificar cada archivo enlazado por responsabilidad: persistencia, aplicacion, dominio o helper puro.
- Agregar o confirmar pruebas de caracterizacion antes de mover codigo.
- Eliminar el acoplamiento fisico `MiApp.Repository -> MiApp.Services`.
- Ajustar ubicacion, namespaces/usings y referencias sin introducir `ProjectReference` inverso.
- Crear un guardrail minimo que falle si reaparece el patron `Compile Include="..\MiApp.Services\..."` desde Repository.
- Documentar la decision tecnica, matriz archivo-destino, validaciones y deuda remanente.

## Non-Goals

- No implementar el `workspace:guard` completo de plataforma en este ticket.
- No crear un proyecto `Shared` o `Shared.Domain` salvo que `design.md` lo justifique explicitamente y el alcance sea aprobado.
- No mezclar este refactor con cambios funcionales de negocio en radicacion.
- No duplicar logica entre Repository y Services sin justificacion temporal, owner y fecha de eliminacion.

## Capabilities

### New Capabilities

- `jira-scrum-257`: Repository/Services boundary remediation for radicacion registration builders.

### Modified Capabilities

- `jira-scrum-257`: Repository boundary rules and guardrail for cross-repo `Compile Include`.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-257
- OpenSpec change path: `openspec/changes/scrum-257-implementacion-eliminar-acoplamiento-rep/`
- Primary repos:
  - `DocuArchiCore`: OpenSpec, docs, guardrail/tooling if added here.
  - `MiApp.Repository`: remove cross-repo compile includes and host repository-owned code.
  - `MiApp.Services`: remove physical-only source ownership or adjust if files move out.
- Secondary/validation:
  - `DocuArchi.Api`: DI registration may need review because `Program.cs` registers `IRegistroPlantillaBuilder`.
  - `MiApp.DTOs`, `MiApp.Models`: no expected code changes, but builds/contracts are used by affected builders.
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
