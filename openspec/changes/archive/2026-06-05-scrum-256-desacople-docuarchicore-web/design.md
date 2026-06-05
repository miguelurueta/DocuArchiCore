## Context

- Jira issue key: SCRUM-256
- Jira summary: DESACOPLE-DOCUARCHICORE.WEB
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-256
- OpenSpec change: `scrum-256-desacople-docuarchicore-web`

## Goal

Desacoplar quirurgicamente `DocuArchiCore.Web` del build principal cuando se confirme que no participa como dependencia runtime/productiva, sin borrar fisicamente el proyecto y sin tocar comportamiento funcional.

El cambio tambien debe dejar documentado que `DocuArchiCore.Abstractions` permanece porque contiene contratos de sesion usados por proyectos productivos.

## Current Findings

Comandos de inspeccion ejecutados durante refinamiento:

```powershell
dotnet sln DocuArchiCore.sln list
dotnet list ..\DocuArchi.Api\DocuArchi.Api.csproj reference
dotnet list ..\MiApp.Services\MiApp.Services.csproj reference
dotnet list ..\MiApp.Repository\MiApp.Repository.csproj reference
dotnet list ..\DocuArchiCore.Web\DocuArchiCore.Web.csproj reference
rg -n "DocuArchiCore\.Web|DocuArchiCore.Web.csproj|_ViewImports\.cshtml" ...
rg -n "DocuArchiCore\.Abstractions|ISesionActual|ISesionWorkflow|ISesionRadicacion|ISesionGestionDocumental|ISesionDocuArchi|ISesionGeneral" ...
```

Hallazgos:

| Elemento | Estado observado | Decision de diseno |
| --- | --- | --- |
| `DocuArchiCore.sln` | Incluye `..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` | Candidato a remover de la solucion principal |
| `DocuArchiCore.Web` | No tiene ProjectReference segun `dotnet list ... reference` | Tratar como shell MVC/UI independiente |
| `DocuArchi.Api` | Referencia `DocuArchiCore.Abstractions`, no `DocuArchiCore.Web` | Debe seguir compilando sin cambios funcionales |
| `MiApp.Services` | Referencia `DocuArchiCore.Abstractions`, no `DocuArchiCore.Web` | Debe seguir compilando sin cambios funcionales |
| `MiApp.Repository` | Referencia `DocuArchiCore.Abstractions`, no `DocuArchiCore.Web` | Debe seguir compilando sin cambios funcionales |
| `DocuArchiCore.csproj` | Debe verificarse que no mantenga dependencia cruzada hacia `_ViewImports.cshtml` de `DocuArchiCore.Web` | Eliminar link cruzado o reemplazar por archivo local si es necesario |
| `DocuArchiCore.Abstractions` | Usado por API, MVC legacy, Services y Repository para `ISesion*` | Preservar. Migracion futura fuera de alcance |

## Architecture Boundary

Estado esperado despues del cambio:

```text
                Solucion principal
        DocuArchiCore/DocuArchiCore.sln
                    |
   +----------------+----------------+
   |                |                |
DocuArchi.Api   DocuArchiCore   MiApp.*
   |                |                |
   +----------------+----------------+
                    |
        DocuArchiCore.Abstractions
          contratos ISesion* vigentes

DocuArchiCore.Web
  shell UI independiente
  fuera del build principal
  no eliminado fisicamente
```

## Scope

Incluido:

- Quitar `DocuArchiCore.Web` de `DocuArchiCore.sln` si la inspeccion confirma que solo participa como proyecto listado.
- Eliminar cualquier link cruzado desde `DocuArchiCore.csproj` hacia archivos de `DocuArchiCore.Web`.
- Si `_ViewImports.cshtml` es requerido por Razor en `DocuArchiCore`, crear o conservar una version local dentro de `DocuArchiCore`.
- Preservar `DocuArchiCore.Web` en disco y documentarlo como shell/UI independiente.
- Preservar `DocuArchiCore.Abstractions` y sus contratos `ISesion*`.
- Crear documentacion audit-ready con comandos, resultados, decisiones, riesgos y plan futuro.

Excluido:

- Borrar fisicamente `DocuArchiCore.Web`.
- Eliminar, renombrar o mover `DocuArchiCore.Abstractions`.
- Migrar `ISesion*` a otro paquete/proyecto.
- Cambiar DI de sesion.
- Cambiar login, endpoints, contratos API, rutas o logica de negocio.
- Refactor masivo de proyectos o namespaces.
- Cambios en repos satelite salvo evidencia de build/referencias.

## Session Contracts Decision

`DocuArchiCore.Abstractions` no se elimina en SCRUM-256.

Contratos protegidos:

