# SCRUM-256 - Build Hygiene Resultado

## Summary

Se desacoplo `DocuArchiCore.Web` de la solucion principal `DocuArchiCore.sln` sin borrar el proyecto fisico y sin modificar logica funcional.

`DocuArchiCore.Abstractions` permanece como contrato compartido vigente.

## Files Modified

| Archivo | Cambio |
| --- | --- |
| `DocuArchiCore.sln` | Remueve `..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` |
| `Docs/Architecture/MultiRepo/SCRUM-256-Desacople-DocuArchiCore-Web.md` | Documenta decision sobre Web shell |
| `Docs/Architecture/MultiRepo/SCRUM-256-Decision-DocuArchiCore-Abstractions.md` | Documenta preservacion de contratos de sesion |
| `Docs/Architecture/MultiRepo/SCRUM-256-Build-Hygiene-Resultado.md` | Evidencia de validacion |
| `openspec/changes/scrum-256-desacople-docuarchicore-web/tasks.md` | Progreso de tareas |

## Commands And Results

| Comando | Resultado |
| --- | --- |
| `dotnet sln DocuArchiCore.sln list` antes | Incluia `DocuArchiCore.Web` |
| `dotnet list ..\DocuArchi.Api\DocuArchi.Api.csproj reference` | No referencia `DocuArchiCore.Web`; referencia `DocuArchiCore.Abstractions` |
| `dotnet list ..\MiApp.Services\MiApp.Services.csproj reference` | No referencia `DocuArchiCore.Web`; referencia `DocuArchiCore.Abstractions` |
| `dotnet list ..\MiApp.Repository\MiApp.Repository.csproj reference` | No referencia `DocuArchiCore.Web`; referencia `DocuArchiCore.Abstractions` |
| `dotnet list ..\DocuArchiCore.Web\DocuArchiCore.Web.csproj reference` | Sin ProjectReferences |
| `dotnet sln DocuArchiCore.sln remove ..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` | Proyecto removido de la solucion |
| `dotnet sln DocuArchiCore.sln list` despues | Ya no lista `DocuArchiCore.Web` |

## Validation Results

| Comando | Resultado |
| --- | --- |
| `dotnet build DocuArchiCore.sln --no-restore` | Passed. 7 warnings, 0 errors |
| `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` | Passed. 0 warnings, 0 errors |
| `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore` | Passed. 0 warnings, 0 errors |
| `dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore` | Passed. 0 warnings, 0 errors |
| `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore` | Executed. 1023 passed, 12 skipped, 5 failed |
| `openspec.cmd validate scrum-256-desacople-docuarchicore-web --strict` | Passed |

## Reference Search Result

La busqueda de `DocuArchiCore.Web` despues de la revision inicial encontro referencias en:

- `DocuArchiCore.sln` antes del cambio.
- Tooling `Tools/jira-open`.
- Documentacion y OpenSpec historicos.

No se identifico ProjectReference runtime desde `DocuArchi.Api`, `DocuArchiCore`, `MiApp.Services`, `MiApp.Repository`, `MiApp.Models` o `MiApp.DTOs` hacia `DocuArchiCore.Web`.

## Build Warnings

`dotnet build DocuArchiCore.sln --no-restore` reporto 7 warnings existentes en `DocuArchiCore`:

- `Controllers\Account\ModulosController.cs(50,40)` CS8601.
- `Tools\DtoJsDocGenerator\DtoJsDocGenerator.cs(64,36)` CS8600.
- `Tools\DtoJsDocGenerator\DtoJsDocGenerator.cs(84,17)` CS8602.
- `Controllers\Account\AccountController.cs(120,136)` CS8604.
- `Controllers\Account\AccountController.cs(120,159)` CS8604.
- `Controllers\DebugController.cs(31,39)` CS8604.
- `Controllers\DebugController.cs(32,36)` CS8604.

Los builds individuales de `DocuArchi.Api`, `MiApp.Services` y `MiApp.Repository` no reportaron warnings.

## Test Failures

La suite completa `TramiteDiasVencimiento.Tests` no queda verde por 5 fallos no relacionados con el desacople de solucion:

| Test | Falla |
| --- | --- |
| `InventarioDocumentalBuilderTests.Build_ShouldMapLegacyFields_WhenOptionsApply` | Expected `1`, actual `2` |
| `StorageAnexoRespuestaErrorTests.Catalog_ShouldExposeAllRequiredCodes` | Catalogo contiene codigos adicionales `DELETE_RESPONSE_ATTACHMENT_*` |
| `ServiceSincronizaEditorDocumentImagesTests.SincronizaAsync_CuandoRepoOk_RetornaOk` | `Assert.True` falla |
| `InitialContentEditorControllerTests.GetInitialContent_CuandoClaimInvalido_RetornaBadRequest` | `NullReferenceException` en `InitialContentEditorController.cs:58` |
| `InitialContentEditorControllerTests.GetInitialContent_CuandoServiceOk_RetornaOk` | `NullReferenceException` en `InitialContentEditorController.cs:58` |

Resultado total:

```text
Failed: 5
Passed: 1023
Skipped: 12
Total: 1040
```

Estos fallos quedan documentados como deuda de pruebas/regresion existente; no se corrigen en SCRUM-256 porque el alcance prohibe cambios funcionales en controllers, services, repositories o contratos API.

## Residual Risks

| Riesgo | Estado |
| --- | --- |
| Pipelines externos que esperen `DocuArchiCore.Web` dentro de `DocuArchiCore.sln` | Riesgo residual documentado |
| Uso manual de `DocuArchiCore.Web` como shell independiente | Preservado fisicamente |
| Migracion futura de contratos `ISesion*` | Fuera de alcance; requiere ticket separado |
| Suite completa de tests con fallos no relacionados | Documentado; requiere tickets separados por area funcional |
