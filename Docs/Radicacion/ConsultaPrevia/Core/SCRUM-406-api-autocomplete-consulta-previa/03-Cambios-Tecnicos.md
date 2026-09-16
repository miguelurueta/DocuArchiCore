| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/ConsultaPrevia | Controller | Expone endpoint y claims | ruta, request, token | AppResponses | HTTP |
| DocuArchi.Api | Infrastructure/DependencyInjection | DI | Registra cuatro providers | IServiceCollection | grafo scoped | composición |
| MiApp.DTOs | DTOs/Radicacion/ConsultaPrevia | DTO | Request/response/metadata | JSON | contrato tipado | público |
| MiApp.Models | Models/Radicacion/ConsultaPrevia | Model | Query/result internos | tipos internos | modelos | interno |
| MiApp.Services | Service/Radicacion/ConsultaPrevia | Service | Valida y selecciona provider | contrato + claims | AppResponses | aplicación |
| MiApp.Repository | Repositorio/Radicador/ConsultaPrevia | Repository | Consulta parametrizada | QueryOptions | valores | persistencia |
| DocuArchiCore | tests, Docs, openspec | Tests/documentación | Verificación y trazabilidad | código final | evidencia | coordinación |

# Cambios Técnicos

## Controller

`ConsultaPreviaRadicadoController.GetAutocompleteAsync` delega a la fachada y no accede a datos.

## Service

`ConsultaPreviaRadicadoAutocompleteService` valida contrato; catálogo, resolvedor y providers resuelven estrategia y columna.

## Repository

Usa `rad_gestion AS r`, `RawParameters`, `CAST(... AS CHAR)`, plantilla, tipo, LIKE, orden y límite+1.

## DTO

El request solo contiene tipo, texto, limite y contexto. La respuesta contiene nombreCanonico, items y hasMore.

## DI

Registra providers distinct, radicado, remitente y destinatario con lifetime scoped.
