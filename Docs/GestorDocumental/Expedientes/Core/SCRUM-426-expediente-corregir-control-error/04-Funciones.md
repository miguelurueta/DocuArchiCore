# Inventario técnico AS-BUILT — SCRUM-426

| Símbolo | Parámetros / retorno | Responsabilidad y verificación |
|---|---|---|
| `CrearExpedienteDiagnostic.From` | `Exception exception, string stage, string? operation` → `CrearExpedienteDiagnostic` | Proyecta contexto y causa disponibles a valores seguros; pruebas de proveedor, fallback y entradas hostiles. |
| `CrearExpedienteDiagnostic.ToMetadata` | sin argumentos → `Dictionary<string,object?>` | TechnicalCode/TechnicalDetail; Stage/Operation solo conocidos; flags secundarios solo verdaderos. |
| `ExpedienteWriteException` | operación, código, causa y compensación opcionales | Conserva causas en memoria; no es DTO ni servicio registrable. |
| `ExpedienteWriteException.ClassifyProviderCause` | `Exception` → `ExpedientePersistenceCause` | Recorre cadena principal y clasifica números MySQL conocidos en Repository. |
| `PreserveInitializationFailure` | `Exception principal, Action cleanup` → contexto interno | Frontera privada para preservar escritura temporal y limpieza fallida; sin abstracción global de filesystem. |
| `EnsureSuccess<T>` | `QueryResult<T>` → `void` | Retención conserva código exterior y causa interna; el consumidor compartido evita registrar esa cadena. |

`QueryResult.Cause` ya era interno; no se modifica el DTO público ni se introduce una dependencia de DI para estos valores puros. Las interfaces de servicio/repositorio y los marcadores CODE-REF existentes conservan sus firmas.
