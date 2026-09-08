# Componentes Existentes

| Pieza | Ruta | Uso en SCRUM-354 |
|---|---|---|
| Controller consulta previa | `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` | Se agregan dos acciones POST. |
| DTOs consulta previa | `MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs` | Se agregan requests/responses de acciones. |
| Models consulta previa | `MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs` | Se agregan commands/resultados internos. |
| Action service | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs` | Se extiende para mutaciones controladas. |
| Error catalog/factory | `MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors` | Se agregan códigos funcionales y sanitización MySQL. |
| Query repository | `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs` | Se conserva para query/detalle. |
| Action repository | `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs` | Nuevo repository de acciones. |

