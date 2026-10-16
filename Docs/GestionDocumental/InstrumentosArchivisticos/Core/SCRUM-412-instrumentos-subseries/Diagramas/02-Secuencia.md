# Secuencia de consulta de subseries

Vigencia SCRUM-424: Cliente -> GET subseries(instrumento, serie) -> Controller -> Service(serie+scope) -> Repository(tupla exacta) -> 200; tupla ajena -> 404 contextual.

Notación: diagrama de interacción UML expresado en Mermaid para que el visor del repositorio lo renderice igual que los demás diagramas. Usa actor, lifelines, barras de activación, mensajes síncronos, retornos discontinuos y fragmentos combinados `alt`.

## Convención

- `[CODE]`: lifeline de una clase o interfaz compilada y validada estructuralmente.
- `[EXTERNAL]`: consumidor fuera del backend; no se resuelve contra código.
- `[CONCEPT]`: decisión o dato conceptual; no se resuelve contra código.

```mermaid
sequenceDiagram
  actor F as EXTERNAL: Frontend autenticado
  participant C as CODE: InstrumentosArchivisticosController
  participant S as CODE: IInstrumentoArchivisticoQueryService
  participant P as CODE: IInstrumentoArchivisticoScopePolicy
  participant R as CODE: IInstrumentoArchivisticoRepository

  F->>C: GET .../{idInstrumento:int}/series/{idSerie:int}/subseries<br/>ListSubSeries(int idInstrumento, int idSerie)
  activate C
  C->>S: ListSubSeriesAsync(int idInstrumento, int idSerie, string alias, string requestId)
  activate S

  alt idInstrumento menor o igual a 0
    S-->>C: INSTRUMENTO_ID_INVALID<br/>respuesta de subseries
    C-->>F: HTTP 400
  else idSerie menor o igual a 0
    S-->>C: INSTRUMENTO_SERIE_ID_INVALID<br/>respuesta de subseries
    C-->>F: HTTP 400
  else identificadores positivos
    S->>P: ResolveAsync(string alias)
    activate P
    P-->>S: InstrumentoArchivisticoScope o excepción
    deactivate P

    alt UnauthorizedAccessException
      S-->>C: INSTRUMENTO_SCOPE_UNRESOLVED<br/>respuesta de subseries
      C-->>F: HTTP 403
    else scope resuelto
      S->>R: GetByIdAsync(int idInstrumento, string defaultAlias)
      activate R
      R-->>S: InstrumentoArchivisticoRow?
      deactivate R

      alt instrumento ausente o fuera del organigrama
        S-->>C: INSTRUMENTO_NOT_FOUND<br/>respuesta de subseries
        C-->>F: HTTP 404
      else instrumento visible
        S->>R: GetSeriesAsync(int idInstrumento, int idSerie,<br/>IReadOnlyCollection(int)? authorizedAreaIds, string defaultAlias)
        activate R
        R-->>S: InstrumentoArchivisticoSerieRow?
        deactivate R

        alt serie ausente o fuera de áreas autorizadas
          S-->>C: INSTRUMENTO_SERIE_NOT_FOUND<br/>respuesta de subseries
          C-->>F: HTTP 404
        else serie visible
          S->>R: ListSubSeriesAsync(int idInstrumento, int idSerie, string defaultAlias)
          activate R
          R-->>S: lista de InstrumentoArchivisticoSubSerieRow
          deactivate R
          S-->>C: respuesta de InstrumentoArchivisticoSubSerieDto
          C-->>F: HTTP 200<br/>data ordenada por nombre y meta.total
        end
      end
    else excepción técnica en scope o repositorio
      S-->>C: INSTRUMENTO_SUBSERIES_LIST_FAILED<br/>respuesta de subseries
      C-->>F: HTTP 500
    end
  end

  deactivate S
  deactivate C
```

Referencias estructurales exactas usadas por la prueba:

