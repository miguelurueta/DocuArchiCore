# Cambios Tecnicos

## SCRUM-391 — Referencias especiales

| Componente | Cambio | Responsabilidad |
|---|---|---|
| DTO y modelo de copiar datos | `Referencia` opcional con `rol`, `tipo`, `id`, `nombreCampoIdDestino` | Contrato aditivo y tipado |
| Action repository | Lectura de IDs del origen y existencia del tercero externo | Persistencia de solo lectura |
| Action service | Lista blanca y validación de interno activo mediante `IRemitDestInternoR` | Regla funcional |
| Controller / DI | Sin cambio funcional | Auth, claims, respuesta y composición existentes |

No hay `INSERT`, `UPDATE`, `DELETE`, transacción de escritura ni columnas técnicas añadidas al endpoint de detalle.

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` | Controller | `CopiarDatosAsync` valida body/claims y delega. | Body JSON, JWT | `ActionResult<AppResponses<...>>` | API HTTP |
| DocuArchi.Api | `Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs` | DI | Registra `IConsultaPreviaRadicadoActionService`. | `IServiceCollection` | Servicios disponibles | Composicion |
| MiApp.DTOs | `DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs` | DTOs | Contratos request/response. | JSON publico | DTOs serializables | Contrato |
| MiApp.Models | `Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs` | Models | Comando y resultado internos. | DTO validado | Modelos internos | Aplicacion |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs` | Use case | Carga origen/destino, mapea, detecta sobrescritura. | Request, alias, usuario, requestId | `AppResponses<...>` | Negocio de preparacion |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs` | Fachada | Expone `CopiarDatosAsync`. | DTO y claims | Response | Orquestacion |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs` | Errores | Codigos `CONSULTA_PREVIA_COPIAR_*`. | Codigo funcional | Descriptor | Sanitizacion |
| MiApp.Repository | `Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs` | Repository existente | Reutilizado por servicios de estructura/detalle. | QueryOptions existentes | Datos reales | Sin cambio |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs` | Tests .NET | Pruebas focales de servicio/controller/DI. | Mocks | 28 tests pasan | Calidad |
| DocuArchiCore | `Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js` | E2E real | Ejecuta API con JWT y MySQL real. | Datos `rad_gestion` | Evidencia JSON | End to end |

No se agrego AutoMapper porque el modulo Consulta Previa ya usa construccion explicita de DTOs y no hay mapping transversal compartido.

