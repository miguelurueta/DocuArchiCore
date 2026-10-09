# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `EditorInitialContentResponseDto.cs` | DTO | Transportar identidad seleccionada | definición elegida | `TemplateDefinitionId:long` | Modificado |
| MiApp.Services | `ServiceInitialContentEditor.cs` | Service | Seleccionar definición, versión e HTML | contexto, tarea, override opcional | DTO inicial coherente | Modificado |
| MiApp.Services | `ServiceResolveEditorDocument.cs` | Service | Proyectar y validar la pareja | resultado initial | DTO público o 409 | Modificado |
| DocuArchi.Api | controllers Editor | Controller | Validar request/claims y mapear HTTP | query/body y JWT | `AppResponses<T>` | Sin cambio |
| MiApp.Repository | `TemplateDefinitionsRepository.cs` | Repository | Consultar definiciones/versiones | ID/código y alias | DTOs de plantilla | Reutilizado |
| DocuArchi.Api | DI existente | DI | Resolver servicios/repositories | contenedor | grafo existente | Sin cambio |
| DocuArchiCore | tests y Docs SCRUM-415 | Tests/Docs | Verificación y trazabilidad | assemblies/contratos | evidencia | Modificado |

## Controller

No cambia. Sigue validando claims/request y traduciendo el código funcional a HTTP.

## Service

Una pareja initial incompleta/no positiva produce `GD_EDITOR_TEMPLATE_RESOLUTION_INVALID`, traducido a HTTP 409.

## Repository

No cambia SQL ni contratos. El inicializador sigue usando `ITemplateDefinitionsRepository`; resolve deja de realizar una búsqueda redundante por código.

No se cambió SQL, DI, autenticación, rutas ni lógica transaccional.
