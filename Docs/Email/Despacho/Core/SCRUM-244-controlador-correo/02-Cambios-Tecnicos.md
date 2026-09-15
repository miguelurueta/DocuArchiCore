# Cambios tecnicos

| Repositorio | Ruta | Pieza | Responsabilidad |
|---|---|---|---|
| DocuArchi.Api | `Controllers/Email/Despacho/ControladorCorreo.cs` | `ControladorCorreo` | POST, autorizacion, claim, validacion CRLF, trazabilidad y delegacion |
| MiApp.Services | `Service/Email/IServiceDespachoCorreo.cs` | `IServiceDespachoCorreo` | Contrato de caso de uso existente |
| MiApp.DTOs | `DTOs/Email/Core/SolicitudEnvioCorreoDto.cs` | `SolicitudEnvioCorreoDto` | Request existente reutilizado |
| MiApp.DTOs | `DTOs/Email/Core/RespuestaEnvioCorreoDto.cs` | `RespuestaEnvioCorreoDto` | Response existente reutilizado |

No se agregan modelos, tablas, queries, repositorios ni endpoints de consulta.
