## 1. Discovery

- [x] 1.1 Revisar `SCRUM-258` y confirmar que el alcance es normalizacion de errores de `EliminarDocumento`.
- [x] 1.2 Inventariar cambios locales existentes en `DocuArchi.Api` y `MiApp.Services` relacionados con `DeleteDocumento`.
- [x] 1.3 Identificar tests existentes: `DeleteDocumentoControllerTests`, `EliminarDocumentoUseCaseTests`, `StorageDelete*`, `StorageAnexoRespuestaErrorTests`.
- [x] 1.4 Confirmar contrato vigente antes de tocar tests: MVC result type, HTTP status, `AppResponses`, codigos de error.
- [x] 1.5 Separar cambios fuera de alcance: feature flags, StorageEngineV2, permisos, workflow o configuracion local no relacionada.

## 2. Design and Specs

- [x] 2.1 Mantener `proposal.md`, `design.md`, `tasks.md`, `sync.md` alineados con el alcance real.
- [x] 2.2 Completar specs con escenarios testables para contrato MVC, Clean Architecture, sanitizacion y appsettings.
- [x] 2.3 Validar OpenSpec con `openspec validate scrum-258-normalizacion-errores-eliminar-documento --strict`.

## 3. API Layer

- [x] 3.1 Crear `DeleteHttpResultMapper` o helper equivalente en `DocuArchi.Api`.
- [x] 3.2 Asegurar que `400` usa `BadRequest(response)`.
- [x] 3.3 Asegurar que `404` usa `NotFound(response)`.
- [x] 3.4 Asegurar que `403`, `409`, `500` preservan `StatusCode(statusCode, response)`.
- [x] 3.5 Evitar switches repetidos en `DeleteDocumentoController`.
- [x] 3.6 No cambiar rutas, permisos ni contrato funcional de borrado.

## 4. Services Layer

- [x] 4.1 Eliminar dependencia de la normalizacion de errores DELETE en `MiApp.Services` hacia `Microsoft.AspNetCore.Http` o `Microsoft.AspNetCore.Mvc`.
- [x] 4.2 Ajustar `DeleteErrorCatalog` y `DeleteErrorDescriptor` para usar status HTTP como entero o abstraccion propia.
- [x] 4.3 Corregir `DeleteErrorResponseFactory` para preservar `sourceMessage` sanitizado.
- [x] 4.4 Mantener `AppError.UserMessage = descriptor.UserMessage`.
- [x] 4.5 Mantener codigos de error existentes sin renombrarlos.
- [x] 4.6 Implementar fallback seguro para descriptor inexistente o datos inconsistentes.

## 5. Sanitization

- [x] 5.1 Redactar rutas Windows, Linux y UNC.
- [x] 5.2 Redactar SQL, passwords, bearer tokens, cookies y connection strings.
- [x] 5.3 Redactar stack traces, saltos de linea y mensajes excesivos.
- [x] 5.4 Agregar pruebas para sourceMessage seguro y sourceMessage sensible.

## 6. AppSettings Scope

- [x] 6.1 Revisar `DocuArchi.Api/appsettings.Development.json`.
- [x] 6.2 Revertir cambios de `DELETE_STORAGE_ENGINE_V2` o `CleanupIntervalMinutes` si no pertenecen al alcance.
- [x] 6.3 Si algun cambio de appsettings se conserva, documentar motivo, riesgo y validacion.

## 7. Tests

- [x] 7.1 Agregar o actualizar tests de contrato MVC para `400`, `404`, `409`, `500`.
- [x] 7.2 Agregar tests de envelope `AppResponses`: `meta`, `requestId`, `code`, `errors`, `userMessage`.
- [x] 7.3 Agregar tests de factory para `BuildFromRestriction`, `BuildFromTransaction`, codigo desconocido y sanitizacion.
- [x] 7.4 Agregar prueba de desacoplamiento para la normalizacion de errores DELETE en `MiApp.Services`.
- [x] 7.5 No modificar tests solo para hacer pasar una regresion.

## 8. Build and Validation

- [x] 8.1 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [x] 8.2 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [x] 8.3 Ejecutar `dotnet build DocuArchiCore.sln --no-restore`.
- [x] 8.4 Ejecutar tests focalizados: `DeleteDocumentoControllerTests`, `EliminarDocumentoUseCaseTests`, `StorageDelete*`, `StorageAnexoRespuestaErrorTests`.
- [x] 8.5 Reportar passed/failed/skipped/warnings y fallos no relacionados.

## 9. Documentation

- [x] 9.1 Crear `Docs/Architecture/MultiRepo/SCRUM-258-Normalizacion-Errores-Delete-Fix.md`.
- [x] 9.2 Documentar causa raiz, contrato MVC, contrato HTTP, Clean Architecture, sanitizacion y appsettings.
- [x] 9.3 Actualizar `sync.md` con PRs reales por repo cuando existan.

## Validation Notes

- `openspec.cmd validate scrum-258-normalizacion-errores-eliminar-documento --strict`: passed. PostHog telemetry failed by restricted network after validation.
- `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore -p:UseSharedCompilation=false -m:1`: passed, 0 warnings, 0 errors.
- `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore -p:UseSharedCompilation=false -m:1`: passed, 0 warnings, 0 errors.
- `dotnet build DocuArchiCore.sln --no-restore -p:UseSharedCompilation=false -m:1`: passed, 1 existing NU1510 warning in `DocuArchiCore.csproj`.
- `dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore -p:UseSharedCompilation=false -m:1`: passed, 23 existing test/nullability warnings.
- `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~DeleteDocumentoControllerTests|FullyQualifiedName~DeleteErrorResponseFactoryTests|FullyQualifiedName~EliminarDocumentoUseCaseTests"`: passed, 39/39.
- `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~StorageAnexoRespuestaErrorTests"`: failed, 1/10. Existing unrelated failure in `Catalog_ShouldExposeAllRequiredCodes`: expected only `STORAGE_ANEXO_RESPUESTA_*`, actual also includes `DELETE_RESPONSE_ATTACHMENT_*`.
- E2E real con `Tools/e2e-agent` y API local `https://localhost:7101` levantada con `FeatureFlags__DELETE_STORAGE_ENGINE_V2=true`:
  - `idAlmacen=15546`, `sourceModule=PRODUCCION`: passed, HTTP `409`, `DELETE_RADICADO_INVENTORY_BLOCKED`, contrato valido.
  - `idAlmacen=16174`, `sourceModule=DOCUARCHI`: passed, HTTP `409`, `DELETE_WORKFLOW_BLOCKED`, contrato valido.
  - `idAlmacen=16132555`, `sourceModule=PRODUCCION`: passed, HTTP `404`, `DELETE_NOT_FOUND`, contrato valido.
  - `idAlmacen=16174`, `sourceModule=WORKFLOW`: passed, HTTP `409`, `DELETE_WORKFLOW_BLOCKED`, mensaje real "Documento principal workflow sin documento sustituto. Eliminación bloqueada.", contrato valido.
