# Secuencia exacta

Vigencia SCRUM-424: Cliente -> GET ciclos(instrumento) -> Controller -> Service(instrumento/tipo) -> Repository(ciclos del tipo) -> 200/404. Cambio de instrumento -> limpiar ciclo, serie y subserie.

```mermaid
sequenceDiagram
  participant U as EXT: Cliente
  participant C as CODE: InstrumentosArchivisticosController
  participant CU as CODE: ICurrentUserService
  participant S as CODE: InstrumentoArchivisticoCicloService
  participant R as CODE: InstrumentoArchivisticoCicloRepository
  U->>C: GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos
  C->>CU: ResolveUsuarioIdOrThrow()
  CU-->>C: int
  C->>CU: ResolveAliasOrThrow()
  CU-->>C: string
  C->>S: ListCyclesAsync(int,string,string)
  alt idInstrumento menor o igual a cero
  S-->>C: AppResponses 400
  else identificador válido
  S->>R: GetInstrumentAsync(int,string)
  R-->>S: InstrumentoArchivisticoCicloContextRow nullable
  alt instrumento inexistente
  S-->>C: AppResponses 404
  else instrumento existente
  S->>R: ListCyclesAsync(int,string)
  R-->>S: IReadOnlyList InstrumentoArchivisticoCicloRow
  S-->>C: AppResponses List CicloArchivoDto
  C-->>U: 200 o 500 sanitizado
  end
  end
```

CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos.InstrumentosArchivisticosController.ListCycles(System.Int32) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.CicloArchivoDto>>>>

CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService.ResolveUsuarioIdOrThrow() : System.Int32

CODE-REF: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService.ResolveAliasOrThrow() : System.String

CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloService.ListCyclesAsync(System.Int32,System.String,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.CicloArchivoDto>>>

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloRepository.GetInstrumentAsync(System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloContextRow?>

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloRepository.ListCyclesAsync(System.Int32,System.String) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloRow>>
