# Cambios técnicos y evaluación arquitectónica

## Distribución por repositorio

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/GestorDocumental/ContextoDocumental/` | Controller | `[Authorize]`, HTTP, claims y Swagger | route/query/claims | AppResponses | frontera HTTP |
| DocuArchi.Api | `Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs` | DI | composición modular | configuration | IServiceCollection | composición |
| MiApp.DTOs | `DTOs/GestorDocumental/ContextoDocumental/` | DTO | request/response camelCase | query/contexto | JSON | contrato público |
| MiApp.Models | `Models/GestorDocumental/ContextoDocumental/` | Models | estados, candidatos y allowlist | campo/contexto | modelos internos | dominio |
| MiApp.Services | `Service/GestorDocumental/ContextoDocumental/` | Service | caso de uso, resolvers, mapping, errores y logs | request canónico | ServiceResult | aplicación |
| MiApp.Repository | `Repositorio/GestorDocumental/ContextoDocumental/` | Repository | lecturas gobernadas | claves/aliases | QueryResult | persistencia |
| Services/Repository | `Documentos/ListaDocumentosRadicados/` | Integración | CONSULTA sin romper consumidores | contexto canónico | Rows/Total | listado existente |
| DocuArchiCore | `Tools/e2e-agent/test/` y documentación Core | Pruebas | coordinación y evidencia | appsettings local | resultado E2E | verificación local |

La dirección es API → Services → Repository/DataAccess, con DTOs y Models según responsabilidad. El controller no conoce persistencia; el repository no devuelve `AppResponses`; Models no depende de DTOs ni API.

## Flujo implementado

1. `[Authorize]` valida identidad y el controller obtiene `usuarioid`, `defaulalias` y, para Workflow, `defaulaliaswf`.
2. El servicio valida combinaciones y selecciona sólo el resolver indicado.
3. El resolver consulta candidatos y distingue cero, equivalencia, ambigüedad o mismatch.
4. El campo se toma de configuración y pasa por allowlist central.
5. El servicio produce CONSULTA/consulta/documentsOnly y el controller construye `AppResponses<T>`.
6. El listado vuelve a validar el campo y consulta filas/total.

No hay fallback Radicación↔Workflow, selección arbitraria, sesión legacy ni `contextToken`.

## Persistencia y DapperCrud

- Todas las lecturas nuevas usan `IDapperCrudEngine.GetAllAsync<T>(QueryOptions)`.
- `DefaultAlias` procede de claims; valores del request viajan como `Filters`.
- Las proyecciones son explícitas; no existe `SELECT *`.
- `DAT_ADIC_TAR{nombreRuta}` nace de `rutas_workflow` y cumple regex estricta.
- Límites de dos filas detectan duplicidad sin ocultarla.
- `result.Success=false` sube como infraestructura/500, nunca como 404 o lista vacía.
- `CAST(... AS CHAR)` y el mapeo `1/2` mantienen MySQL 5.1/driver legacy.
- No se agregó Entity Framework, conexión manual, tabla ni migración estructural.

## Composición DI

`Program.cs` conserva la llamada de alto nivel a `AddGestorDocumental(configuration)`. `AddContextoDocumental` registra scoped el repository, los resolvers Radicación/Workflow y el servicio. El constructor del servicio falla si existe más de un resolver por fuente.

## Contratos, seguridad y Swagger

El endpoint es aditivo y usa `JsonPropertyName` porque la API mantiene `PropertyNamingPolicy=null`. CONSULTA sólo amplía lectura; el catálogo de eliminación continúa excluyéndola. Parámetros del cliente no son autoridad, la tabla dinámica no nace de texto libre y permisos PDF no autorizan escritura. Los errores incluyen Code/UserMessage/requestId sin excepción cruda; los logs omiten JWT, SQL, rutas, secretos y contenido. La ruta `api/gestor-documental/...` queda en Swagger `gestor-documental`, con GET, Bearer, request y respuestas 200/400/401/403/404/409/500; no requiere `OperationFilter`.

## Veredicto contra el estándar

| Gate | Estado | Evidencia |
|---|---|---|
| Rutas bounded context y separación de capas | Cumple | matriz anterior |
| DapperCrud + QueryOptions | Cumple | repository y helper común |
| DI modular | Cumple | `AddGestorDocumental` |
| AppResponses + catálogo/factory/requestId | Cumple | controller y errors |
| Sanitización y Swagger | Cumple | contrato y logs revisados |
| Pruebas proporcionales/E2E | Cumple | 34 focales y E2E local 1/1 |
| Documentación Core separada | Cumple | paquete 01–10 y diagramas |
| Hallazgos bloqueantes | Ninguno | evidencia arquitectónica |

## Límites conscientes

- La E2E real usa conexiones/credenciales locales de `appsettings`; no es gate CI.
- MySQL 8 y SQL Server pertenecen a la infraestructura V2 multimotor; este SCRUM conserva MySQL legacy.
- Visualización y mutaciones deben seguir reautorizando en sus propias fronteras; el contexto no sustituye esa validación.
