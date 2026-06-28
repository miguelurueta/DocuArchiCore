# SCRUM-303 - Cambios tecnicos

## Tabla general de cambios

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/GestorDocumental/TipologiasDocumentales/` | Controller | Expone `GET /api/gestor-documental/tipologias-documentales` | Query + claims | `ActionResult<AppResponses<List<ResponseDropdownDto>>>` | HTTP/API |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/` | DI extension | Registra service y repository del modulo | `IServiceCollection`, `IConfiguration` | `IServiceCollection` | Composicion |
| `MiApp.DTOs` | `DTOs/GestorDocumental/TipologiasDocumentales/` | Request DTO | Contrato query del endpoint | `contexto`, ids opcionales | Objeto request | Contrato publico |
| `MiApp.Services` | `Service/GestorDocumental/TipologiasDocumentales/` | Service | Valida contexto, parametros, dispatch y respuesta | Request, alias, requestId, usuarioId | `AppResponses<List<ResponseDropdownDto>>` | Caso de uso |
| `MiApp.Services` | `Service/GestorDocumental/TipologiasDocumentales/` | Error catalog/factory | Codigos funcionales y sanitizacion | Codigo, requestId, detalle tecnico | `AppResponses<T>` error | Errores |
| `MiApp.Repository` | `Repositorio/GestorDocumental/TipologiasDocumentales/` | Repository | Consultas parametrizadas por contexto | IDs, alias, requestId | `List<ResponseDropdownDto>` | Persistencia |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/` | Tests | Cobertura focal | Mocks y lectura estatica | PASS/FAIL | Validacion |
| `DocuArchiCore` | `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-303.../` | Documentacion | Evidencia tecnica completa | Cambio SCRUM-303 | Markdown | Revision |

## Controller/API

Nombre: `SolicitaListaTipologiasDocumentalesController`
Repo: `DocuArchi.Api`
Ubicacion: `Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs`
Namespace: `DocuArchi.Api.Controllers.GestorDocumental.TipologiasDocumentales`
Metodo principal: `Get`
Firma: `Task<ActionResult<AppResponses<List<ResponseDropdownDto>>>> Get(SolicitaListaTipologiasDocumentalesRequest? request)`

Responsabilidad:

- Exponer el endpoint HTTP.
- Preservar `[Authorize]` y `[ApiController]`.
- Validar claim `defaulalias`.
- Leer `usuarioid` si existe y es numerico.
- Delegar al service.
- Retornar `Ok(result)` cuando `success=true`.
- Retornar `BadRequest(result)` cuando `success=false`.

Parametros:

| Parametro | Fuente | Uso |
|---|---|---|
| `request` | Query string | Contiene contexto e ids funcionales |
| `defaulalias` | Claim | Alias de base de datos |
| `usuarioid` | Claim opcional | Trazabilidad |
| `HttpContext.TraceIdentifier` | ASP.NET | `requestId` |

Retorno:

- `200 OK` con `AppResponses<List<ResponseDropdownDto>>` exitoso.
- `400 BadRequest` si falta claim o el service retorna error de validacion.

Errores/excepciones:

- No captura excepciones directamente. La sanitizacion funcional se centraliza en el service/factory.

Observabilidad:

- Log `api.start`.
- Log `api.claims` para alias faltante.
- Log `api.result` para success/error.

## DTO

Nombre: `SolicitaListaTipologiasDocumentalesRequest`
Repo: `MiApp.DTOs`
Ubicacion: `DTOs/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRequest.cs`
Namespace: `MiApp.DTOs.DTOs.GestorDocumental.TipologiasDocumentales`

Campos:

| Campo | Tipo | Uso |
|---|---|---|
| `Contexto` | `string` | Contexto canonico |
| `IdExpediente` | `long?` | Produccion |
| `IdTipoTramite` | `long?` | Radicacion/workflow |
| `TipoPlantillaTramite` | `string?` | Entrante/saliente |
| `IdSerie` | `long?` | TRD serie/migracion |
| `IdSubSerie` | `long?` | TRD subserie/migracion |

No contiene:

- `ID_TIPO_DOCUMENTAL_CHEQUEO`.
- `IdTipoDocumentalChequeo`.

## Service

Nombre: `ServiceSolicitaListaTipologiasDocumentales`
Repo: `MiApp.Services`
Ubicacion: `Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs`
Namespace: `MiApp.Services.Service.GestorDocumental.TipologiasDocumentales`
Interfaz: `IServiceSolicitaListaTipologiasDocumentales`
Metodo principal: `SolicitaListaTipologiasDocumentalesAsync`

Firma:

```csharp
Task<AppResponses<List<ResponseDropdownDto>>> SolicitaListaTipologiasDocumentalesAsync(
    SolicitaListaTipologiasDocumentalesRequest request,
    string defaultDbAlias,
    string requestId,
    int? usuarioId = null);
