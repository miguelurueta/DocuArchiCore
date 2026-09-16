# Secuencia AS-BUILT

Convención: `EXTERNAL:` no se resuelve contra código; cada participante `CODE:` debe resolverse mediante `diagram-contract.json`; las condiciones son `CONCEPT:`.

```mermaid
sequenceDiagram
  actor Cliente as EXTERNAL: Cliente autenticado
  participant C as CODE: ConsultaPreviaRadicadoController
  participant F as CODE: IConsultaPreviaRadicadoService
  participant S as CODE: ConsultaPreviaRadicadoAutocompleteService
  participant E as CODE: IConsultaPreviaRadicadoEstructuraService
  participant A as CODE: ConsultaPreviaRadicadoAutocompleteCatalog
  participant P as CODE: IConsultaPreviaRadicadoAutocompleteProvider
  participant R as CODE: IConsultaPreviaRadicadoAutocompleteRepository
  participant D as EXTERNAL: IDapperCrudEngine
  Cliente->>C: POST idPlantilla: long, nombreCanonico: string, body: AutocompleteRequestDto
  alt CONCEPT: body nulo o claims invalidos
    C-->>Cliente: HTTP 400 AppResponses
  else CONCEPT: frontera valida
    C->>F: GetAutocompleteAsync(long,string,request,string,long,string,CancellationToken)
    F->>S: GetAutocompleteAsync(long,string,request,string,long,string,CancellationToken)
    S->>E: GetEstructuraAsync(long,string,string,long,string,CancellationToken)
    alt CONCEPT: estructura no autorizada
      S-->>C: failure CAMPO_NO_PERMITIDO
    else CONCEPT: estructura valida
      S->>A: Resolve(string,IReadOnlyList de CampoDto)
      alt CONCEPT: policy nula texto corto o provider ausente
        S-->>C: failure HTTP 400
      else CONCEPT: policy valida
        S->>P: GetValuesAsync(AutocompleteQuery,string,string,CancellationToken)
        P->>R: GetDistinctValuesAsync(AutocompleteQuery,string,string,CancellationToken)
        R->>D: GetAllAsync de AutocompleteRow con QueryOptions
        D-->>R: OperationResult con filas
        R-->>P: Task de AutocompleteResult
        P-->>S: Task de AutocompleteResult
        S-->>C: Task de AppResponses de AutocompleteResponseDto
        C-->>Cliente: HTTP 200 o 500
      end
    end
  end
```

<!-- CODE-REF: MiApp.Services.Service.Radicacion.ConsultaPrevia.Core.IConsultaPreviaRadicadoService.GetAutocompleteAsync(System.Int64,System.String,MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteRequestDto,System.String,System.Int64,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResponseDto>> -->
<!-- CODE-REF: MiApp.Services.Service.Radicacion.ConsultaPrevia.Autocomplete.ConsultaPreviaRadicadoAutocompleteService.GetAutocompleteAsync(System.Int64,System.String,MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteRequestDto,System.String,System.Int64,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResponseDto>> -->
<!-- CODE-REF: MiApp.Services.Service.Radicacion.ConsultaPrevia.Estructura.IConsultaPreviaRadicadoEstructuraService.GetEstructuraAsync(System.Int64,System.String,System.String,System.Int64,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoEstructuraDto>> -->
<!-- CODE-REF: MiApp.Services.Service.Radicacion.ConsultaPrevia.Autocomplete.IConsultaPreviaRadicadoAutocompleteProvider.GetValuesAsync(MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteQuery,System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Radicador.ConsultaPrevia.Autocomplete.IConsultaPreviaRadicadoAutocompleteRepository.GetDistinctValuesAsync(MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteQuery,System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoAutocompleteResult> -->