<!-- CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos.InstrumentosArchivisticosController.ListSubSeries(System.Int32,System.Int32) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoSubSerieDto>>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoQueryService.ListSubSeriesAsync(System.Int32,System.Int32,System.String,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoSubSerieDto>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoScopePolicy.ResolveAsync(System.String) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoScope> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoRepository.GetByIdAsync(System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRow?> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoRepository.GetSeriesAsync(System.Int32,System.Int32,System.Collections.Generic.IReadOnlyCollection<System.Int32>?,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoSerieRow?> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoRepository.ListSubSeriesAsync(System.Int32,System.Int32,System.String) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoSubSerieRow>> -->

## Esquema técnico textual del flujo completo

Este esquema complementa el diagrama de secuencia y conserva los nombres y parámetros reales de la operación. Es texto plano para que pueda consultarse incluso cuando el visor no procese Mermaid.

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ CLIENTE: Frontend autenticado                                                │
│                                                                              │
│ GET /api/instrumentos-archivisticos/                                         │
│     {idInstrumento:int}/series/{idSerie:int}/subseries                       │
│                                                                              │
│ Parámetros de ruta: int idInstrumento, int idSerie                           │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    │
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ CONTROLLER: InstrumentosArchivisticosController                              │
│                                                                              │
│ ListSubSeries(int idInstrumento, int idSerie)                                │
│                                                                              │
│ Retorno: Task<ActionResult<AppResponses<                                     │
│          IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>>>                │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    │ obtiene string alias y string requestId
                                    │ del contexto autenticado
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ SERVICE: IInstrumentoArchivisticoQueryService                                │
│          InstrumentoArchivisticoQueryService                                 │
│                                                                              │
│ ListSubSeriesAsync(int idInstrumento, int idSerie,                           │
│                    string alias, string requestId)                           │
│                                                                              │
│ Retorno: Task<AppResponses<                                                  │
│          IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>>                 │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    │
                                    ▼
                         ┌──────────────────────┐
                         │ ¿idInstrumento <= 0? │
                         └──────────┬───────────┘
                              Sí    │    No
                   ┌────────────────┘    └────────────────┐
                   ▼                                      ▼
        ┌──────────────────────────┐            ┌───────────────────┐
        │ INSTRUMENTO_ID_INVALID   │            │ ¿idSerie <= 0?    │
        │ Controller → HTTP 400    │            └─────────┬─────────┘
        └──────────────────────────┘                 Sí    │    No
                                        ┌────────────────┘    └───────────────┐
                                        ▼                                     ▼
                         ┌──────────────────────────────┐   ┌───────────────────┐
                         │ INSTRUMENTO_SERIE_ID_INVALID │   │ Resolver alcance  │
                         │ Controller → HTTP 400        │   └─────────┬─────────┘
                         └──────────────────────────────┘             │
                                                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ SCOPE POLICY: IInstrumentoArchivisticoScopePolicy                            │
│                                                                              │
│ ResolveAsync(string alias)                                                   │
│ Retorno: Task<InstrumentoArchivisticoScope>                                  │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    │
                                    ▼
                   ┌───────────────────────────────────┐
                   │ ¿UnauthorizedAccessException?     │
                   └───────────────┬───────────────────┘
                              Sí   │   No
                 ┌─────────────────┘   └──────────────────────┐
                 ▼                                            ▼
┌──────────────────────────────────┐       ┌────────────────────────────────────┐
│ INSTRUMENTO_SCOPE_UNRESOLVED     │       │ REPOSITORY                        │
│ Controller → HTTP 403            │       │ IInstrumentoArchivisticoRepository│
└──────────────────────────────────┘       │                                    │
                                           │ GetByIdAsync(int idInstrumento,    │
                                           │              string defaultAlias)  │
                                           │                                    │
                                           │ Retorno:                           │
                                           │ Task<InstrumentoArchivisticoRow?>  │
                                           └─────────────────┬──────────────────┘
                                                             │
                                                             ▼
                         ┌──────────────────────────────────────────────┐
                         │ ¿Instrumento ausente o fuera del            │
                         │ organigrama autorizado?                     │
                         └────────────────────┬─────────────────────────┘
                                        Sí   │   No
                       ┌─────────────────────┘   └─────────────────────┐
                       ▼                                               ▼
┌──────────────────────────────────┐       ┌────────────────────────────────────┐
│ INSTRUMENTO_NOT_FOUND            │       │ REPOSITORY                        │
│ Controller → HTTP 404            │       │ IInstrumentoArchivisticoRepository│
└──────────────────────────────────┘       │                                    │
                                           │ GetSeriesAsync(                    │
                                           │   int idInstrumento,               │
                                           │   int idSerie,                     │
                                           │   IReadOnlyCollection<int>?        │
                                           │       authorizedAreaIds,           │
                                           │   string defaultAlias)             │
                                           │                                    │
                                           │ Retorno:                           │
                                           │ Task<                              │
                                           │   InstrumentoArchivisticoSerieRow?>│
                                           └─────────────────┬──────────────────┘
                                                             │
                                                             ▼
                         ┌──────────────────────────────────────────────┐
                         │ ¿Serie ausente, ajena al instrumento o      │
                         │ fuera de las áreas autorizadas?             │
                         └────────────────────┬─────────────────────────┘
                                        Sí   │   No
                       ┌─────────────────────┘   └─────────────────────┐
                       ▼                                               ▼
┌──────────────────────────────────┐       ┌────────────────────────────────────┐
│ INSTRUMENTO_SERIE_NOT_FOUND      │       │ REPOSITORY                        │
│ Controller → HTTP 404            │       │ IInstrumentoArchivisticoRepository│
└──────────────────────────────────┘       │                                    │
                                           │ ListSubSeriesAsync(                │
                                           │   int idInstrumento,               │
                                           │   int idSerie,                     │
                                           │   string defaultAlias)             │
                                           │                                    │
                                           │ Retorno:                           │
                                           │ Task<IReadOnlyList<                │
                                           │   InstrumentoArchivisticoSubSerie  │
                                           │   Row>>                            │
                                           └─────────────────┬──────────────────┘
                                                             │
                                                             ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ SERVICE: mapea InstrumentoArchivisticoSubSerieRow                            │
│                  → InstrumentoArchivisticoSubSerieDto                        │
│                                                                              │
│ Resultado: AppResponses<IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>   │
│ Se ordena por nombre ASC, luego por ID ASC; meta.total contiene el total.     │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    │
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ CONTROLLER → CLIENTE                                                         │
│                                                                              │
│ HTTP 200                                                                     │
│ ActionResult<AppResponses<                                                   │
│     IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>>                      │
└──────────────────────────────────────────────────────────────────────────────┘

Excepción técnica en ResolveAsync, GetByIdAsync, GetSeriesAsync
o ListSubSeriesAsync:

[Excepción técnica]
        │
        ▼
[InstrumentoArchivisticoQueryService.ListSubSeriesAsync(...)]
        │ INSTRUMENTO_SUBSERIES_LIST_FAILED
        ▼
[InstrumentosArchivisticosController.ListSubSeries(...)]
        │
        ▼
[Cliente: HTTP 500]
```
