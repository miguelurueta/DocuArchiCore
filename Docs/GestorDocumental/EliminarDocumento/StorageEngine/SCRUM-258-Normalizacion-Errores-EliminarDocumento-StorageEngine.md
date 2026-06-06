# SCRUM-258 - Normalizacion de errores de EliminarDocumento StorageEngine

## Identificacion

- Jira: `SCRUM-258`
- OpenSpec change: `openspec/changes/scrum-258-normalizacion-errores-eliminar-documento`
- Alcance funcional: normalizacion de errores del endpoint `EliminarDocumento` para StorageEngine Delete.
- Endpoint: `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete={nombreGabinete}&sourceModule={sourceModule}`
- Repos impactados con codigo: `DocuArchi.Api`, `MiApp.Services`.
- Repo coordinador y pruebas: `DocuArchiCore`.
- Sin cambio de ruta, verbo HTTP, permisos, workflow, persistencia, DTOs publicos ni modelo de dominio.
- Sin activar `DELETE_STORAGE_ENGINE_V2`.

## Resumen ejecutivo

SCRUM-258 corrige una regresion tecnica en la forma como el endpoint de eliminacion documental devolvia errores normalizados. El contrato `AppResponses<T>` se preserva, pero se ajusta la frontera de responsabilidad:

- `MiApp.Services` construye errores normalizados de aplicacion, sin depender de MVC.
- `DocuArchi.Api` traduce el status HTTP del error a tipos concretos de ASP.NET MVC.
- `DeleteDocumentoController` vuelve a entregar `BadRequestObjectResult` para `400` y `NotFoundObjectResult` para `404`.
- `403`, `409` y `500` conservan `ObjectResult` con `StatusCode` explicito.
- `AppError.Message` preserva el detalle tecnico seguro, sanitizado.
- `AppError.UserMessage` conserva siempre el mensaje de usuario definido por catalogo.

## Problema corregido

La normalizacion previa de errores habia mezclado dos responsabilidades:

1. El catalogo/factory de errores, ubicado en `MiApp.Services`, conocia status HTTP desde el stack ASP.NET.
2. El controlador podia devolver errores usando `StatusCode(status, response)` de forma generica, incluso para `400` y `404`.

Ese enfoque rompia pruebas y contratos esperados por consumidores MVC:

| Caso | Comportamiento incorrecto | Riesgo |
|---|---|---|
| Validacion `400` | `ObjectResult` generico | Rompe pruebas, clientes o filtros que esperan `BadRequestObjectResult`. |
| No encontrado `404` | `ObjectResult` generico | Rompe pruebas, clientes o filtros que esperan `NotFoundObjectResult`. |
| Error de aplicacion | `UserMessage` podia igualarse al detalle tecnico | Riesgo de UX inconsistente y exposicion de detalle no orientado a usuario. |
| Servicios | Uso de conceptos MVC/HTTP concretos | Acoplamiento de capa de aplicacion a ASP.NET. |

## Decision de arquitectura

La decision implementada separa el contrato en tres niveles:

```text
MiApp.Services
  DeleteErrorCatalog
  DeleteErrorDescriptor
  DeleteErrorResponseFactory
        |
        | AppResponses<T?> + descriptor.HttpStatus entero
        v
DocuArchi.Api
  DeleteHttpResultMapper
        |
        | ActionResult<AppResponses<StorageDeleteResult?>>
        v
ASP.NET MVC
  BadRequestObjectResult / NotFoundObjectResult / ObjectResult
```

Regla final:

- `MiApp.Services` puede conocer codigos HTTP como enteros de contrato, pero no debe depender de `Microsoft.AspNetCore.Http`, `Microsoft.AspNetCore.Mvc` ni `StatusCodes` para esta normalizacion.
- `DocuArchi.Api` es el unico responsable de convertir `400/404/403/409/500` en `ActionResult`.
- `DeleteDocumentoController` no debe duplicar switches de meta status; debe delegar al mapper HTTP.

## Artefactos tocados y creados

