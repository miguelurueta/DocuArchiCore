# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/ConsultaPrevia | Controller | `GetDetalleAsync` valida claims y delega | radicado, idPlantilla, tipo, JWT | `AppResponses<ConsultaPreviaRadicadoDetalleDto>` | API |
| DocuArchi.Api | Infrastructure/DependencyInjection | DI | Registra `IConsultaPreviaRadicadoDetalleService` | `IServiceCollection` | servicios scoped | composicion |
| MiApp.DTOs | DTOs/Radicacion/ConsultaPrevia | DTOs | Contrato publico detalle/campos/acciones | n/a | clases DTO | contrato |
| MiApp.Models | Models/Radicacion/ConsultaPrevia | Models | Query/result internos del detalle | n/a | modelos internos | dominio/datos |
| MiApp.Services | Service/Radicacion/ConsultaPrevia/Detalle | Service | Valida, arma whitelist, mapea detalle | radicado, plantilla, tipo, alias, usuario | AppResponses detalle | caso de uso |
| MiApp.Services | Service/Radicacion/ConsultaPrevia/Core | Fachada | Expone `GetDetalleAsync` | parametros de detalle | AppResponses detalle | orquestacion |
| MiApp.Services | Service/Radicacion/ConsultaPrevia/Errors | Errores | Codigos detalle | codigo funcional | descriptor/factory | errores |
| MiApp.Repository | Repositorio/Radicador/ConsultaPrevia/Query | Repository | Consulta `rad_gestion` con QueryOptions | query interna | detalle result | persistencia |
| DocuArchiCore | tests y Tools/e2e-agent | Pruebas | Unit/focal y E2E real | API local, DB, JWT | PASS/evidencia | validacion |

Persistencia:
- Tabla principal: `rad_gestion AS r`.
- Filtros parametrizados: `r.System_Plantilla_Radicado_id_Plantilla`, `r.Tipo_radicado_plantilla`, `r.Consecutivo_Rad`.
- Columnas visibles: whitelist construida desde la estructura de Consulta Previa.
- Identificadores operativos: `id_Radicado`, `Consecutivo_CodBarra`, `Estado_Radicado`, `id_Expediente`.

