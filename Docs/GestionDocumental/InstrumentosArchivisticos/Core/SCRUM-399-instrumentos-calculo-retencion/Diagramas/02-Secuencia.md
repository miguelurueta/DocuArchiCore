# Secuencia real

Convención: `CODE:` identifica tipos compilados, `EXT:` actores externos y `CONCEPT:` conceptos. Cada `CODE-REF` declara una firma exacta que se valida por reflexión.

```mermaid
sequenceDiagram
    participant Client as EXT: Cliente JWT
    participant Controller as CODE: InstrumentosArchivisticosController
    participant Context as CODE: IRequestCorrelationContext
    participant Service as CODE: IInstrumentoArchivisticoRetencionService
    participant Repository as CODE: IInstrumentoArchivisticoRetencionRepository
    participant Rules as CODE: InstrumentoArchivisticoRetencionRules
    Client->>Controller: GET idInstrumento idSerie idSubSerie fechaBase
    Controller->>Context: RequestId
    Controller->>Service: CalculateAsync
    alt entrada o contexto inválido
        Service-->>Controller: AppResponses 400 o 403
    else entrada válida
        Service->>Repository: GetInstrumentAsync
        alt instrumento ausente o tipo no soportado
            Service-->>Controller: AppResponses 404 o 422
        else instrumento TRD o TVD
            Service->>Repository: GetSeriesRetentionAsync
            alt subserie informada
                Service->>Repository: GetSubSeriesRetentionAsync
            else usar configuración de serie
                Repository-->>Service: InstrumentoRetencionConfigurationRow
            end
            Service->>Rules: Calculate
            Rules-->>Service: InstrumentoArchivisticoRetencionDto
            Service-->>Controller: AppResponses success o warning
        end
    end
    Controller-->>Client: HTTP y AppResponses
```

CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos.InstrumentosArchivisticosController.GetRetention(System.Int32,System.Int32,System.Nullable<System.Int32>,System.String) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRetencionDto>>>

CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoRetencionService.CalculateAsync(System.Int32,System.Int32,System.Nullable<System.Int32>,System.String,System.String,System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRetencionDto>>

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoRetencionRepository.GetInstrumentAsync(System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoRetencionInstrumentRow?>

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoRetencionRepository.GetSeriesRetentionAsync(System.Int32,System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoRetencionConfigurationRow?>

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoRetencionRepository.GetSubSeriesRetentionAsync(System.Int32,System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoRetencionConfigurationRow?>

CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRetencionRules.Calculate(System.Int32,System.Int32,System.Int32,System.Nullable<System.Int32>,System.DateTime,MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoRetencionConfigurationRow) : MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoRetencionDto

Véase el [flujo textual detallado](../03-Flujo-Tecnico-Detallado.md).
