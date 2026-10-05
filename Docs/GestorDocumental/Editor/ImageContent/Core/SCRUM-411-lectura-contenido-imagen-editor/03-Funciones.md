# SCRUM-411 — Funciones

> Resumen conservado por compatibilidad. Las firmas y helpers completos están en `04-Funciones.md` y `10-Inventario-Tecnico.md`.

## `SolicitaEditorImageContentController.GetContent`

- Ruta/namespace: `DocuArchi.Api.Controllers.GestorDocumental.Editor`.
- Parámetros: `imageUid` desde route y `CancellationToken` de la solicitud.
- Dependencias: `IClaimValidationService`, `IServiceSolicitaEditorImageContent`, logger.
- Retorno: `FileContentResult`, `304` o error `AppResponses<object?>`.
- Responsabilidad: claim, traducción HTTP, headers, ETag y log final; no contiene SQL ni reglas de storage.

## `ServiceSolicitaEditorImageContent.GetAsync`

- Ruta/namespace: `MiApp.Services.Service.GestorDocumental.Editor`.
- Parámetros: UID, alias confiable y cancelación.
- Retorno: `EditorImageContentResult` con estado tipado.
- Responsabilidad: normalización GUID, disponibilidad, storage DB, MIME, bytes y tamaño real.
- Errores: ValidationError, NotFound, UnsupportedStorage, IntegrityError o InfrastructureError.

## `SolicitaEditorImageContentRepository.GetActiveByUidAsync`

- Ruta/namespace: `MiApp.Repository.Repositorio.GestorDocumental.Editor`.
- Parámetros: UID normalizado, alias confiable y cancelación.
- Retorno: `EditorImageContentRepositoryResult`.
- Responsabilidad: consulta parametrizada focal y distinción entre cero, una, duplicidad y fallo del engine.

## `EditorImageContentErrorResponseFactory`

- Construye errores públicos con Code/UserMessage/requestId/meta.status.
- Sanitiza detalle técnico antes de log; nunca incorpora el detalle al envelope público.
