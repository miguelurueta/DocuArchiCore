# Secuencias reales

Vigencia SCRUM-424: Cliente -> GET instrumentos(global o contexto) -> Controller -> Service(scope) -> Repository(activo+serie pública) -> 200. Cambio de instrumento -> limpiar ciclo, serie y subserie.

Convención: `EXT:` actor externo, `CODE:` clase/interfaz o método existente, `CONCEPT:` decisión/resultado. Las firmas C# se declaran en `diagram-contract.json` para validación estructural.

## Listado

```mermaid
sequenceDiagram
  participant EXT as EXT: Cliente HTTP autenticado
  participant CTRL as CODE: InstrumentosArchivisticosController
  participant USER as CODE: ICurrentUserService
  participant SVC as CODE: InstrumentoArchivisticoQueryService
  participant POLICY as CODE: InstrumentoArchivisticoScopePolicy
  participant REPO as CODE: InstrumentoArchivisticoRepository
  participant ENGINE as CODE: IDapperCrudEngine
  EXT->>CTRL: List(bool soloActivos = true)
  CTRL->>USER: ResolveAliasOrThrow()
  USER-->>CTRL: string alias
  CTRL->>SVC: ListAsync(bool soloActivos, string alias, string requestId)
  SVC->>POLICY: ResolveAsync(string alias)
  POLICY->>USER: HasPermission(string permission)
  USER-->>POLICY: bool
  alt Tiene GA_MANAGER_GESTION
    POLICY-->>SVC: Task<InstrumentoArchivisticoScope> GLOBAL
  else Usuario restringido
    POLICY->>REPO: GetActiveOrganigramaAsync(string defaultAlias)
    REPO->>ENGINE: GetAllAsync<ActiveOrganigramaRow>(QueryOptions options)
    ENGINE-->>REPO: Task<QueryResult<ActiveOrganigramaRow>>
    alt ID activo mayor que cero
      REPO-->>POLICY: Task<int?>
      POLICY-->>SVC: Task<InstrumentoArchivisticoScope> ORGANIGRAMA
    else Sin organigrama activo
      POLICY--xSVC: UnauthorizedAccessException
    end
  end
  SVC->>REPO: ListAsync(int? idOrganigrama, bool soloActivos, string defaultAlias)
  REPO->>ENGINE: GetAllAsync<InstrumentoArchivisticoRow>(QueryOptions options)
  ENGINE-->>REPO: Task<QueryResult<InstrumentoArchivisticoRow>>
  alt Consulta correcta
    REPO-->>SVC: Task<IReadOnlyList<InstrumentoArchivisticoRow>>
    SVC-->>CTRL: Task<AppResponses<IReadOnlyList<InstrumentoArchivisticoDto>>>
    CTRL-->>EXT: ActionResult HTTP 200
  else Scope o repository falla
    SVC-->>CTRL: AppResponses con error 403 o 500
    CTRL-->>EXT: ActionResult HTTP 403 o 500
  end
```

## Detalle

```mermaid
sequenceDiagram
  participant EXT as EXT: Cliente HTTP autenticado
  participant CTRL as CODE: InstrumentosArchivisticosController
  participant SVC as CODE: InstrumentoArchivisticoQueryService
  participant POLICY as CODE: InstrumentoArchivisticoScopePolicy
  participant REPO as CODE: InstrumentoArchivisticoRepository
  EXT->>CTRL: GetById(int idInstrumento)
  CTRL->>SVC: GetByIdAsync(int idInstrumento, string alias, string requestId)
  alt idInstrumento menor o igual a cero
    SVC-->>CTRL: AppResponses error INSTRUMENTO_ID_INVALID
    CTRL-->>EXT: HTTP 400
  else ID válido
    SVC->>POLICY: ResolveAsync(string alias)
    SVC->>REPO: GetByIdAsync(int idInstrumento, string defaultAlias)
    alt Fila inexistente o fuera del scope
      SVC-->>CTRL: AppResponses error INSTRUMENTO_NOT_FOUND
      CTRL-->>EXT: HTTP 404
    else Fila autorizada
      SVC-->>CTRL: Task<AppResponses<InstrumentoArchivisticoDetalleDto>>
      CTRL-->>EXT: HTTP 200
    end
  end
```

Trazabilidad: archivos de controller, query service, scope policy y repository inventariados en `../10-Inventario-Tecnico.md`.
