# Componentes Existentes

## Reutilizacion en SCRUM-391

- `ConsultaPreviaRadicadoActionService` conserva la orquestación del preview y resuelve la lista blanca.
- `ConsultaPreviaRadicadoActionRepository` hace las lecturas técnicas parametrizadas del origen y valida la existencia del tercero externo.
- `IRemitDestInternoR` ya existente valida que el destinatario interno exista y tenga `Estado_Usuario = 1`.
- El controller, los claims, `AppResponses`, OpenAPI y DI existentes se conservan sin nueva responsabilidad.

| Componente | Ruta | Uso en SCRUM-353 |
|---|---|---|
| Controller consulta previa | `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` | Se agrega accion `CopiarDatosAsync`. |
| Fachada consulta previa | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs` | Orquesta hacia el servicio de acciones. |
| Servicio detalle | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/ConsultaPreviaRadicadoDetalleService.cs` | Carga datos reales del radicado origen. |
| Servicio estructura | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs` | Carga metadata visible de plantilla destino. |
| Repository consulta previa | `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs` | Se reutiliza por medio de servicios existentes; no se modifica. |
| Error factory | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs` | Construye `AppResponses<T>` de error. |

