# Prueba E2E HTTP del subsistema de correo

Ejecutada el 16 de noviembre de 2026. Resultado técnico satisfactorio; recepción y apertura en la bandeja pendientes de confirmación del usuario.

## Alcance real

HTTP sobre Kestrel local → controlador `ControladorCorreo` enlazado desde el proyecto API → `ServicioDespachoCorreo` → repositorio/MySQL local → Azure Service Bus real → `EmailDispatchWorkerHostedService` → ACS real.

El servidor del ensayo usa JWT firmado con una clave temporal exclusiva del proceso, validación de firma, emisor, audiencia y vencimiento. Usa `ClaimValidationService`, `CurrentUserService` y `HttpEmailAttachmentContextAccessor` reales. No ejecuta el arranque completo de DocuArchi.Api, el inicio de sesión ni el frontend. La identidad y fuente PDF son fixtures de pruebas; los servicios de negocio, persistencia, almacenamiento, antivirus, broker y proveedor son implementaciones reales. La preparación del PDF se realiza antes de la petición HTTP.

## Evidencia

| Comprobación | Resultado |
|---|---|
| Solicitud sin autenticación | HTTP 401 |
| Solicitud con JWT válido | HTTP 200 |
| CorrelationId y RequestId | Verificados |
| Repetición con la misma clave | Misma Outbox y MessageId |
| Filas Outbox de esta correlación | 1 |
| Outbox | 19, ENVIADO |
| Adjunto | Prueba-Adjuntos-DocuArchi.pdf, 714 bytes |
| Antivirus real y control de detección | Aprobados |
| Metadatos, hash y manifiesto persistidos | Verificados |
| Mensajes activos al finalizar | 0 |
| DLQ histórica | 2; conservada sin liquidar mensajes |
| Operación ACS | 2082d501-9e10-4ab9-9d87-78eafd3e05f4 |
| Estado ACS | Succeeded |
| Recepción/apertura por el usuario | Pendiente |

Asunto: **DocuArchi SCRUM-246 - Prueba E2E HTTP con adjunto PDF**.

[Resultado estructurado](Evidencias/http-e2e-local/result.json).

## Ejecución y protección frente a duplicados

La herramienta agrega `--run-local-http-e2e`, usando el perfil privado existente con `--config`. El diario exclusivo `.local/email-tests/http-e2e-attachment-journal.json` impide repetir el envío tras una ejecución o interrupción. No eliminarlo para reintentar. El ensayo verifica la base local y la cola de pruebas exclusiva antes de publicar; no activa adjuntos de negocio ni modifica la autenticación de la aplicación principal. No elimina archivos ni define una retención automática.

No se marcan completas las tareas de CI, reconstrucción multirrepositorio o despliegue mediante este resultado. GitHub Actions conserva el bloqueo de facturación informado anteriormente. La evidencia corresponde al código del entorno principal de pruebas; no sustituye una validación del conjunto de commits preparados para entrega.
