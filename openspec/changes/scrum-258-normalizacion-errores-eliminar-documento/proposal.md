## Why

La normalizacion de errores de `EliminarDocumento` necesita estabilizarse antes de seguir ampliando StorageEngineV2 y los flujos de borrado.

La implementacion actual busca centralizar errores con `DeleteErrorCatalog`, `DeleteErrorDescriptor` y `DeleteErrorResponseFactory`, pero presenta riesgos de regresion:

- `StatusCode(400, response)` cambia el resultado MVC esperado de `BadRequestObjectResult` a `ObjectResult`.
- `MiApp.Services` puede quedar acoplado a `Microsoft.AspNetCore.Http`.
- `sourceMessage` puede perderse o exponerse sin sanitizacion suficiente.
- `appsettings.Development.json` puede mezclar feature flags de StorageEngineV2 con un refactor de errores.

El cambio debe corregir esas regresiones sin alterar el contrato funcional de eliminacion de documentos.

## What Changes

- Estabilizar el contrato HTTP/MVC de `DeleteDocumentoController`.
- Mantener `400 -> BadRequest(response)` y `404 -> NotFound(response)`.
- Centralizar el mapeo HTTP en `DocuArchi.Api`, no en `MiApp.Services`.
- Mantener `MiApp.Services` sin dependencia a ASP.NET Core HTTP.
- Preservar `AppResponses<StorageDeleteResult?>`, `meta`, `requestId`, `code`, `errors` y `userMessage`.
- Preservar y sanitizar `sourceMessage` para diagnostico tecnico seguro.
- Separar cualquier cambio de feature flag o StorageEngineV2 que no pertenezca al alcance.
- Agregar pruebas de contrato MVC, factory, sanitizacion y desacoplamiento.
- Documentar decisiones tecnicas y riesgos residuales.

## Non-Goals

- No activar `DELETE_STORAGE_ENGINE_V2`.
- No cambiar permisos, reglas de negocio ni workflow de borrado.
- No cambiar codigos de error existentes.
- No cambiar el contrato frontend/E2E salvo que se documente y apruebe explicitamente.
- No mover responsabilidades HTTP a `MiApp.Services`.
- No modificar tests solo para adaptar una regresion.

## Capabilities

### New Capabilities

- `delete-document-error-normalization`: Normalizacion estable y segura de errores para eliminar documento.

### Modified Capabilities

- `delete-document-http-contract`: Preservacion del contrato HTTP/MVC existente en `DeleteDocumentoController`.
- `delete-document-service-boundary`: Desacoplamiento de `MiApp.Services` respecto a ASP.NET Core HTTP.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-258
- OpenSpec change path: `openspec/changes/scrum-258-normalizacion-errores-eliminar-documento/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- Expected implementation repos:
  - `DocuArchi.Api`
  - `MiApp.Services`
- Expected no-code repos:
  - `MiApp.Repository`
  - `MiApp.DTOs`
  - `MiApp.Models`
  - `DocuArchiCore.Web`
