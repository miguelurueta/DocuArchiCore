# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/GestorDocumental/ContextoDocumental` | Controller | Frontera GET autenticada | radicado, query, claims | AppResponses | HTTP |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | DI modular | Registra servicio, resolvers y repository | IConfiguration | IServiceCollection | composición |
| MiApp.DTOs | `DTOs/GestorDocumental/ContextoDocumental` | DTOs | Contrato camelCase | query/contexto | JSON | contrato |
| MiApp.Models | `Models/GestorDocumental/ContextoDocumental` | modelos/catálogo | Estados, candidatos y política cerrada | campo | permitido/no permitido | dominio |
| MiApp.Services | `Service/GestorDocumental/ContextoDocumental` | servicio/resolvers | Orquesta y mapea errores | ContextoDocumentalRequest | ServiceResult | aplicación |
| MiApp.Services | `.../ListaDocumentosRadicados` | servicio existente | Reutiliza catálogo central | contexto canónico | tabla UI | aplicación |
| MiApp.Repository | `Repositorio/GestorDocumental/ContextoDocumental` | repository | Resuelve Radicación/Workflow | alias y claves | candidatos | persistencia |
| MiApp.Repository | `.../ListaDocumentosRadicados` | repository existente | Consulta documentos por campo canónico | gabinete/campo/radicado | filas/total | persistencia |
| DocuArchiCore | `Tools/e2e-agent/test` | runner live | Valida flujo encadenado real | appsettings + entorno | evidencia | pruebas |

## Persistencia y compatibilidad

El repository usa `IDapperCrudEngine`, `QueryOptions`, filtros parametrizados y nombres dinámicos validados. Traduce el tipo MySQL legacy `1/2` a `entrante/saliente` y convierte columnas CHAR cuando el driver legacy lo requiere. No usa Entity Framework ni conexiones paralelas.

## Composición, errores y observabilidad

La extensión `AddGestorDocumental` registra dependencias scoped. El catálogo/factory entrega códigos públicos estables y requestId, mientras los logs conservan fase, duración, usuario/alias y código sin secretos.
