## Context

- Jira issue key: `SCRUM-258`
- Jira summary: `NORMALIZACION-ERRORES-ELIMINAR-DOCUMENTO`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-258
- Coordinator change: `openspec/changes/scrum-258-normalizacion-errores-eliminar-documento/`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md`

## Problem Statement

El flujo `EliminarDocumento` esta introduciendo una normalizacion de errores centralizada, pero la implementacion debe corregirse antes de publicar porque puede romper contratos existentes:

1. `StatusCode(400, response)` produce `ObjectResult`; el contrato MVC vigente espera `BadRequestObjectResult`.
2. `DeleteErrorCatalog` no debe acoplar `MiApp.Services` a `Microsoft.AspNetCore.Http`.
3. `DeleteErrorResponseFactory` no debe ignorar `sourceMessage`; debe preservarlo de forma sanitizada para diagnostico tecnico.
4. Cambios de `appsettings.Development.json` relacionados con `DELETE_STORAGE_ENGINE_V2` no pertenecen al refactor de errores salvo justificacion explicita.

La regla principal es no asumir que los tests estan equivocados. Primero se debe determinar el contrato vigente, la intencion del cambio y si hay regresion real.

## Current Contract

El contrato HTTP/MVC oficial para `DeleteDocumentoController` debe mantenerse:

| HTTP status | Resultado MVC esperado |
| --- | --- |
| 400 | `BadRequestObjectResult` |
| 404 | `NotFoundObjectResult` |
| 403 | `ObjectResult` con `StatusCode = 403` |
| 409 | `ObjectResult` con `StatusCode = 409` |
| 500 | `ObjectResult` con `StatusCode = 500` |

El envelope `AppResponses<StorageDeleteResult?>` debe conservar:

- `meta`
- `meta.status`
- `requestId`
- `code`
- `errors`
- `userMessage`
- compatibilidad frontend/E2E

## Architecture Decision

La normalizacion se divide por capa:

### DocuArchi.Api

Responsable de HTTP/MVC:

- mapear status code a `ActionResult`;
- preservar tipos MVC especificos (`BadRequest`, `NotFound`);
- contener `DeleteHttpResultMapper` o helper equivalente;
- evitar switches repetidos en controllers.

### MiApp.Services

Responsable de contrato de aplicacion:

- construir `AppResponses<StorageDeleteResult?>`;
- seleccionar descriptor de error;
- preservar y sanitizar `sourceMessage`;
- no depender de `Microsoft.AspNetCore.Http`;
- no retornar tipos MVC.

### MiApp.Repository, MiApp.DTOs, MiApp.Models

No deben cambiar salvo que la implementacion demuestre una dependencia real. Cualquier cambio en estos repos debe justificarse en `sync.md` y en el reporte final.

## HTTP Mapper

Crear en `DocuArchi.Api`:

```text
DeleteHttpResultMapper
```

Responsabilidad:

```text
statusCode + AppResponses<StorageDeleteResult?> -> ActionResult<AppResponses<StorageDeleteResult?>>
```

Reglas:

- `400` debe usar `BadRequest(response)`.
- `404` debe usar `NotFound(response)`.
- `403`, `409`, `500` pueden usar `StatusCode(statusCode, response)`.
- status code desconocido debe caer en `StatusCode(500, response)` o fallback documentado.
- El controller no debe duplicar switches de mapeo.

## Clean Architecture Boundary

`MiApp.Services` no debe depender de:

```text
Microsoft.AspNetCore.Http
Microsoft.AspNetCore.Mvc
DocuArchi.Api
```

Opciones permitidas:

- `DeleteErrorDescriptor.HttpStatus` como entero simple.
- Constantes locales propias sin referencia a ASP.NET Core.
- Mapper HTTP exclusivo en API.

Opcion preferida:

```text
Services produce status code entero + AppResponses.
API decide el ActionResult MVC.
```

## Error Descriptor Contract

`DeleteErrorDescriptor` debe conservar o exponer:

- `MetaStatus`
- `Type`
- `Code`
- `TechnicalMessage`
- `UserMessage`
- status HTTP como entero si aplica

Codigos que no se deben renombrar:

- `DELETE_RUNTIME_INVALID`
- `DELETE_NOT_FOUND`
- `DELETE_FORBIDDEN_OWNER`
- `DELETE_RADICADO_INVENTORY_BLOCKED`
- `DELETE_ALREADY_REMOVED`
- `DELETE_DB_MUTATION_FAILED`
- `DELETE_PHYSICAL_FAILED`
- `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED`
- `DELETE_RESPONSE_ATTACHMENT_INCONSISTENT`

## Message and Sanitization Rules

`AppError.UserMessage`:

```text
Siempre descriptor.UserMessage.
```

`AppError.Message`:

```text
Si sourceMessage existe: Sanitize(sourceMessage)
Si no existe: descriptor.TechnicalMessage
Si no existe TechnicalMessage: descriptor.UserMessage
```

`Sanitize` debe remover o redactar:

- rutas Windows;
- rutas Linux;
- rutas UNC;
- SQL;
- passwords;
- bearer tokens;
- cookies;
- connection strings;
- stack traces;
- saltos de linea;
- mensajes excesivos.

No se deben exponer secretos ni paths internos.

## Runtime Validation

La factory debe tolerar:

- `code` null o vacio;
- descriptor inexistente;
- `requestId` null o vacio;
- `meta` null;
- `meta.status` vacio;
- `errors` null;
- `response` null;
- `sourceMessage` null;
- `sourceMessage` excesivo;
- descriptor inconsistente.

Fallback esperado:

```text
DEL-INT-UNEXPECTED
```

o codigo equivalente existente si ya hay una convencion vigente. Si se usa otro fallback, documentarlo.

## AppSettings Decision

Revisar cambios en:

```text
DocuArchi.Api/appsettings.Development.json
```

Regla:

- Si `DELETE_STORAGE_ENGINE_V2` o `CleanupIntervalMinutes` no son necesarios para normalizacion de errores, no deben incluirse en este cambio.
- Si son necesarios por una prueba o dependencia real, documentar motivo, riesgo y validacion.

## Testing Strategy

### Controller Contract Tests

Validar:

- `400 -> BadRequestObjectResult`
- `404 -> NotFoundObjectResult`
- `409 -> ObjectResult StatusCode = 409`
- `500 -> ObjectResult StatusCode = 500`
- envelope `AppResponses` intacto
- `meta`, `requestId`, `code`, `errors`, `userMessage`

### Factory Tests

Validar:

- ruta Windows sanitizada;
- ruta Linux/UNC sanitizada;
- SQL sanitizado;
- token sanitizado;
- password sanitizada;
- requestId preservado;
- codigo desconocido;
- `BuildFromRestriction`;
- `BuildFromTransaction`;
- `sourceMessage` preservado cuando es seguro;
- `sourceMessage` sanitizado cuando contiene datos sensibles.

### Boundary Tests

Validar:

```text
MiApp.Services.csproj no requiere Microsoft.AspNetCore.Http
MiApp.Services.csproj no requiere Microsoft.AspNetCore.Mvc
```

### Regression Tests

Ejecutar o justificar:

- `DeleteDocumentoControllerTests`
- `EliminarDocumentoUseCaseTests`
- `StorageDelete*`
- `StorageAnexoRespuestaErrorTests`

## Build Strategy

Ejecutar:

```powershell
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet build DocuArchiCore.sln --no-restore
```

Reportar:

- passed;
- failed;
- warnings;
- nuevos warnings;
- fallos no relacionados.

## Documentation

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-258-Normalizacion-Errores-Delete-Fix.md
```

Debe incluir:

- causa raiz;
- regresion MVC identificada;
- contrato HTTP;
- contrato MVC;
- decision Clean Architecture;
- sanitizacion;
- compatibilidad frontend/E2E;
- decision sobre `appsettings.Development.json`;
- riesgos residuales.

## Risks

- Cambiar tests en lugar de corregir una regresion real.
- Exponer datos sensibles mediante `sourceMessage`.
- Introducir dependencia HTTP en `MiApp.Services`.
- Activar StorageEngineV2 accidentalmente.
- Romper contrato MVC consumido por pruebas o clientes existentes.
- Mezclar refactor de errores con cambios funcionales de borrado.
