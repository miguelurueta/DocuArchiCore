# Secuencia

Convencion: `code:` identifica tipos y miembros compilados; `[externo]` identifica sistemas externos.

<!-- code: repo=DocuArchi.Api type=DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo member=EnviarAsync -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.IServiceDespachoCorreo member=SolicitarEnvioAsync -->

```mermaid
sequenceDiagram
  participant C as Cliente [externo]
  participant A as ControladorCorreo
  participant V as IClaimValidationService
  participant S as IServiceDespachoCorreo
  C->>A: EnviarAsync(SolicitudEnvioCorreoDto?, CancellationToken)
  A->>A: Validar null y CRLF
  A->>V: ValidateClaim<string>("defaulalias")
  alt claim ausente
    A-->>C: 401 AppResponses error
  else claim valido
    A->>S: SolicitarEnvioAsync(request, alias, ct)
    alt servicio exitoso
      S-->>A: AppResponses exitoso
      A-->>C: 200 OK
    else error del servicio
      S-->>A: AppResponses error
      A-->>C: 400/409/503/500 sanitizado
    end
  end
```
