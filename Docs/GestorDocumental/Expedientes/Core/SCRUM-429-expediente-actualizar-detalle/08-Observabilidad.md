# Observabilidad

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada en main con CI verificado; despliegue no certificado. El archivo y Jira siguen el flujo nativo.

El fallo conserva `message=EXPEDIENTE_READ_FAILED`, `errors[].Code` y el mensaje comprensible `errors[].UserMessage`. Metadata contiene Stage, Operation, TechnicalCode y TechnicalDetail. El log registra además DurationMs, ErrorCode, MetaStatus y UsuarioId solo si pudo resolverse. La resolución del usuario es contexto diagnóstico y no sustituye la causa principal.

Las excepciones permanecen internas: Repository conserva Cause y ErrorMessage disponible. Services usa contexto conocido y clasificación numérica del proveedor. Construye texto desde vocabulario controlado antes del máximo de 300 caracteres. No serializa ni pasa ex al logger; no incluye SQL, rutas, conexión, stack ni payload. Un ErrorMessage sin Cause no se interpreta por coincidencias de texto como error conocido.

La suite HTTP usa Production sin Console y comprueba respuesta/log por un provider capturado explícito; el E2E completo captura el proveedor JSON Console existente y verifica RequestId idéntico. Son comprobaciones distintas.

Fallo SQL real: RequestId `0HNPG8V9TGIFT:00000001`. Respuesta y evento de ese mismo escenario están en [live-detail.json](evidencias/implementacion/live-detail.json). Los tests con secretos anidados, posteriores al carácter 300, rutas y SQL están en ExpedienteDetailDiagnosticTests; [resultados](evidencias/implementacion/dotnet-results.json).

La revisión ERR-01..08 debe incorporarse en architecture-review.json con hashes reales de código, pruebas y resultados antes de publicación. El archivo de refinamiento no es evidencia de aprobación arquitectónica.

[Revisión ERR-01..08 ejecutada](../../../../../openspec/changes/archive/2026-10-22-scrum-429-expediente-actualizar-detalle/architecture-review.json): código, aserciones y evidencia inspeccionados; los hashes se ligan al snapshot funcional antes de publicar.
