# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/GestorDocumental/Expedientes` | DTOs | Contratos normalizados | JSON | DTOs camelCase | público |
| MiApp.Repository | `Repositorio/GestorDocumental/Expedientes` | Repository | Lectura parametrizada | texto/id/alias | DTOs | persistencia |
| MiApp.Services | `Service/GestorDocumental/Expedientes` | Service | Reglas y errores | request/contexto | AppResponses | aplicación |
| DocuArchi.Api | `Controllers/GestorDocumental/Expedientes` | Controllers | Frontera HTTP | JWT/request | HTTP JSON | API |

Persistencia usa `DapperCrudEngine`, `QueryOptions`, columnas permitidas, filtros parametrizados y `DefaultAlias` del claim.
# Compatibilidad de controles frontend

La respuesta de búsqueda incorpora de forma aditiva `id`, `value`, `label` y `disabled`. El DTO calcula estos campos sin modificar Repository ni Services. En `DocuArchiCore.react`, `AppInputTags` conserva la opción completa y admite selección estricta con `allowCustomValue={false}` y `onSelectOption`.