- `ISesionActual`
- `ISesionGeneral`
- `ISesionDocuArchi`
- `ISesionGestionDocumental`
- `ISesionRadicacion`
- `ISesionWorkflow`

Uso observado:

- `DocuArchi.Api` registra `SesionActual` contra interfaces `ISesion*` en DI.
- `DocuArchiCore` registra `SesionActual` contra interfaces `ISesion*` en DI.
- `MiApp.Services` consume contratos `ISesion*` en servicios de login, menu y modulos.
- `MiApp.Repository` consume contratos `ISesion*` en repositorios de Workflow, Radicacion y Gestion Documental.

La migracion futura recomendada es crear un cambio separado para evaluar `DocuArchiCore.Abstractions -> DocuArchi.Contracts` o un paquete compartido equivalente. Ese trabajo requiere plan de compatibilidad y no pertenece a este ticket.

## Implementation Strategy

1. Levantar evidencia inicial de solucion, ProjectReferences y busquedas `rg`.
2. Confirmar que `DocuArchiCore.Web` no es dependencia productiva de API/Services/Repository/Models/DTOs.
3. Remover `DocuArchiCore.Web` de `DocuArchiCore.sln`.
4. Resolver dependencia cruzada a `_ViewImports.cshtml` desde `DocuArchiCore.csproj`.
5. Validar que no quedan referencias rotas a `DocuArchiCore.Web` fuera de tooling/documentacion historica.
6. Ejecutar builds y tests obligatorios.
7. Documentar resultado en `Docs/Architecture/MultiRepo/`.

## Validation Plan

Comandos obligatorios:

```powershell
dotnet sln DocuArchiCore.sln list
dotnet list ..\DocuArchi.Api\DocuArchi.Api.csproj reference
dotnet list ..\MiApp.Services\MiApp.Services.csproj reference
dotnet list ..\MiApp.Repository\MiApp.Repository.csproj reference
dotnet list ..\DocuArchiCore.Web\DocuArchiCore.Web.csproj reference

rg -n "DocuArchiCore\.Web|DocuArchiCore.Web.csproj|_ViewImports\.cshtml" -S --glob '!bin/**' --glob '!obj/**' --glob '!.tmp/**' --glob '!openspec/changes/archive/**'
rg -n "DocuArchiCore\.Abstractions|ISesionActual|ISesionWorkflow|ISesionRadicacion|ISesionGestionDocumental|ISesionDocuArchi|ISesionGeneral" -S --glob '!bin/**' --glob '!obj/**' --glob '!.tmp/**' --glob '!openspec/changes/archive/**'

dotnet build DocuArchiCore.sln --no-restore
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
openspec.cmd validate scrum-256-desacople-docuarchicore-web --strict
```

Si `--no-restore` falla por assets desactualizados, ejecutar primero:

```powershell
dotnet restore DocuArchiCore.sln
```

## Required Documentation

Crear o actualizar:

- `Docs/Architecture/MultiRepo/SCRUM-256-Desacople-DocuArchiCore-Web.md`
- `Docs/Architecture/MultiRepo/SCRUM-256-Decision-DocuArchiCore-Abstractions.md`
- `Docs/Architecture/MultiRepo/SCRUM-256-Build-Hygiene-Resultado.md`

La documentacion debe incluir:

- Grafo de referencias antes/despues.
- Tabla por proyecto: antes, despues, motivo, riesgo.
- Tabla de contratos `ISesion*`: usado por, decision, motivo.
- Comandos ejecutados y resultado.
- Warnings relevantes.
- Riesgos residuales.
- Recomendacion futura sobre contratos compartidos.

## Risks

| Riesgo | Mitigacion |
| --- | --- |
| `DocuArchiCore.Web` todavia se use como shell manual fuera de la solucion principal | No borrar carpeta ni csproj; documentar como independiente |
| `_ViewImports.cshtml` compartido o faltante afecte vistas Razor | Verificar existencia/uso; crear version local si hace falta |
| Remover `DocuArchiCore.Abstractions` rompa DI de sesion | Prohibido en este cambio; documentar deuda futura |
| Busquedas detecten referencias en tooling/historico | Clasificar como tooling/documentacion historica, no dependencia runtime |

## Acceptance Summary

El cambio queda aceptable solo si:

- `DocuArchiCore.Web` queda fuera del build principal cuando se confirme como no dependencia runtime.
- `DocuArchiCore.Web` no se borra fisicamente.
- `DocuArchiCore.csproj` no conserva link cruzado a `DocuArchiCore.Web`.
- `DocuArchiCore.Abstractions` permanece referenciado donde corresponde.
- `ISesion*` y DI de sesion quedan intactos.
- Builds principales y tests disponibles pasan o quedan documentados con causa tecnica concreta.
- La documentacion audit-ready queda creada.
