# Secuencia

```mermaid
sequenceDiagram
  participant FE as Frontend AppTable
  participant API as TramiteController
  participant SVC as ListaRadicadosPendientesService
  participant MAP as AutoMapper
  participant REP as ListaRadicadosPendientesRepository
  participant DB as Base de datos

  FE->>API: POST /api/tramite/tramites/apListaRadicadosPendientes
  API->>API: valida claims usuarioid y defaulalias
  API->>SVC: SolicitaListaRadicadosPendientes(usuario, alias, request)
  SVC->>SVC: normaliza page, pageSize, search, sort
  SVC->>REP: consulta filas pendientes
  REP->>DB: QueryOptions + parametros + join tipo_doc_entrante
  DB-->>REP: rows
  REP-->>SVC: ListaRadicadosPendientesRow
  SVC->>REP: cuenta total filtrado
  REP->>DB: COUNT(*) parametrizado
  DB-->>REP: total
  SVC->>MAP: map rows a DTO
  MAP-->>SVC: ListaRadicadosPendientesDto
  SVC-->>API: AppResponses<DynamicUiTableDto>
  API-->>FE: 200 OK
```

