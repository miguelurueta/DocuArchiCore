# Casos de uso

Convencion: `code:` identifica simbolos verificables; `[externo]` identifica actores externos; `<<concepto>>` identifica conceptos.

<!-- code: repo=DocuArchi.Api type=DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo member=EnviarAsync -->

```mermaid
flowchart LR
  Client[Cliente autorizado] --> Post[POST /api/correo/enviar]
  Post --> Controller[ControladorCorreo.EnviarAsync]
  Controller --> Claim[Claim defaulalias]
  Controller --> Service[IServiceDespachoCorreo.SolicitarEnvioAsync]
  Service --> Response[AppResponses<RespuestaEnvioCorreoDto>]
```
