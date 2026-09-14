# Clases

Convencion: `code:` identifica tipos y miembros del codigo; `[externo]` identifica consumidores; `<<concepto>>` no se resuelve contra clases.

<!-- code: repo=DocuArchi.Api type=DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo member=EnviarAsync -->
<!-- code: repo=MiApp.Services type=MiApp.Services.Service.Email.IServiceDespachoCorreo member=SolicitarEnvioAsync -->
<!-- code: repo=MiApp.DTOs type=MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto -->
<!-- code: repo=MiApp.DTOs type=MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto -->

```mermaid
classDiagram
  class ControladorCorreo
  class IServiceDespachoCorreo {
    <<interface>>
    +SolicitarEnvioAsync(SolicitudEnvioCorreoDto, string, CancellationToken) Task~AppResponses~RespuestaEnvioCorreoDto~~
  }
  class SolicitudEnvioCorreoDto
  class RespuestaEnvioCorreoDto
  ControladorCorreo --> IServiceDespachoCorreo
  ControladorCorreo --> SolicitudEnvioCorreoDto
  ControladorCorreo --> RespuestaEnvioCorreoDto
```
