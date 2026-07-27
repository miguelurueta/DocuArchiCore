# Decision De Implementacion

Decision: implementar como API nueva multi-repo compatible.

Rutas confirmadas:

| Repo | Ruta |
|---|---|
| DocuArchi.Api | `Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` |
| DocuArchi.Api | `Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs` |
| MiApp.DTOs | `DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs` |
| MiApp.Models | `Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs` |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Core/` |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Estructura/` |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Errors/` |
| MiApp.Repository | `Repositorio/Radicador/ConsultaPrevia/Estructura/` |

No se crea tabla nueva. El repository debe consultar metadata existente de plantilla/campos. Si la tabla real difiere de la esperada al codificar, se debe actualizar este documento antes de continuar.

Decision anti-deuda: repository se ubica bajo `Estructura/` porque este BE-01 implementa solo la estructura de campos consultables. Futuras capacidades de Consulta Previa, por ejemplo ejecucion de busqueda, historial o autocomplete, deben crear subcarpetas propias y no crecer dentro de un repository generico del componente.