```

Responsabilidad:

- Validar alias.
- Normalizar contexto.
- Validar contexto contra lista canonica.
- Validar parametros requeridos.
- Resolver el metodo repository segun contexto.
- Deduplicar por `Id`.
- Filtrar `Id <= 0`.
- Ordenar por `Descripcion`.
- Construir `AppResponses<List<ResponseDropdownDto>>`.
- Capturar excepciones y retornar error sanitizado.

Dependencias:

- `ISolicitaListaTipologiasDocumentalesRepository`.
- `ILogger<ServiceSolicitaListaTipologiasDocumentales>`.
- `TipologiasDocumentalesErrorResponseFactory`.

Fuera de alcance:

- No ejecuta SQL.
- No valida permisos funcionales adicionales.
- No transforma IDs legacy.

## Error catalog/factory

Nombre: `TipologiasDocumentalesErrorCatalog`, `TipologiasDocumentalesErrorResponseFactory`
Repo: `MiApp.Services`
Ubicacion: `Service/GestorDocumental/TipologiasDocumentales/TipologiasDocumentalesErrorCatalog.cs`

Codigos:

| Codigo | Tipo | Campo | HTTP | Meta |
|---|---|---|---|---|
| `TIPDOC-AUTH-ALIAS-REQUIRED` | Security | `defaulalias` | 400 | `error` |
| `TIPDOC-VAL-CONTEXT-REQUIRED` | Validation | `contexto` | 400 | `error` |
| `TIPDOC-VAL-CONTEXT-INVALID` | Validation | `contexto` | 400 | `error` |
| `TIPDOC-VAL-PARAM-REQUIRED` | Validation | `parametros` | 400 | `error` |
| `TIPDOC-DB-QUERY-FAILED` | Infrastructure | `repository` | 500 | `error` |
| `TIPDOC-UNEXPECTED-ERROR` | Error | `tipologiasDocumentales` | 500 | `error` |

Sanitizacion:

- SQL: reemplazado por `[sql]`.
- Rutas Windows: reemplazadas por `[path]`.
- Stack traces: reemplazados por `[stacktrace]`.
- Secretos: reemplazados por `[secret]`.
- Mensajes publicos truncados a 300 caracteres.

## Repository

Nombre: `SolicitaListaTipologiasDocumentalesRepository`
Repo: `MiApp.Repository`
Ubicacion: `Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs`
Namespace: `MiApp.Repository.Repositorio.GestorDocumental.TipologiasDocumentales`
Interfaz: `ISolicitaListaTipologiasDocumentalesRepository`

Metodos publicos:

- `SolicitaPorProduccionExpedienteAsync`
- `SolicitaPorRadicacionTramiteAsync`
- `SolicitaPorWorkflowTramiteAsync`
- `SolicitaPorSerieAsync`
- `SolicitaPorSubSerieAsync`

Tablas y columnas:

| Tabla | Columnas usadas | Proposito |
|---|---|---|
| `tipo_doc_series` | `Id_Tipo_Doc_Series`, `Descripcion_Documento`, `Series_Documentales_Id_Series`, `sub_serie_id_serie`, `Estado_Tipo`, `tipo_doc_trasversal` | Fuente canonica de tipologias |
| `ra_dig_tipos_docum_lista_chequeo` | `tipo_doc_series_Id_Tipo_Doc_Series`, `tipo_doc_entrante_id_Tipo_Doc_Entrante`, `tipo_doc_saliente_id_Tip_Doc_Saliente` | Filtro de aplicabilidad por tramite |
| `expediente_archivo` | `ID_EXPEDIENTE`, `CODIGO_SERIE_TRD`, `CODIGO_SUB_SERIE_TRD` | Resolver TRD de expediente |

## Excepcion DapperCrudEngine + QueryOptions

Regla general del estandar: todo repository nuevo debe usar `DapperCrudEngine + QueryOptions`.

Excepcion aplicada:

- Se usa Dapper directo con `IDbConnectionFactory`.
- Motivo: los filtros TRD requieren precedencia explicita con `OR` para incluir `tipo_doc_trasversal = 1` sin romper la condicion principal.
- Riesgo de `QueryOptions`: expresar `WHERE (A AND B AND C) OR D` puede quedar ambiguo o cambiar semantica si el builder no soporta agrupacion explicita.
- Control compensatorio: SQL parametrizado, columnas interpoladas solo desde constantes internas, pruebas por inspeccion para precedencia y prohibicion de `ID_TIPO_DOCUMENTAL_CHEQUEO AS Id`.

Ejemplo de precedencia requerida:

```sql
WHERE (tds.Series_Documentales_Id_Series = @idSerie
       AND tds.Estado_Tipo = 1
       AND tds.sub_serie_id_serie IS NULL)
   OR tds.tipo_doc_trasversal = 1
```

## DI

Nombre: `GestorDocumentalServiceCollectionExtensions`
Repo: `DocuArchi.Api`
Ubicacion: `Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs`

Registros:

```csharp
services.AddScoped<IServiceSolicitaListaTipologiasDocumentales, ServiceSolicitaListaTipologiasDocumentales>();
services.AddScoped<ISolicitaListaTipologiasDocumentalesRepository, SolicitaListaTipologiasDocumentalesRepository>();
```

`Program.cs` solo invoca:

```csharp
builder.Services.AddGestorDocumental(builder.Configuration);
```

No hay `AddScoped` directo en `Program.cs` para esta funcionalidad.
