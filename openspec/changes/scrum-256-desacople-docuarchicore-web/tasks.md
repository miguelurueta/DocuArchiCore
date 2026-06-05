## 1. Discovery and Evidence

- [x] 1.1 Confirmar estado inicial con `dotnet sln DocuArchiCore.sln list`.
- [x] 1.2 Confirmar ProjectReferences de `..\DocuArchi.Api\DocuArchi.Api.csproj`.
- [x] 1.3 Confirmar ProjectReferences de `..\MiApp.Services\MiApp.Services.csproj`.
- [x] 1.4 Confirmar ProjectReferences de `..\MiApp.Repository\MiApp.Repository.csproj`.
- [x] 1.5 Confirmar que `..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` no tiene ProjectReferences requeridos.
- [x] 1.6 Buscar referencias a `DocuArchiCore.Web`, `DocuArchiCore.Web.csproj` y `_ViewImports.cshtml`, excluyendo `bin/`, `obj/`, `.tmp/` y `openspec/changes/archive/`.
- [x] 1.7 Buscar referencias a `DocuArchiCore.Abstractions` y contratos `ISesion*`, excluyendo ruido de build/historico.

## 2. Solution and Project Hygiene

- [x] 2.1 Quitar `..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` de `DocuArchiCore.sln` si se confirma que solo participa como proyecto listado.
- [x] 2.2 Verificar que `DocuArchiCore.sln` conserva `DocuArchi.Api`, `DocuArchiCore`, `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` y `MiApp.Services`.
- [x] 2.3 Revisar `DocuArchiCore.csproj` y eliminar cualquier link cruzado a `..\DocuArchiCore.Web\_ViewImports.cshtml`.
- [x] 2.4 Si Razor requiere `_ViewImports.cshtml`, crear o preservar una version local dentro de `DocuArchiCore` sin depender de `DocuArchiCore.Web`.
- [x] 2.5 Confirmar que `DocuArchiCore.Web` no se borra fisicamente.

## 3. Session Contract Safeguards

- [x] 3.1 Confirmar que `DocuArchiCore.Abstractions` permanece en la solucion principal.
- [x] 3.2 Confirmar que `DocuArchi.Api`, `DocuArchiCore`, `MiApp.Services` y `MiApp.Repository` conservan las referencias necesarias a `DocuArchiCore.Abstractions`.
- [x] 3.3 Confirmar que `ISesionActual`, `ISesionGeneral`, `ISesionDocuArchi`, `ISesionGestionDocumental`, `ISesionRadicacion` e `ISesionWorkflow` no cambian de namespace ni proyecto.
- [x] 3.4 Confirmar que los registros DI de `SesionActual` contra interfaces `ISesion*` no cambian.
- [x] 3.5 Documentar que la migracion futura a `DocuArchi.Contracts` o equivalente queda fuera de alcance.

## 4. Documentation

- [x] 4.1 Crear `Docs/Architecture/MultiRepo/SCRUM-256-Desacople-DocuArchiCore-Web.md`.
- [x] 4.2 Crear `Docs/Architecture/MultiRepo/SCRUM-256-Decision-DocuArchiCore-Abstractions.md`.
- [x] 4.3 Crear `Docs/Architecture/MultiRepo/SCRUM-256-Build-Hygiene-Resultado.md`.
- [x] 4.4 Incluir grafo antes/despues de referencias de solucion/proyectos.
- [x] 4.5 Incluir tablas de decision por proyecto y por contrato `ISesion*`.
- [x] 4.6 Incluir comandos ejecutados, resultados, warnings y riesgos residuales.

## 5. Validation

- [x] 5.1 Ejecutar `dotnet build DocuArchiCore.sln --no-restore`.
- [x] 5.2 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [x] 5.3 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [x] 5.4 Ejecutar `dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore`.
- [x] 5.5 Ejecutar `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore`.
- [x] 5.6 Si algun comando requiere restore, ejecutar `dotnet restore DocuArchiCore.sln` y repetir el build afectado.
- [x] 5.7 Ejecutar `openspec.cmd validate scrum-256-desacople-docuarchicore-web --strict`.

## 6. Final Review

- [x] 6.1 Revisar diff y confirmar que no hay cambios funcionales en controllers, endpoints, DTOs, services o repositories.
- [x] 6.2 Confirmar que no quedan referencias runtime rotas hacia `DocuArchiCore.Web`.
- [x] 6.3 Confirmar que la documentacion final reporta archivos modificados, referencias eliminadas, referencias preservadas, build result, test result, warnings y riesgos residuales.
