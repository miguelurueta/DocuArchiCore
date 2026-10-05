# SCRUM-411 — Funciones verificadas

El inventario tabular completo está en `10-Inventario-Tecnico.md`. Esta sección describe el flujo ejecutable principal.

Para cada función, el inventario documenta: **Ruta**, **Firma**, **Responsabilidad**, **Parametros**, **Retorno**, **Errores**, **Dependencias**, **Observabilidad** y **Pruebas**. Las secciones siguientes resumen las firmas centrales; los helpers privados están desglosados individualmente en la tabla canónica.

## `SolicitaEditorImageContentController.GetContent`

- Firma compilada: `Task<IActionResult> GetContent(string imageUid, CancellationToken cancellationToken)`.
- Valida el claim `defaulalias`, invoca el service, aplica headers, compara ETag y traduce código funcional a HTTP.
- Retorna `FileContentResult`, `StatusCodeResult(304)` u `ObjectResult` con `AppResponses<object?>`.
- Helpers privados reales: `Error`, `LogOutcome` y `SetSecurityHeaders`.

## `IServiceSolicitaEditorImageContent.GetAsync` / implementación

- Firma: `Task<EditorImageContentResult> GetAsync(string? imageUid, string? defaultDbAlias, CancellationToken cancellationToken)`.
- `TryNormalizeUid(string?, out string)` acepta cualquier representación que `Guid.TryParse` reconozca y produce formato `N` minúsculo.
- `HashUid(string?)` produce los primeros 12 caracteres hexadecimales minúsculos de SHA-256 sólo para logs.
- El helper privado `Error(EditorImageContentStatus, string)` crea resultados sin bytes.

## `ISolicitaEditorImageContentRepository.GetActiveByUidAsync` / implementación

- Firma: `Task<EditorImageContentRepositoryResult> GetActiveByUidAsync(string imageUid, string defaultDbAlias, CancellationToken cancellationToken)`.
- Invoca `IDapperCrudEngine.GetAllAsync<RaEditorDocumentImage>(QueryOptions)` y clasifica cero, una o múltiples filas.
- Propaga `OperationCanceledException`; convierte las demás excepciones a `InfrastructureError` con detalle técnico interno.

## Errores

- `EditorImageContentErrorDescriptors.Resolve(string?)` resuelve un descriptor o usa `ReadFailed` como fallback.
- `EditorImageContentErrorResponseFactory.Build<T>(string, string?)` construye el envelope público.
- `ResolveHttpStatus`, `EnsureRequestId` y `Sanitize` soportan el controller y el logging.
- `SensitiveTechnicalDetail()` es generado por `GeneratedRegex` y no es API pública.

## Composición

- `AddGestorDocumental(IServiceCollection, IConfiguration)` invoca el helper privado `AddEditorImageContent(IServiceCollection)`.
- Se registran scoped `ISolicitaEditorImageContentRepository → SolicitaEditorImageContentRepository` e `IServiceSolicitaEditorImageContent → ServiceSolicitaEditorImageContent`.
