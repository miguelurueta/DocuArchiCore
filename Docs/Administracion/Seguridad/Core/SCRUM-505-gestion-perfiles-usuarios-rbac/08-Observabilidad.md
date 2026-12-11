# Observabilidad SCRUM-505

La fábrica existente `RbacErrorResponseFactory.CrearRespuestaErrorAdministrativoRbac` proyecta el error y emite el log estructurado. Las acciones transportan `HttpContext.TraceIdentifier`; `meta.RequestId` corresponde a la petición actual, también al reproducir un resultado histórico. Si la correlación recibida por la fábrica es inválida, genera una segura antes de responder y registrar.

| Campo | Respuesta/log | Uso |
|---|---|---|
| requestId | meta.RequestId / RequestId del log | Correlacionar petición y diagnóstico |
| fase | meta.Metadata.Stage / stage | Distinguir identidad, autorización, validación, concurrencia, persistencia o commit según la causa acreditada |
| operación | meta.Metadata.Operation / operation | Identificar el punto de fallo mediante vocabulario controlado |
| código | errors[].Code y message / errorCode | Contrato funcional estable |
| detalle técnico | TechnicalCode y TechnicalDetail | Causa disponible sanitizada, sin texto crudo de proveedor |
| estado y duración | meta.Status / metaStatus y durationMs | Resultado del fallo y duración observada |
| actor | usuarioId del log cuando está resuelto | Diagnóstico interno del actor acreditado |

El log usa una plantilla con campos seguros; no serializa la excepción original. La cadena de causa permanece interna. El diagnóstico público puede incluir indicadores de commit/rollback cuando están disponibles; `CommitAttempted=true` y `CommitConfirmed=false` tienen prioridad y se presentan como resultado incierto, nunca rollback garantizado.

No registrar tokens, conexiones, SQL, rutas locales, cuerpos, motivos, claves de idempotencia ni el snapshot de personas. La proyección usa causas cerradas antes de cualquier límite; una causa desconocida mantiene fallback y no inventa precisión. Production conserva el diagnóstico seguro en la respuesta HTTP.

Las pruebas `RbacDiagnosticoTests`, `RbacValidacionGestionPerfilesTests` y `RbacMetadatosYOpenApiTests` observan respuesta serializada, privacidad y correlación con logs; el fixture comprueba causa de proveedor, rollback e incertidumbre. [Evidencia](07-Pruebas.md). No se declara instrumentación de éxito por cada método ni cambios de observabilidad frontend.
