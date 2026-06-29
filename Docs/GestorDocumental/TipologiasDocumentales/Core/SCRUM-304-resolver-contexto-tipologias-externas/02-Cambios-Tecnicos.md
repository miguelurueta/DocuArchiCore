# Cambios Tecnicos

## API

Se mantiene el controller:

`DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs`

Responsabilidades:

- Mantener `[Authorize]` y `[ApiController]`.
- Leer `defaulalias`, `defaulaliaswf`, `usuarioid` y `TraceIdentifier`.
- Delegar al service.
- No ejecutar SQL.
- Retornar `AppResponses<List<ResponseDropdownDto>>`.

No se debe crear un endpoint paralelo.

Implementado:

- El controller HTTP conserva ruta, metodo, autorizacion y contrato publico.
- El controller lee `defaulaliaswf` como claim opcional para consultar tablas workflow en alias `WF`; si no existe, el service conserva fallback al alias principal.
- El contrato Swagger existente conserva `AppResponses<List<ResponseDropdownDto>>`.
- La composicion se actualizo en `DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs`.

## DTO

Archivo esperado:

`MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRequest.cs`

Campos existentes que se conservan:

| Campo | Uso |
|---|---|
| `Contexto` | Contexto canonico solicitado |
| `IdExpediente` | Consulta directa por expediente |
| `IdTipoTramite` | Consulta directa por tramite |
| `TipoPlantillaTramite` | Determina entrante/saliente |
| `IdSerie` | Consulta directa por serie |
| `IdSubSerie` | Consulta directa por subserie |

Campos nuevos esperados:

| Campo | Uso |
|---|---|
| `IdTareaWf` | Identificador de tarea workflow |
| `IdRutaWf` | Ruta workflow para buscar campo tramite |
| `NombreRutaWorkflow` | Sufijo de tabla `dat_adic_tar` |
| `Radicado` | Radicado interno disponible para trazabilidad o fuentes existentes |
| `RadicadoExterno` | Relacion externa hacia expediente |
| `Matricula` | Llave SII/cache |
| `NombreGabinete` | Gabinete SII/cache |

Implementado:

- Se agregaron los campos de resolucion externa al request existente.
- No se agrego DTO publico de respuesta.
- No se agregaron campos legacy de lista de chequeo.

## Services

Ruta esperada:

`MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/`

Piezas esperadas:

- `IContextoTipologiaResolverService`
- `ContextoTipologiaResolverService`
- `ContextoTipologiaResuelto`
- Extension de `TipologiasDocumentalesErrorCatalog`
- Extension de `TipologiasDocumentalesErrorResponseFactory`

El service existente `ServiceSolicitaListaTipologiasDocumentales` debe invocar el resolver antes del dispatch.

Implementado:

- `ContextoTipologiaResolverService.cs` contiene `IContextoTipologiaResolverService`, `ContextoTipologiaResolverService` y `ContextoTipologiaResuelto`.
- `ServiceSolicitaListaTipologiasDocumentales.cs` invoca el resolver antes de consultar tipologias.
- `TipologiasDocumentalesErrorCatalog.cs` incluye `TIPDOC-CTX-NOT-RESOLVED`.

## Repository

Ruta esperada:

`MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/`

Piezas esperadas:

- `IContextoTipologiaResolverRepository`
- Implementacion concreta basada en `IDapperCrudEngine`
- Helper `DynamicTableQueryOptions` o equivalente

Todo acceso nuevo o tocado debe usar `DapperCrudEngine + QueryOptions`. El repository actual de tipologias usa Dapper directo; si se modifica para este ticket, debe migrar sus consultas tocadas al estandar.

Implementado:

- `SolicitaListaTipologiasDocumentalesRepository.cs` fue migrado a `IDapperCrudEngine.GetAllAsync`.
- La misma implementacion atiende `ISolicitaListaTipologiasDocumentalesRepository` e `IContextoTipologiaResolverRepository`.
- `DynamicTableQueryOptions` centraliza `dat_adic_tar{NombreRutaWorkflow}` y validacion de identificadores.

## Tablas consultadas

| Tabla | Uso |
|---|---|
| `configuracion_listado_ruta` | Resolver `Nombre_Campo` de tramite en workflow |
| `dat_adic_tar{NombreRutaWorkflow}` | Leer nombre/descripcion de tramite desde tarea workflow |
| `tipo_doc_entrante` | Resolver `id_Tipo_Doc_Entrante` por descripcion o externo |
| `ra_relacion_radicado_externo_expediente` | Resolver expediente por radicado externo |
| `ra_sii_cache_exepediente` | Resolver expediente por matricula y gabinete |
| `ra_dig_tipos_docum_lista_chequeo` | Tipologias por tramite |
| `tipo_doc_series` | ID canonico publico de tipologia |
| `expediente_archivo` | TRD de expediente para `PRODUCCION` |

## Restricciones de seguridad

- No concatenar valores de usuario en SQL.
- `NombreRutaWorkflow` solo puede contener `^[A-Za-z0-9_]+$`.
- `Nombre_Campo` debe validarse como identificador antes de usarse.
- No loguear SQL completo ni datos sensibles.
- No usar `IdTipoTramite = 0`.
