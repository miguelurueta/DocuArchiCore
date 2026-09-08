# Secuencia

```mermaid
sequenceDiagram
  actor UI
  participant API as ContextoController
  participant SVC as ContextoService/Resolver
  participant REP as ContextoRepository
  participant DB as MySQL
  participant LIST as ListaDocumentos API
  UI->>API: GET contexto(radicado, fuente)
  API->>SVC: ResolveAsync(request)
  SVC->>REP: consulta parametrizada
  REP->>DB: QueryOptions/DapperCrud
  DB-->>REP: candidato y campo
  REP-->>SVC: resultado interno
  SVC-->>API: DTO canónico
  API-->>UI: AppResponses 200
  UI->>LIST: POST query(contexto)
  LIST->>DB: documentos por gabinete/campo/radicado
  DB-->>LIST: filas y total
  LIST-->>UI: Rows + Pagination
```
