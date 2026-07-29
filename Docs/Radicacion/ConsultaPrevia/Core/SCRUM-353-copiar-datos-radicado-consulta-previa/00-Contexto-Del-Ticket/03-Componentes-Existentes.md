# Componentes Existentes

| Componente | Ruta | Uso en SCRUM-353 |
|---|---|---|
| Controller consulta previa | `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` | Se agrega accion `CopiarDatosAsync`. |
| Fachada consulta previa | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs` | Orquesta hacia el servicio de acciones. |
| Servicio detalle | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/ConsultaPreviaRadicadoDetalleService.cs` | Carga datos reales del radicado origen. |
| Servicio estructura | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs` | Carga metadata visible de plantilla destino. |
| Repository consulta previa | `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs` | Se reutiliza por medio de servicios existentes; no se modifica. |
| Error factory | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs` | Construye `AppResponses<T>` de error. |

