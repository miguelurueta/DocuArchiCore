## 1. Discovery and Evidence

- [ ] 1.1 Confirmar estado inicial con `dotnet sln DocuArchiCore.sln list`.
- [ ] 1.2 Confirmar ProjectReferences de `..\DocuArchi.Api\DocuArchi.Api.csproj`.
- [ ] 1.3 Confirmar ProjectReferences de `..\MiApp.Services\MiApp.Services.csproj`.
- [ ] 1.4 Confirmar ProjectReferences de `..\MiApp.Repository\MiApp.Repository.csproj`.
- [ ] 1.5 Confirmar que `..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` no tiene ProjectReferences requeridos.
- [ ] 1.6 Buscar referencias a `DocuArchiCore.Web`, `DocuArchiCore.Web.csproj` y `_ViewImports.cshtml`, excluyendo `bin/`, `obj/`, `.tmp/` y `openspec/changes/archive/`.
- [ ] 1.7 Buscar referencias a `DocuArchiCore.Abstractions` y contratos `ISesion*`, excluyendo ruido de build/historico.

## 2. Solution and Project Hygiene

- [ ] 2.1 Quitar `..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` de `DocuArchiCore.sln` si se confirma que solo participa como proyecto listado.
- [ ] 2.2 Verificar que `DocuArchiCore.sln` conserva `DocuArchi.Api`, `DocuArchiCore`, `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` y `MiApp.Services`.
- [ ] 2.3 Revisar `DocuArchiCore.csproj` y eliminar cualquier link cruzado a `..\DocuArchiCore.Web\_ViewImports.cshtml`.
- [ ] 2.4 Si Razor requiere `_ViewImports.cshtml`, crear o preservar una version local dentro de `DocuArchiCore` sin depender de `DocuArchiCore.Web`.
- [ ] 2.5 Confirmar que `DocuArchiCore.Web` no se borra fisicamente.

## 3. Session Contract Safeguards

- [ ] 3.1 Confirmar que `DocuArchiCore.Abstractions` permanece en la solucion principal.
- [ ] 3.2 Confirmar que `DocuArchi.Api`, `DocuArchiCore`, `MiApp.Services` y `MiApp.Repository` conservan las referencias necesarias a `DocuArchiCore.Abstractions`.
- [ ] 3.3 Confirmar que `ISesionActual`, `ISesionGeneral`, `ISesionDocuArchi`, `ISesionGestionDocumental`, `ISesionRadicacion` e `ISesionWorkflow` no cambian de namespace ni proyecto.
- [ ] 3.4 Confirmar que los registros DI de `SesionActual` contra interfaces `ISesion*` no cambian.
- [ ] 3.5 Documentar que la migracion futura a `DocuArchi.Contracts` o equivalente queda fuera de alcance.

## 4. Documentation

- [ ] 4.1 Crear `Docs/Architecture/MultiRepo/SCRUM-256-Desacople-DocuArchiCore-Web.md`.
- [ ] 4.2 Crear `Docs/Architecture/MultiRepo/SCRUM-256-Decision-DocuArchiCore-Abstractions.md`.
- [ ] 4.3 Crear `Docs/Architecture/MultiRepo/SCRUM-256-Build-Hygiene-Resultado.md`.
- [ ] 4.4 Incluir grafo antes/despues de referencias de solucion/proyectos.
- [ ] 4.5 Incluir tablas de decision por proyecto y por contrato `ISesion*`.
- [ ] 4.6 Incluir comandos ejecutados, resultados, warnings y riesgos residuales.

## 5. Validation

- [ ] 5.1 Ejecutar `dotnet build DocuArchiCore.sln --no-restore`.
- [ ] 5.2 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [ ] 5.3 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [ ] 5.4 Ejecutar `dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore`.
- [ ] 5.5 Ejecutar `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore`.
- [ ] 5.6 Si algun comando requiere restore, ejecutar `dotnet restore DocuArchiCore.sln` y repetir el build afectado.
- [ ] 5.7 Ejecutar `openspec.cmd validate scrum-256-desacople-docuarchicore-web --strict`.

## 6. Final Review

- [ ] 6.1 Revisar diff y confirmar que no hay cambios funcionales en controllers, endpoints, DTOs, services o repositories.
- [ ] 6.2 Confirmar que no quedan referencias runtime rotas hacia `DocuArchiCore.Web`.
- [ ] 6.3 Confirmar que la documentacion final reporta archivos modificados, referencias eliminadas, referencias preservadas, build result, test result, warnings y riesgos residuales.
