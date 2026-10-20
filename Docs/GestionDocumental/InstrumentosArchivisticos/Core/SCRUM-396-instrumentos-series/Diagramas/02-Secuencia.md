# Secuencia real

Vigencia SCRUM-424: Cliente -> GET series(instrumento, área) -> Controller -> Service(scope) -> Repository(tupla exacta) -> 200/403/404. Cambio de área/instrumento -> limpiar serie y subserie.

Convención: `EXT:` actor externo; `CODE:` símbolo compilado; `CONCEPT:` condición o resultado.

```mermaid
sequenceDiagram
  participant EXT as EXT: Cliente autenticado
  participant CTRL as CODE: InstrumentosArchivisticosController
  participant USER as CODE: ICurrentUserService
  participant SVC as CODE: InstrumentoArchivisticoQueryService
  participant POLICY as CODE: InstrumentoArchivisticoScopePolicy
  participant REPO as CODE: InstrumentoArchivisticoRepository
  participant ENGINE as CODE: IDapperCrudEngine
  EXT->>CTRL: ListSeries(int idInstrumento, int areaId) : Task<ActionResult<AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>>>
  CTRL->>USER: ResolveUsuarioIdOrThrow() : int
  USER-->>CTRL: int
  CTRL->>USER: ResolveAliasOrThrow()
  USER-->>CTRL: string
  CTRL->>SVC: ListSeriesAsync(int idInstrumento, int idArea, string alias, string requestId) : Task<AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>>
  alt idInstrumento o areaId menor o igual a cero
    SVC-->>CTRL: AppResponses error 400
  else ID válido
    SVC->>POLICY: ResolveAsync(string alias) : Task<InstrumentoArchivisticoScope>
    POLICY->>USER: HasPermission(string permission) : bool
    USER-->>POLICY: bool
    alt Manager
      POLICY-->>SVC: InstrumentoArchivisticoScope global
    else Restringido
      POLICY->>USER: ResolveUsuarioIdOrThrow() : int
      USER-->>POLICY: int
      POLICY->>REPO: GetUserPrimaryAreaAsync(int idUsuario, string defaultAlias) : Task<UserPrimaryAreaRow?>
      REPO-->>POLICY: Task<UserPrimaryAreaRow?>
      POLICY->>POLICY: CONCEPT: Exigir área principal activa y pública con organigrama válido
      POLICY->>REPO: GetAuthorizedAreaIdsAsync(int idUsuario, int idOrganigrama, string defaultAlias) : Task<IReadOnlyList<int>>
      REPO-->>POLICY: Task<IReadOnlyList<int>>
      alt El conjunto no incluye el área principal
        POLICY--xSVC: UnauthorizedAccessException
      else Con áreas
        POLICY-->>SVC: InstrumentoArchivisticoScope restringido
      end
    end
    SVC->>REPO: GetByIdAsync(int idInstrumento, string defaultAlias) : Task<InstrumentoArchivisticoRow?>
    alt Instrumento inexistente o invisible
      SVC-->>CTRL: AppResponses error 404
    else Instrumento autorizado
      SVC->>SVC: CONCEPT: Verificar área autorizada y selección válida para la tupla instrumento-área
      SVC->>REPO: ListSeriesAsync(int idInstrumento, int idArea, IReadOnlyCollection<int>? authorizedAreaIds, string defaultAlias) : Task<IReadOnlyList<InstrumentoArchivisticoSerieRow>>
      REPO->>ENGINE: GetAllAsync<InstrumentoArchivisticoSerieRow>(QueryOptions _Option) : Task<QueryResult<InstrumentoArchivisticoSerieRow>>
      ENGINE-->>REPO: Task<QueryResult<InstrumentoArchivisticoSerieRow>>
      REPO-->>SVC: Task<IReadOnlyList<InstrumentoArchivisticoSerieRow>>
      SVC-->>CTRL: Task<AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>>
      CTRL-->>EXT: HTTP 200
    end
  end
```

El argumento de áreas es `null` para manager y una colección calculada para restringido. TRD/TVD no generan ramas distintas. Los tipos se muestran con alias C#; `diagram-contract.json` conserva los nombres CLR completos usados por la prueba estructural.

Referencias exactas para validación automática (nombres CLR; permiten distinguir sobrecargas):

<!-- CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos.InstrumentosArchivisticosController.ListSeries(System.Int32,System.Int32) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoSerieDto>>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoQueryService.ListSeriesAsync(System.Int32,System.Int32,System.String,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoSerieDto>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoScopePolicy.ResolveAsync(System.String) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoScope> -->
<!-- CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService.HasPermission(System.String) : System.Boolean -->
<!-- CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService.ResolveAliasOrThrow() : System.String -->
<!-- CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService.ResolveUsuarioIdOrThrow() : System.Int32 -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRepository.GetUserPrimaryAreaAsync(System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.UserPrimaryAreaRow?> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRepository.GetAuthorizedAreaIdsAsync(System.Int32,System.Int32,System.String) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<System.Int32>> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRepository.GetByIdAsync(System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRow?> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRepository.ListSeriesAsync(System.Int32,System.Int32,System.Collections.Generic.IReadOnlyCollection<System.Int32>?,System.String) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoSerieRow>> -->
<!-- CODE-REF: MiApp.Repository.DataAccess.IDapperCrudEngine.GetAllAsync(MiApp.Repository.DataAccess.QueryOptions) : System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<T>> -->
