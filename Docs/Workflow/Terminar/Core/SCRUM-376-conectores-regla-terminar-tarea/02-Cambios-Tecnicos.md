# Cambios técnicos SCRUM-376

| Repo | Ubicación | Pieza | Responsabilidad | Entradas | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | `Models/Workflow/Terminar/TransitionConnectorModels.cs` | Modelos internos | Representar filas y resultados tipados | DDL Ruta/Flujo | Modelos de dominio | Solo lectura |
| MiApp.DTOs | `DTOs/Workflow/Terminar/TransitionConnectorDtos.cs` | Contratos | Contratos de resultado y violaciones | Resultado del servicio | DTOs | Sin HTTP en este corte |
| MiApp.Repository | `Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs` | Repositorio | Consultas parametrizadas | Ruta/actividad/flujo/usuario | Registros persistidos | Sin reglas de negocio |
| MiApp.Services | `Service/Workflow/Terminar/` | Resolver/validador | Combinar conectores y evaluar reglas | Contexto confiable | Resultado determinista | Sin escritura |
| DocuArchi.Api | `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs` | DI | Registrar dependencias del módulo | `IServiceCollection` | Servicios disponibles | Sin controller |

- Models: `MiApp.Models/Models/Workflow/Terminar/TransitionConnectorModels.cs`.
- DTOs: `MiApp.DTOs/DTOs/Workflow/Terminar/TransitionConnectorDtos.cs`.
- Repository: `MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`.
- Services: resolver y validador en `MiApp.Services/Service/Workflow/Terminar/`.
- DI: `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`.

Las lecturas usan `DapperCrudEngine`, `QueryOptions`, columnas allowlist y parámetros.
No se ejecutan comandos, eventos, outbox ni actualizaciones de estado.

El registro DI de SCRUM-376 puede ser consumido por SCRUM-377 para resolver conectores,
pero no registra por sí mismo una capacidad de escritura. La unidad de trabajo, bloqueo
condicional, idempotencia, auditoría y actualización DA se declaran y validan por separado
en el módulo de transición atómica.
