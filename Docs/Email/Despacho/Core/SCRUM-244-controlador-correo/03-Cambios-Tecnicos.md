# Cambios tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Email/Despacho/ControladorCorreo.cs` | Controller `ControladorCorreo` | POST, autorizacion, claim, CRLF, errores y trazas | SolicitudEnvioCorreoDto, CancellationToken | AppResponses<RespuestaEnvioCorreoDto> | SCRUM-244 |
| MiApp.Services | `Service/Email/IServiceDespachoCorreo.cs` | Service `IServiceDespachoCorreo` | Contrato consumido | SolicitudEnvioCorreoDto, alias, ct | AppResponses<RespuestaEnvioCorreoDto> | Existente |
| MiApp.DTOs | `DTOs/Email/Core/SolicitudEnvioCorreoDto.cs` | DTO request | Contrato de entrada | JSON del despacho | No aplica | Reutilizado |
| MiApp.DTOs | `DTOs/Email/Core/RespuestaEnvioCorreoDto.cs` | DTO response | Contrato de salida | Resultado del Service | No aplica | Reutilizado |
| MiApp.Repository | No aplica | Repository | Sin cambios | No aplica | No aplica | Fuera del alcance |
| DocuArchi.Api | `Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs` | DI `AddEmailDispatchEngine` | Registro modular existente | IConfiguration | IServiceCollection | Sin registros directos en Program.cs |
