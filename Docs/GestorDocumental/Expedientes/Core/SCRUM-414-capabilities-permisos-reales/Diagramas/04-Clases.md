# Clases

Convención: `[CODE]` son tipos del código; `[EXTERNAL]` y `[CONCEPT]` no participan en este diagrama estructural.

```mermaid
classDiagram
  class CapacidadesExpedientesController {
    +Get(CancellationToken) Task
  }
  class IExpedienteService {
    <<interface>>
    +CapabilitiesAsync(string, CancellationToken) Task
  }
  class ExpedienteService {
    +CapabilitiesAsync(string, CancellationToken) Task
  }
  class ICurrentUserService {
    <<interface>>
    +GetUserId() string
    +GetAlias() string
    +HasPermission(string) bool
  }
  class IInstrumentoArchivisticoScopePolicy {
    <<interface>>
    +ResolveAsync(string) Task
  }
  class ExpedienteCapabilitiesDto {
    +bool PuedeConsultar
    +bool PuedeRelacionar
    +bool PuedeCrear
    +bool PuedeEditar
    +bool PuedeVerInstrumentosGlobales
    +string ScopeInstrumentos
  }
  CapacidadesExpedientesController --> IExpedienteService
  IExpedienteService <|.. ExpedienteService
  ExpedienteService --> ICurrentUserService
  ExpedienteService --> IInstrumentoArchivisticoScopePolicy
  ExpedienteService --> ExpedienteCapabilitiesDto
```

- CODE-TYPE: DocuArchi.Api.Controllers.GestorDocumental.Expedientes.CapacidadesExpedientesController
- CODE-TYPE: MiApp.Services.Service.GestorDocumental.Expedientes.IExpedienteService
- CODE-TYPE: MiApp.Services.Service.GestorDocumental.Expedientes.ExpedienteService
- CODE-TYPE: MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.ICurrentUserService
- CODE-TYPE: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.IInstrumentoArchivisticoScopePolicy
- CODE-TYPE: MiApp.DTOs.DTOs.GestorDocumental.Expedientes.ExpedienteCapabilitiesDto

