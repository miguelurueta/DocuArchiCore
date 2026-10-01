# Arquitectura y cambios técnicos verificados

| Repositorio | Componente | Implementación observada | Dependencias principales |
|---|---|---|---|
| `DocuArchi.Api` | controller | Valida ruta/body/header/claim, calcula SHA-256, mapea y traduce resultados | claim service, AutoMapper, servicio |
| `DocuArchi.Api` | composición | Selecciona dialecto/UoW por `DbEngine`; registra catálogo y outbox deshabilitados | DI, configuración |
| `MiApp.Services` | preparation resolver | Autoriza estado seleccionado, resuelve conector y final única, construye plan confiable | repositorios y resolvers |
| `MiApp.Services` | completion service | Coordina eventos, topología y mutaciones dentro de una UoW | repositorios, pipelines |
| `MiApp.Repository` | metadata | Consulta final por ruta y limita a dos para distinguir única/ambigua | Dapper CRUD, dialecto |
| `MiApp.Repository` | estado | Inserta en `estados_tarea_workflow` usando el mismo `workflowTaskId` | store transaccional |
| `MiApp.Repository` | UoW | Ejecuta commit/rollback MySQL o SQL Server | sesión transaccional |
| `MiApp.Models` / `MiApp.DTOs` | contratos | Agrega operación Final y alias neutral `CreatedStateId`/`idEstadoCreado` | No aplica |

La clasificación no usa nombres, scripts, falta de grupo ni “ausencia de siguiente tarea”: compara el `DestinationActivityId` del conector autorizado con la única actividad marcada final. En Final, el plan fija usuario/grupo nulos, valores de flujo/recuperación/radicación/prioridad en cero, conserva ruta y `DataExtensionId`, y no requiere actualización DA.

La auditoría conserva nombres físicos históricos, pero registra `EffectiveCreatedStateId`. El servicio no despacha el outbox durante la llamada: solo construye y persiste intents. `WorkflowOutboxDispatcher.DispatchNextAsync` es un proceso separado.

Configuración efectiva: DI registra `DisabledWorkflowEventCatalogRepository` y `DisabledWorkflowOutboxRepository`. El catálogo devuelve cero eventos; el outbox deshabilitado acepta una lista vacía y rechaza intents no vacíos. Existe `DapperWorkflowOutboxRepository`, pero no es la implementación registrada por este composition root.
