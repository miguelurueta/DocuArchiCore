# Modelo de requerimientos

## Objetivo
Exponer una entrada HTTP segura para solicitar el despacho.

## Actores
Cliente HTTP autorizado; `IServiceDespachoCorreo` como servicio interno; `IClaimValidationService` como validador de contexto.

## Precondiciones
Bearer valido, claim `defaulalias` presente y request JSON dentro del limite de 512000 bytes.

## Postcondiciones
El servicio recibe el alias del claim y el CancellationToken; el Controller devuelve un `AppResponses<RespuestaEnvioCorreoDto>`.

## Reglas
No SQL, Dapper, Repository directo, publicacion de cola ni envio de correo en el Controller. Rechazar CRLF y no exponer excepciones tecnicas.

## Flujo
Recibir request, validar null/CRLF, validar claim, delegar al Service, adjuntar requestId/xRequestId y traducir resultado HTTP.

## Criterios
POST protegido, alias solo desde claim, errores con Code/UserMessage/requestId, respuestas sanitizadas y CancellationToken propagado.

## Fuera de alcance
Persistencia, broker, Worker, proveedores, Webhooks, DLQ y nuevos DTOs/modelos.
