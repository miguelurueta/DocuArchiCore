# Diagnóstico controlado del proveedor — 2026-11-14

El usuario confirmó que el dominio remitente está conectado al recurso ACS de la cadena de conexión y solicitó corregir la pérdida de tipo de excepción/estado HTTP. La confirmación se registra como información del operador; no se solicitó otra vez ni se ejecutó un nuevo envío.

## Cambio aplicado al proyecto principal

`MiApp.Services/Service/Email/Queue/ProcesadorMensajeCorreo.cs` captura ahora la excepción del proveedor en una variable y la proyecta mediante `EmailProviderFailureDiagnostic.FromException`. Conserva los constructores anteriores de 3 y 5 argumentos; agrega un constructor de 6 argumentos para recibir `ILogger<ProcesadorMensajeCorreo>`. La inyección de dependencias selecciona este constructor cuando las dependencias están registradas. Los constructores anteriores siguen conservando el diagnóstico persistido aunque no tengan logger.

La proyección está en `MiApp.Services/Service/Email/Queue/EmailProviderFailureDiagnostic.cs` y contiene exclusivamente:

| Campo | Origen permitido |
|---|---|
| Stage | Constante `provider_send`. |
| ExceptionType | Tipo exterior de una lista fija de clases conocidas; tipos desconocidos se representan como OtherException. |
| CauseType | Tipo conocido encontrado en la cadena interna; inspección acotada a 32 excepciones, incluyendo AggregateException. |
| HttpStatus | RequestFailedException.Status o HttpRequestException.StatusCode, únicamente entre 100 y 599. Sin respuesta HTTP verificable queda null. |
| SocketCode | Nombre de un valor definido de SocketError, si existe SocketException interna. |
| TransportCode | Nombre de un valor definido de WebExceptionStatus. |
| RequestId | Cabecera estándar x-ms-request-id de la respuesta Azure, únicamente si es un UUID válido. |

No se copian Exception.Message, StackTrace, Data, tipo arbitrario definido por el proveedor, ErrorCode remoto arbitrario, contenido de respuestas, SQL, rutas, destinatarios ni credenciales.

## Dónde queda disponible

1. En el caso de excepción del proveedor, `ra_email_outbox.error_code` sigue siendo EMAIL_PROVIDER_OUTCOME_UNKNOWN. `error_message` conserva el mensaje controlado anterior y agrega `Diagnostic=` con el JSON de la proyección. No requiere migración: se reutiliza la columna existente.
2. Log estructurado con EventId **24601 / EmailProviderFailure** y OutboxId numérico para correlacionar con la fila. El logger no recibe la excepción cruda. Un fallo del logger no impide la persistencia de cuarentena.
3. Si se cancela el token del handler durante el proveedor, se registra la misma proyección y se relanza la cancelación. Se conserva el comportamiento anterior de ENVIANDO para recuperación; no se introduce una escritura usando el token cancelado.

Ejemplo sintético de un proveedor que sí devuelve HTTP 403:

```json
{"Stage":"provider_send","ExceptionType":"RequestFailedException","CauseType":"RequestFailedException","HttpStatus":403,"SocketCode":null,"TransportCode":null,"RequestId":null}
```

Este ejemplo no identifica la excepción histórica de Outbox 1. Los datos ausentes de ese intento siguen sin poder reconstruirse retroactivamente.

## Comportamiento preservado

La excepción sigue llevando el correo a ENVIO_INCIERTO y requiere persistencia durable antes de autorizar DLQ. Se conserva Codigo=provider_outcome_unknown y Confirmar=false. Si falla la escritura de cuarentena no se autoriza DLQ ni ACK. Una redelivery del estado incierto no vuelve a llamar al proveedor. No se cambió el contrato HTTP, el modelo de persistencia, el presupuesto de reintentos ni la política de aceptación incierta de ACS.

No se inició la API/Worker, no se modificó el Outbox de la prueba real, no se retiró su mensaje de DLQ y no se borró el journal de protección.

## Validación

Suite final: **80 aprobadas, 0 fallidas, 0 omitidas**, incluidas 16 pruebas nuevas de diagnóstico y regresión de consumidor, incertidumbre, endurecimiento, configuración e inventario/diagramas SCRUM-246. Las excepciones del proveedor son simuladas; no representan un nuevo envío ni una entrega real. La exportación previa de firmas se usó solo para regenerar el inventario, no como prueba de comportamiento; la suite final se ejecutó sin esa bandera.

Casos nuevos: HTTP 400/401/403/429/500; HTTP ausente/inválido; excepción envuelta con HTTP y DNS; agregados y profundidad máxima; UUID de respuesta válido y canario rechazado; exclusión de secretos de logs/persistencia; selección del constructor con logger por DI; logger averiado; fallo de persistencia; cancelación; redelivery sin segunda llamada al proveedor. El diagnóstico persistido de los escenarios HTTP tiene longitud menor de 1024 caracteres.

API principal compilada: **0 errores, 23 advertencias existentes**. OpenSpec estricto y diff sin errores de espacios en los archivos revisados. No se ejecutó otra regresión MySQL porque no cambió SQL/esquema ni el repositorio.

[Resultados finales](Evidencias/provider-diagnostic/provider-diagnostic-final.trx) · [Manifiesto y hashes](Evidencias/provider-diagnostic/manifest.json).

Las tareas operativas pendientes no se cierran por mejorar el diagnóstico: 49 completas y 14 pendientes.