| Repo | Artefacto | Tipo | Cambio | Que mejora | Que corrige |
|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs` | Modificado | Usa `DeleteErrorResponseFactory` y `DeleteHttpResultMapper` para errores de validacion, feature flag, use case y excepciones. | Centraliza respuesta de error y evita switches duplicados. | `400` vuelve a `BadRequestObjectResult`; `404` vuelve a `NotFoundObjectResult`; se preservan `403/409/500`. |
| `DocuArchi.Api` | `Controllers/GestorDocumental/EliminarDocumento/DeleteHttpResultMapper.cs` | Creado | Mapper HTTP/MVC dedicado para `ActionResult<AppResponses<StorageDeleteResult?>>`. | La traduccion MVC queda en API, no en Services. | Elimina regresion de tipos MVC concretos para `400/404`. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs` | Modificado | Reemplaza mapeos privados por `DeleteErrorResponseFactory.BuildFromRestriction`, `BuildFromTransaction` y `Build`. | Reduce duplicacion y unifica envelope de errores. | Evita divergencia entre errores de restricciones, transaccion y excepciones. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorDescriptor.cs` | Creado | Descriptor canonico por codigo: `Code`, `Type`, `Phase`, `TechnicalMessage`, `UserMessage`, `ProbableCause`, `SuggestedAction`, `HttpStatus`, `MetaStatus`. | Hace explicito el contrato operativo de cada error. | Evita reglas dispersas para status, causa y accion recomendada. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorCatalog.cs` | Creado/Ajustado | Catalogo completo de codigos DELETE con HTTP como entero. | Fuente unica para status/meta/mensajes de DELETE. | Quita dependencia a `Microsoft.AspNetCore.Http.StatusCodes` en la normalizacion DELETE. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorResponseFactory.cs` | Creado/Ajustado | Construye `AppResponses<T?>`, preserva `sourceMessage` sanitizado y genera fallback seguro. | Consistencia de envelope y sanitizacion centralizada. | Corrige perdida de detalle tecnico seguro en `AppError.Message`. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/DeleteDocumentoControllerTests.cs` | Modificado | Agrega cobertura para `404`, `409`, `500` y conserva `400`. | Bloquea regresiones MVC. | Detecta si `BadRequestObjectResult` o `NotFoundObjectResult` vuelven a degradarse. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/DeleteErrorResponseFactoryTests.cs` | Creado | Prueba sourceMessage seguro, sanitizacion sensible, fallback, restriction/transaction y boundary sin MVC. | Cubre la nueva unidad de normalizacion. | Detecta exposicion de paths, SQL, tokens y referencias ASP.NET en errores DELETE. |
| `DocuArchiCore` | `openspec/changes/scrum-258-normalizacion-errores-eliminar-documento/*` | Modificado | Proposal, design, specs, tasks y sync refinados. | Trazabilidad del cambio. | Evita que el alcance se confunda con feature flags o StorageEngineV2. |
| `DocuArchiCore` | `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-258-Normalizacion-Errores-EliminarDocumento-StorageEngine.md` | Creado | Documento tecnico funcional del cambio. | Deja evidencia para mantenimiento y soporte. | Evita perdida de contexto de la refactorizacion. |
| `DocuArchiCore` | `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/*` | Actualizado | Arquitectura final ajustada a mapper/factory/catalogo. | Mantiene la arquitectura final alineada con codigo real. | Corrige documentacion obsoleta que ubicaba mapeo/sanitizacion dentro del UseCase. |

## Contrato HTTP final

| Error funcional | Codigo representativo | `meta.status` | HTTP | Resultado MVC esperado |
|---|---|---|---|---|
| Request/contexto invalido | `DELETE_RUNTIME_INVALID` | `validation` | `400` | `BadRequestObjectResult` |
| Feature deshabilitado | `DELETE_FEATURE_DISABLED` | `feature_disabled` | `400` | `BadRequestObjectResult` |
| Documento no encontrado | `DELETE_NOT_FOUND` | `not_found` | `404` | `NotFoundObjectResult` |
| Sin permisos | `DELETE_FORBIDDEN_OWNER` | `forbidden` | `403` | `ObjectResult` con `StatusCode = 403` |
| Bloqueo funcional | `DELETE_WORKFLOW_BLOCKED`, `DELETE_ALREADY_REMOVED`, `DELETE_EXPEDIENTE_BLOCKED` | `business` | `409` | `ObjectResult` con `StatusCode = 409` |
| Error tecnico | `DELETE_DB_MUTATION_FAILED`, `DELETE_PHYSICAL_FAILED`, `DEL-INT-UNEXPECTED` | `error` | `500` | `ObjectResult` con `StatusCode = 500` |

## Detalle por componente

### `DeleteDocumentoController`

Ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\EliminarDocumento\DeleteDocumentoController.cs
```

Responsabilidades despues de SCRUM-258:

- Validar parametros de entrada: `idAlmacen`, `nombreGabinete`, `sourceModule`.
- Validar claims requeridos: `defaulalias`, `usuarioid`, `defaulaliaswf`.
- Validar feature flag sin activar StorageEngineV2.
- Construir `StorageDeleteRequest`.
- Delegar ejecucion a `IEliminarDocumentoUseCase`.
- Mapear respuestas fallidas a HTTP/MVC usando `DeleteHttpResultMapper`.

Cambios relevantes:

- `nombreGabinete` y `sourceModule` se tratan como nullable en parametros para validacion controlada.
- Validaciones tempranas ya no construyen envelopes manuales inconsistentes; usan `DeleteErrorResponseFactory.Build`.
- Excepciones de seguridad y excepciones no controladas usan codigos catalogados.
- `MapErrorResult` resuelve el primer `AppError.Code` y delega al mapper.

### `DeleteHttpResultMapper`

Ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestorDocumental\EliminarDocumento\DeleteHttpResultMapper.cs
```

Contrato:

```csharp
internal static ActionResult<AppResponses<StorageDeleteResult?>> Map(
    ControllerBase controller,
    int statusCode,
    AppResponses<StorageDeleteResult?> response)
```

Reglas:

- `400` -> `controller.BadRequest(response)`
- `404` -> `controller.NotFound(response)`
- otros -> `controller.StatusCode(statusCode, response)`

Esta clase existe para que la capa API sea la frontera MVC. No debe moverse a `MiApp.Services`.

### `EliminarDocumentoUseCase`

Ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\EliminarDocumentoUseCase.cs
```

Antes de SCRUM-258 tenia mapeos privados:

- `MapRestrictionBlocked`
- `MapTransactionError`
- `Validation`
- `SanitizeTechnicalMessage`

Despues de SCRUM-258:

- Request nulo -> `DeleteErrorResponseFactory.Build`.
- Restricciones bloqueadas -> `DeleteErrorResponseFactory.BuildFromRestriction`.
- Transaccion fallida -> `DeleteErrorResponseFactory.BuildFromTransaction`.
- Excepcion no controlada -> `DeleteErrorResponseFactory.Build`.

Impacto:

- El UseCase deja de ser propietario de catalogo/status/sanitizacion.
- El UseCase conserva la orquestacion de aplicacion.
- El envelope `AppResponses<StorageDeleteResult?>` queda uniforme para restricciones, transacciones y excepciones.

### `DeleteErrorDescriptor`

Ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Errors\DeleteErrorDescriptor.cs
```

Campos:

| Campo | Uso |
|---|---|
| `Code` | Codigo estable para frontend, soporte y logs. |
| `Type` | Clasificacion `Validation`, `Business`, `Security`, `Infrastructure`, `Exception`, etc. |
| `Phase` | Campo/fase por defecto cuando no hay field explicito. |
| `TechnicalMessage` | Mensaje tecnico base, sin datos sensibles. |
| `UserMessage` | Mensaje publico/funcional para usuario. |
| `ProbableCause` | Diagnostico para soporte. |
| `SuggestedAction` | Accion recomendada para resolver. |
| `HttpStatus` | Status HTTP como entero, sin dependencia ASP.NET. |
| `MetaStatus` | Valor de `response.meta.Status`. |

### `DeleteErrorCatalog`

Ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Errors\DeleteErrorCatalog.cs
```

Responsabilidades:

- Resolver codigos DELETE a descriptor.
- Resolver status HTTP por codigo.
- Mantener catalogo de codigos del flujo StorageEngine Delete.
- Usar enteros locales (`400`, `403`, `404`, `409`, `500`) en vez de `StatusCodes`.

Reglas de fallback:

- Codigo nulo, vacio o desconocido -> `DEL-INT-UNEXPECTED`.
- Descriptor inconsistente -> fallback seguro en factory.

### `DeleteErrorResponseFactory`

Ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Errors\DeleteErrorResponseFactory.cs
```

Metodos publicos:

| Metodo | Uso |
|---|---|
| `Build<T>` | Construye error normalizado desde codigo, requestId, field, detalle tecnico y data opcional. |
| `BuildFromRestriction<T>` | Convierte `StorageDeleteRestrictionResult` en `AppResponses<T?>`. |
| `BuildFromTransaction<T>` | Convierte `StorageDeleteTransactionResult` en `AppResponses<T?>`. |
| `ResolveHttpStatus` | Devuelve status HTTP entero desde el catalogo. |
| `EnsureRequestId` | Garantiza requestId no vacio. |
| `Sanitize` | Redacta detalle sensible antes de responder. |

Contrato de `AppError`:

| Campo | Regla SCRUM-258 |
|---|---|
| `Code` | Viene del descriptor resuelto. |
| `Type` | Viene del descriptor resuelto. |
| `Field` | Usa field explicito; si no existe usa `descriptor.Phase`. |
| `Message` | Usa `sourceMessage` sanitizado si existe; si no, `TechnicalMessage`. |
| `UserMessage` | Siempre `descriptor.UserMessage`. |

## Sanitizacion implementada

La sanitizacion centralizada evita exponer informacion operacional sensible en `response.message` y `errors[].Message`.

| Tipo de dato | Ejemplo conceptual | Resultado |
|---|---|---|
| Ruta Windows | `D:\storage\gabinete\archivo.pdf` | `[REDACTED_PATH]` |
| Ruta UNC | `\\server\share\archivo.pdf` | `[REDACTED_PATH]` |
| Ruta Linux | `/var/storage/archivo.pdf` | `[REDACTED_PATH]` |
| SQL | `SELECT ... FROM ...` | `[sql]` |
| Password/token/secret | `password=...`, `token=...` | clave con valor `[secret]` |
| Bearer token | `Bearer ey...` | `Bearer [secret]` |
| Stack trace | `at Namespace.Class.Method(...)` | `[stacktrace]` |
| Saltos de linea | `\r\n` | espacio |
| Mensaje largo | mas de 500 caracteres | truncado a 500 |

## AppSettings y feature flag

SCRUM-258 no habilita StorageEngineV2. La configuracion local debe permanecer asi:

```json
"DELETE_STORAGE_ENGINE_V2": false
```

Tambien queda fuera de alcance conservar `CleanupIntervalMinutes`, porque no participa en la normalizacion de errores del endpoint.

## Pruebas agregadas o actualizadas

### `DeleteDocumentoControllerTests`

Ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\DeleteDocumentoControllerTests.cs
```

Cobertura:

| Prueba | Verifica |
|---|---|
| `ShouldReturnBadRequest_WhenAliasClaimMissing` | `400` como `BadRequestObjectResult`. |
| `ShouldReturnBadRequest_WhenIdAlmacenIsInvalid` | Validacion normalizada con `meta.Status = validation`. |
| `ShouldReturnBadRequest_WhenNombreGabineteMissing` | Campo requerido normalizado. |
| `ShouldReturnBadRequest_WhenSourceModuleIsInvalid` | SourceModule invalido con `400`. |
| `ShouldReturnBadRequest_WhenFeatureToggleDisabled` | Feature flag deshabilitado con `400` y `feature_disabled`. |
| `ShouldReturnNotFound_WhenUseCaseReturnsNotFound` | `404` como `NotFoundObjectResult`. |
| `ShouldReturnConflictObjectResult_WhenUseCaseReturnsConflict` | `409` como `ObjectResult` con `StatusCode = 409`. |
| `ShouldReturnInternalServerErrorObjectResult_WhenUseCaseReturnsTechnicalError` | `500` como `ObjectResult` con `StatusCode = 500`. |

### `DeleteErrorResponseFactoryTests`

Ruta:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\DeleteErrorResponseFactoryTests.cs
```

Cobertura:

| Prueba | Verifica |
|---|---|
| `Build_ShouldPreserveSafeSourceMessageInAppErrorMessage` | `AppError.Message` conserva detalle tecnico seguro y `UserMessage` queda desde descriptor. |
| `Build_ShouldSanitizeSensitiveSourceMessage` | Redaccion de paths, SQL y bearer token. |
| `Build_ShouldFallbackSafelyForUnknownCode` | Codigo desconocido cae a `DEL-INT-UNEXPECTED` con requestId generado. |
| `BuildFromRestriction_ShouldPreserveRestrictionContract` | Restricciones bloqueadas preservan codigo, field, meta status y user message. |
| `BuildFromTransaction_ShouldPreserveTransactionCodeAndMessage` | Fallos transaccionales preservan codigo y detalle seguro. |
| `DeleteErrorNormalization_ShouldNotReferenceAspNetCoreHttpOrMvc` | La normalizacion DELETE en `MiApp.Services/Errors` no usa `Microsoft.AspNetCore.Http`, `Microsoft.AspNetCore.Mvc` ni `StatusCodes.` |

## Evidencia de validacion

Comandos ejecutados:

```powershell
openspec.cmd validate scrum-258-normalizacion-errores-eliminar-documento --strict
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore -p:UseSharedCompilation=false -m:1
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore -p:UseSharedCompilation=false -m:1
dotnet build DocuArchiCore.sln --no-restore -p:UseSharedCompilation=false -m:1
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore -p:UseSharedCompilation=false -m:1
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~DeleteDocumentoControllerTests|FullyQualifiedName~DeleteErrorResponseFactoryTests|FullyQualifiedName~EliminarDocumentoUseCaseTests"
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~StorageAnexoRespuestaErrorTests"
```

Resultado:

| Validacion | Resultado | Observacion |
|---|---|---|
| OpenSpec strict | Passed | PostHog fallo por red restringida despues de validar; no afecta el resultado. |
| `MiApp.Services` build | Passed | 0 warnings, 0 errores en build incremental final. |
| `DocuArchi.Api` build | Passed | 0 warnings, 0 errores en build incremental final. |
| `DocuArchiCore.sln` build | Passed | 1 warning NU1510 existente en `DocuArchiCore.csproj`. |
| Proyecto de tests build | Passed | 23 warnings existentes de nulabilidad/tests. |
| Tests focales SCRUM-258 | Passed | 39/39. |
| `StorageAnexoRespuestaErrorTests` | Failed no relacionado | `Catalog_ShouldExposeAllRequiredCodes` espera solo `STORAGE_ANEXO_RESPUESTA_*`, pero el catalogo actual tambien expone `DELETE_RESPONSE_ATTACHMENT_*`. |

## Evidencia E2E real local

Despues de la validacion unitaria se ejecuto una prueba E2E real contra API local con `Tools/e2e-agent`.

Condiciones:

- API: `DocuArchi.Api` en `https://localhost:7101`.
- Feature flag temporal de prueba: `FeatureFlags__DELETE_STORAGE_ENGINE_V2=true`.
- Gabinete: `Contabil`.
- Autenticacion: login real de `Tools/e2e-agent/config.local.json`.
- Politica destructiva del agente: `--allow-destructive`.

Comando base:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --config config.local.json --target eliminar-documento --input-file <fixture-temporal> --allow-destructive
```

Resultados observados:

| Escenario | `idAlmacen` | `sourceModule` | HTTP | Codigo | Mensaje real / interpretacion |
|---|---:|---|---:|---|---|
| Inventario/radicado bloqueado | `15546` | `PRODUCCION` | `409` | `DELETE_RADICADO_INVENTORY_BLOCKED` | Documento relacionado a inventario con radicado. Eliminacion bloqueada. |
| Workflow desde modulo incorrecto | `16174` | `DOCUARCHI` | `409` | `DELETE_WORKFLOW_BLOCKED` | Documento relacionado a workflow debe eliminarse desde modulo `WORKFLOW`. |
| Documento inexistente | `16132555` | `PRODUCCION` | `404` | `DELETE_NOT_FOUND` | No existe documento para el `idAlmacen` indicado. |
| Workflow dueño sin sustituto | `16174` | `WORKFLOW` | `409` | `DELETE_WORKFLOW_BLOCKED` | Documento principal workflow sin documento sustituto. Eliminacion bloqueada. |

Mensaje real completo capturado para el caso `WORKFLOW`:

```text
Delete blocked by active workflow: Documento principal workflow sin documento sustituto. Eliminación bloqueada. | code=DELETE_WORKFLOW_BLOCKED | requestId=fba23495f4624e9999f97693612234b4
```

Reportes:

| Escenario | Reporte |
|---|---|
| Inventario/radicado bloqueado | `Tools/e2e-agent/reports/api-e2e-auto-20260606T164755Z-eliminar-documento/api-e2e-auto-20260606T164755Z.summary.json` |
| Workflow desde modulo incorrecto | `Tools/e2e-agent/reports/api-e2e-auto-20260606T164802Z-eliminar-documento/api-e2e-auto-20260606T164802Z.summary.json` |
| Documento inexistente | `Tools/e2e-agent/reports/api-e2e-auto-20260606T164809Z-eliminar-documento/api-e2e-auto-20260606T164809Z.summary.json` |
| Workflow dueño sin sustituto | `Tools/e2e-agent/reports/api-e2e-auto-20260606T165120Z-eliminar-documento/api-e2e-auto-20260606T165120Z.summary.json` |

Nota operacional:

- Para alcanzar `404` y `409` reales fue obligatorio levantar la API con `FeatureFlags__DELETE_STORAGE_ENGINE_V2=true`; con el flag apagado todos los casos validos se detienen antes del use case con `DELETE_FEATURE_DISABLED`.
- El caso `15546` fue suministrado como ownership, pero el pipeline bloqueo antes por inventario/radicado. Esto confirma precedencia de reglas: gana la primera restriccion bloqueante.
- Los fixtures temporales de ejecucion se eliminaron y no forman parte del cambio versionado.

## Deuda tecnica remanente

| Deuda | Estado | Recomendacion |
|---|---|---|
| `MiApp.Services` tiene dependencias ASP.NET preexistentes fuera de `EliminarDocumento/Errors`. | Fuera de alcance SCRUM-258. | Tratar en prompt/ticket de boundary general Services/API. |
| `StorageAnexoRespuestaErrorTests.Catalog_ShouldExposeAllRequiredCodes` falla por mezcla de codigos `STORAGE_ANEXO_RESPUESTA_*` y `DELETE_RESPONSE_ATTACHMENT_*`. | No relacionado con SCRUM-258. | Crear ticket para separar catalogos o actualizar expectativa del test. |
| E2E destructivo exitoso/happy path no ejecutado. | Pendiente operacional. | Ejecutar solo con documento dummy eliminable y respaldo de filesystem/DB. |

## Criterios de aceptacion cubiertos

- `400` vuelve a ser `BadRequestObjectResult`.
- `404` vuelve a ser `NotFoundObjectResult`.
- `403`, `409`, `500` conservan status HTTP explicito.
- `MiApp.Services/EliminarDocumento/Errors` no depende de MVC/HTTP.
- `AppError.Message` conserva detalle seguro sanitizado.
- `AppError.UserMessage` queda controlado por catalogo.
- Codigos DELETE existentes no se renombran.
- `DELETE_STORAGE_ENGINE_V2` no se activa.
- Contrato base `AppResponses<T>` no cambia.
- La arquitectura final queda alineada con el nuevo boundary API/Services.
