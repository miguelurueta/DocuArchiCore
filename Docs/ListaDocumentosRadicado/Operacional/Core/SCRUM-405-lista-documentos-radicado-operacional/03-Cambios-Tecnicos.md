# Cambios técnicos

## Ampliación vigente SCRUM-503

El mapa completo y las firmas contrastadas están en [inventario 19](../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md). Se añaden negociación/referencias en DTOs/Models, lectores de referencias PR/MIG en `ReferenciasContextoListadoRepository.cs`, tres resolutores en `ResolutoresListadoModulos.cs`, validación del ámbito en `ReferenciasListadoDocumental.cs`, menú/contexto en `ContratoMenuDocumental.cs` y diagnóstico en `DiagnosticoListadoDocumental.cs`. Se amplían los servicios, el repository compartido, los controllers y la DI modular existentes; `Program.cs` conserva sus llamadas de alto nivel.

Las lecturas siguen usando DapperCrudEngine/QueryOptions. PR/DA/MIG consultan el ID persistido; WF/RA conservan ENLASE. Filas/total comparten predicado confiable. El listado no llama ejecutores de acciones, almacenamiento o escritores SQL/XML. [Contrato y responsabilidades de la ampliación](../SCRUM-503-listado-documental-permisos-acciones/18-Contrato-Referencias-Y-Traspaso-Resolutores.md).

La tabla y descripción siguientes conservan el impacto original SCRUM-405/SCRUM-407; no enumeran todos los archivos de SCRUM-503.

| Repo | Ubicación | Pieza | Responsabilidad | Entradas | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacionalController.cs` | Controller | Frontera HTTP y claims | DTO + JWT | HTTP `AppResponses<object>` | API nueva |
| DocuArchi.Api | `Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs` | DI | Registros scoped | IConfiguration | IServiceCollection | Composición |
| MiApp.Services | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs` | Use case | Validación, contexto, listado y capacidades | request e identidad | `OperationalDocumentListExecutionResult` | Operacional |
| MiApp.Services | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs` | Núcleo compartido | Mapper/tabla y CONSULTA fail-closed | request canónico | Dynamic UI | Reutilizado |
| MiApp.Services | `Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs` | Resolvers | Selección RADICACION/WORKFLOW | `ContextoDocumentalRequest` | contexto único/error | Autorización |
| MiApp.Repository | `Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs` | Repository | Resolución y pertenencia | radicado/ruta/tarea/identidad | candidatos/status | MySQL/Dapper |
| MiApp.Repository | `Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosRepository.cs` | Repository existente | Lista documentos por gabinete/ENLASE | request + alias | filas/total | Reutilizado |
| DocuArchiCore | `Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js` | E2E | Certificación API/MySQL real | configuración local | evidencia sanitizada | Sin DELETE |

Persistencia usa `IDapperCrudEngine` y `QueryOptions`. Radicación filtra `consecutivo_radicado`, `id_usuario_radicado` y tipo opcional. Desde SCRUM-407, Workflow deriva la identidad desde `usuarioid`, valida ruta y tabla dinámica segura, lee tarea/radicado/estados desde `estados_tarea_workflow` + `DAT_ADIC_TAR{ruta}` y aplica `GESTION_RESPUESTA` o `WORKFLOW_INBOX`. `wf_gestion_tarea_usuario` no autoriza. Se agregó `WorkflowAccessMode` al DTO; no se agregaron tablas ni Models.

El diagrama exhaustivo está en [03-Flujo-Tecnico-Detallado.md](03-Flujo-Tecnico-Detallado.md).
