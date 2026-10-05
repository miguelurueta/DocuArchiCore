# SCRUM-411 — Funciones enterprise

## `SolicitaEditorImageContentController.GetContent`

- Ruta: `DocuArchi.Api/Controllers/GestorDocumental/Editor/SolicitaEditorImageContentController.cs`.
- Firma: `Task<IActionResult> GetContent(string imageUid, CancellationToken cancellationToken)`.
- Responsabilidad: autenticación empresarial, traducción HTTP, headers, ETag y log final.
- Parametros: UID route y cancelación del request; alias sólo desde claim.
- Retorno: `FileContentResult`, 304 o `AppResponses<object?>`.
- Errores: 400/404/409/500 catalogados; 401/403 por middleware/política.
- Dependencias: claim validation, service y logger.
- Observabilidad: requestId, usuarioId, hash UID, status, etapa y duración.
- Pruebas: contrato, claim, binario, headers, 304 y error.

## `ServiceSolicitaEditorImageContent.GetAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/Editor/ServiceSolicitaEditorImageContent.cs`.
- Firma: `Task<EditorImageContentResult> GetAsync(string? imageUid, string? defaultDbAlias, CancellationToken cancellationToken)`.
- Responsabilidad: normalizar y validar UID, storage, bytes, MIME y tamaño.
- Parametros: UID no confiable, alias confiable y cancelación.
- Retorno: estado tipado y bytes sólo en Success.
- Errores: validation/not-found/unsupported/integrity/infrastructure.
- Dependencias: repository y logger.
- Observabilidad: mismatch, duplicidad e infraestructura sanitizada.
- Pruebas: MIME, estados, tamaño, alias, cancelación.

## `SolicitaEditorImageContentRepository.GetActiveByUidAsync`

- Ruta: `MiApp.Repository/Repositorio/GestorDocumental/Editor/SolicitaEditorImageContentRepository.cs`.
- Firma: `Task<EditorImageContentRepositoryResult> GetActiveByUidAsync(string imageUid, string defaultDbAlias, CancellationToken cancellationToken)`.
- Responsabilidad: lectura focal sin mutación y detección de duplicados.
- Parametros: UID normalizado, alias empresarial y cancelación.
- Retorno: Success/NotFound/Duplicate/InfrastructureError.
- Errores: detalle técnico interno, nunca envelope HTTP.
- Dependencias: `IDapperCrudEngine`.
- Observabilidad: no registra payload; el service registra desenlace.
- Pruebas: QueryOptions, cero/una/dos filas, fallo y cancelación.

## `EditorImageContentErrorResponseFactory.Build`

- Ruta: `MiApp.Services/Service/GestorDocumental/Editor/EditorImageContentErrors.cs`.
- Firma: `AppResponses<T> Build<T>(string code, string? requestId)`.
- Responsabilidad: envelope público estable y seguro.
- Parametros: código funcional y requestId.
- Retorno: AppResponses sin datos.
- Errores: código desconocido cae en READ_FAILED.
- Dependencias: catálogo/descriptores.
- Observabilidad: `Sanitize` protege el detalle antes de log.
- Pruebas: unicidad, campos y patrones sensibles.
