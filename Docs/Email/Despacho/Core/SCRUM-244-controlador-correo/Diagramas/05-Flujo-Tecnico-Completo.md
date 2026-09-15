# Flujo técnico completo

Este diagrama refleja el recorrido implementado en `ControladorCorreo.EnviarAsync`, `ServicioDespachoCorreo.SolicitarEnvioAsync` y `IRepositorioCorreo.RegistrarDespachoAtomicoAsync`. Las cajas con nombres de clases, métodos y tipos corresponden al código; las cajas `Cliente`, `JWT`, `MySQL` y `HTTP` representan actores o infraestructura externa.

```mermaid
flowchart TD
    C[Cliente<br/>POST /api/correo/enviar<br/>SolicitudEnvioCorreoDto + CancellationToken]
    H[HTTP + JWT<br/>[Authorize]]
    CTL[DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo<br/>EnviarAsync(SolicitudEnvioCorreoDto? request, CancellationToken ct)<br/>ActionResult&lt;AppResponses&lt;RespuestaEnvioCorreoDto&gt;&gt;]
    V1{request nulo o contiene CRLF?}
    CLAIM[IClaimValidationService<br/>ValidateClaim&lt;string&gt;(defaulalias)]
    V2{claim defaulalias válido?}
    S[MiApp.Services.Service.Email.ServicioDespachoCorreo<br/>SolicitarEnvioAsync(SolicitudEnvioCorreoDto, string defaultDbAlias, CancellationToken)]
    V3{opciones y solicitud válidas?}
    CAT[Catálogos mediante IRepositorioCorreo<br/>ObtenerProcesoAsync<br/>ObtenerProveedorAsync<br/>ObtenerTipoEnvioAsync]
    RULES{reglas de proceso,<br/>radicado, entidad, proveedor y tipo válidas?}
    IDEMP[IRepositorioCorreo<br/>ObtenerEnvioPorIdempotenciaAsync]
    EXIST{¿existe idempotencia?}
    REPLAY[Replay idempotente<br/>comparar equivalencia y devolver respuesta original]
    BUILD[Construir RaEmailOutbox + RaEmailIdempotencia + RaEmailEstado<br/>MessageId, CorrelationId, estado EN_COLA]
    TX[IRepositorioCorreo<br/>RegistrarDespachoAtomicoAsync(RaEmailOutbox, RaEmailIdempotencia, RaEmailEstado, string, CancellationToken)]
    TXOK{transacción atómica correcta?}
    Q[IServicioColaCorreo<br/>PublicarAsync(EmailQueueMessageV1, CancellationToken)]
    QOK{publicación correcta?}
    RESP[Respuesta HTTP 200<br/>AppResponses&lt;RespuestaEnvioCorreoDto&gt;<br/>MessageId, CorrelationId, EstadoEnvio]
    ERR400[Respuesta HTTP 400<br/>Code + UserMessage + requestId sanitizados]
    ERR401[Respuesta HTTP 401<br/>claim ausente o inválido]
    ERR409[Respuesta HTTP 409<br/>EMAIL_IDEMPOTENCY_CONFLICT]
    ERR500[Respuesta HTTP 500/503<br/>error sanitizado; persistencia puede requerir recuperación]

    C --> H --> CTL
    CTL --> V1
    V1 -- Sí --> ERR400
    V1 -- No --> CLAIM --> V2
    V2 -- No --> ERR401
    V2 -- Sí --> S --> V3
    V3 -- No --> ERR400
    V3 -- Sí --> CAT --> RULES
    RULES -- No --> ERR400
    RULES -- Sí --> IDEMP --> EXIST
    EXIST -- Sí, equivalente --> REPLAY --> RESP
    EXIST -- Sí, diferente --> ERR409
    EXIST -- No --> BUILD --> TX --> TXOK
    TXOK -- No --> ERR500
    TXOK -- Sí --> Q --> QOK
    QOK -- No --> ERR500
    QOK -- Sí --> RESP
```

## Decisiones y resultados

| Punto | Implementación verificada | Resultado |
|---|---|---|
| Autorización | `[Authorize]` y `ValidateClaim<string>("defaulalias")` | `401` sanitizado si falta el claim |
| Validación HTTP | request nulo, CRLF, límites y campos básicos | `400` sanitizado |
| Catálogos | proceso, proveedor y tipo mediante `IRepositorioCorreo` | códigos `EMAIL_*_INVALID`, `EMAIL_*_NOT_FOUND` o error de repositorio |
| Reglas | radicado para procesos documentales, entidad para workflow/usuario, proveedor `AZURE_ACS`/`CERTIMAIL`, tipo `NORMAL`/`CERTIFICADO` | rechazo `400` sanitizado |
| Idempotencia | `ObtenerEnvioPorIdempotenciaAsync` y comparación de equivalencia | replay o `EMAIL_IDEMPOTENCY_CONFLICT` |
| Persistencia | `RegistrarDespachoAtomicoAsync` recibe outbox, reserva y estado | commit conjunto o error sin publicación |
| Cola | `IServicioColaCorreo.PublicarAsync` con `EmailQueueMessageV1` | respuesta publicada o error recuperable con persistencia indicada |
| Respuesta | `AppResponses<RespuestaEnvioCorreoDto>` con `requestId` | no expone excepciones, payload sensible ni secretos |

El Controller no ejecuta SQL ni accede directamente al repositorio. El Service coordina catálogos, validaciones, idempotencia, persistencia y publicación; el Repository ejecuta la transacción mediante el motor Dapper existente.
