# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados | Request DTO | Agrega `DocumentRelationScope` | JSON request | Valor normalizado por service | Compatible |
| MiApp.DTOs | DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados | Query result DTO | Transporta filas y total real repository -> service | Rows, total | `Rows`, `TotalRecords` | Interno |
| MiApp.Services | Service/GestorDocumental/Documentos/ListaDocumentosRadicados | Service | Valida scope y arma DynamicUiTable | Request, usuario, alias | `AppResponses<object>` | Compatible |
| MiApp.Repository | Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados | Repository | Consulta gabinete con scope y paginacion | Request, alias | Rows y total real | Persistencia |
| MiApp.Repository | Repositorio/DataAccess | DapperCrudEngine | Agrega `RawParameters` para condiciones raw parametrizadas | QueryOptions | Parametros Dapper | Transversal minimo |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests | Cubre paginacion, total, scopes y contrato | Mocks Dapper/repository | Evidencia automatizada | Focal |

## Persistencia

El filtro base sigue usando `QueryOptions.Filters`:

- `RADICADO = @RADICADO` o `ENLASE = @ENLASE`
- Structured filters permitidos por whitelist.
- Ordenamiento permitido por whitelist.

Para anexos se usa `RawConditions` con `RawParameters`:

- `@NombreGabineteAnexo` contiene el gabinete validado.
- `EXISTS`/`NOT EXISTS` consulta `ra_anexos_respuesta`.
- No se interpola `NombreGabinete`, `CampoRadicado`, `Radicado`, filtros ni sort como valores SQL.

## Paginacion

- `EnablePagination=false`: no asigna `Limit` ni `Offset`.
- `EnablePagination=true` o `null`: asigna `Limit = PageSize`, `Offset = (Page - 1) * PageSize` y ejecuta consulta adicional sin paginacion para calcular `TotalRecords`.
