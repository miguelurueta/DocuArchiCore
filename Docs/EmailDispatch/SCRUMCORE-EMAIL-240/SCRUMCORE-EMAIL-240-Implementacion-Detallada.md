# SCRUMCORE-EMAIL-240 Implementacion Detallada

## DTOs Core

Ruta base: `MiApp.DTOs/DTOs/Email/Core/`.

- `SolicitudEnvioCorreoDto`
- `RespuestaEnvioCorreoDto`
- `CorreoDestinatarioDto`
- `TrazabilidadCorreoReferenciaDto`

## DTOs Especializados

Ruta base: `MiApp.DTOs/DTOs/Email/`.

- `Queue/EmailQueueMessageV1`
- `Dlq/SolicitudReprocesoDlqCorreoDto`
- `Dlq/RespuestaReprocesoDlqCorreoDto`
- `Dlq/ConsultaDlqCorreoDto`
- `Dlq/ResultadoConsultaDlqCorreoDto`
- `Webhook/AzureEventGridEmailEventDto`
- `Webhook/AzureEventGridEmailDataDto`
- `Webhook/CertimailWebhookEventDto`
- `Webhook/CertimailEvidenceDto`
- `Webhook/ResultadoWebhookCorreoDto`
- `Evidencia/CertimailEvidenceDto`
- `Evidencia/ResultadoEvidenciaCorreoDto`
- `Evidencia/EstadoEvidenciaCorreoDto`

## Modelos

Ruta base: `MiApp.Models/Models/Email/`.

- `RaEmailProveedor`
- `RaEmailTipoEnvio`
- `RaEmailEstadoCatalogo`
- `RaEmailProceso`
- `RaEmailOutbox`
- `RaEmailIdempotencia`
- `RaEmailEstado`
- `RaEmailDlq`
- `RaEmailEvidenciaCertificada`

Cada modelo usa `[Table]`, `[Key]` y `[Column]`. No contiene logica de negocio ni SQL ejecutable.

## Reglas funcionales

- `NumeroRadicado` es obligatorio para procesos documentales como radicacion y respuesta de correspondencia.
- Workflow usa `ID_TAREA_WF` como referencia principal.
- `ReferenciaFuncional` debe poblarse siempre que sea posible.
- Todas las fechas se modelan como UTC.
- No se almacenan secretos, tokens, passwords ni access keys.

## No alcance

- No se crean tablas MySQL.
- No se agregan migrations.
- No se implementan repositorios, services, controllers, workers ni providers.
