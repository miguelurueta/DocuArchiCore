# Resumen de funciones — SCRUM-431

Rutas desde el coordinador. Versión de trabajo de la base HTTP; evidencia por archivo en [resultado.json](Evidencias/Base-Http/resultado.json).

| Repo | Ruta | Función | Responsabilidad |
|---|---|---|---|
| MiApp.Repository | `../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRepository.cs` | `ConsultarContextosRespuestaAsync` | Lectura parametrizada de candidatas |
| MiApp.Services | `../MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextErrorResponseFactory.cs` | `ResolverErrorSolicitud`, `CrearErrorSolicitud`, `ObtenerEstadoHttpSolicitud` | Resolución, listado, autorización y proyección segura |
| MiApp.Services | `../MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs` | `ConsultarContextoSolicitudAsync`, `EsSolicitudValida`, `ResolverRespuestaAutorizadaAsync`, `ResolverGabineteRespuestaAsync`, `ObtenerClaimUnico` | Resolución, listado, autorización y proyección segura |
| DocuArchi.Api | `../DocuArchi.Api/Controllers/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextController.cs` | `ConsultarContextoDocumentalSolicitudAsync` | Frontera HTTP, autorización o composición modular |
| DocuArchi.Api | `../DocuArchi.Api/Infrastructure/GestionCorrespondencia/GestionSolicitud/AgentContext/FronteraHttpSolicitudDocumental.cs` | `OnResourceExecutionAsync`, `OnActionExecutionAsync`, `OnExceptionAsync`, `ObtenerCorrelacionSolicitud`, `PrepararRespuestaSolicitud`, `CrearResultadoSolicitud` | Frontera HTTP, autorización o composición modular |
| DocuArchi.Api | `../DocuArchi.Api/Infrastructure/GestionCorrespondencia/GestionSolicitud/AgentContext/ResultadoAutorizacionSolicitudDocumental.cs` | `HandleAsync` | Frontera HTTP, autorización o composición modular |
| DocuArchi.Api | `../DocuArchi.Api/Infrastructure/DependencyInjection/SolicitudDocumentalContextServiceCollectionExtensions.cs` | `AgregarContextoDocumentalSolicitud`, `CrearHandlerAnteriorSolicitud` | Frontera HTTP, autorización o composición modular |

Adaptador previo: `../MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalConsultaAdapter.cs` → `ConsultarDocumentosRelacionadosSolicitudAsync`. Reutilización y callbacks detallados en el [flujo TXT](Diagramas/Flujo-Tecnico-Operacion.txt).
