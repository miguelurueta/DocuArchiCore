# Clases e interfaces AS-BUILT

Cada clase es `CODE:` y se resuelve contra el assembly y archivo declarados en `diagram-contract.json`. Las flechas discontinuas representan implementación; las continuas, dependencia.

```mermaid
classDiagram
  class ConsultaPreviaRadicadoController
  class IConsultaPreviaRadicadoService
  class ConsultaPreviaRadicadoService
  class IConsultaPreviaRadicadoAutocompleteService
  class ConsultaPreviaRadicadoAutocompleteService
  class IConsultaPreviaRadicadoAutocompleteCatalog
  class ConsultaPreviaRadicadoAutocompleteCatalog
  class IConsultaPreviaRadicadoFieldResolver
  class ConsultaPreviaRadicadoFieldResolver
  class IConsultaPreviaRadicadoAutocompleteProvider
  class ConsultaPreviaRadicadoDistinctValuesProvider
  class ConsultaPreviaRadicadoNumberProvider
  class ConsultaPreviaRadicadoRemitenteProvider
  class ConsultaPreviaRadicadoDestinatarioProvider
  class IConsultaPreviaRadicadoAutocompleteRepository
  class ConsultaPreviaRadicadoAutocompleteRepository
  class ConsultaPreviaRadicadoAutocompleteRequestDto
  class ConsultaPreviaRadicadoAutocompleteResponseDto
  class ConsultaPreviaRadicadoAutocompleteItemDto
  class ConsultaPreviaRadicadoAutocompleteQuery
  class ConsultaPreviaRadicadoAutocompleteResult
  ConsultaPreviaRadicadoController --> IConsultaPreviaRadicadoService
  ConsultaPreviaRadicadoService ..|> IConsultaPreviaRadicadoService
  ConsultaPreviaRadicadoService --> IConsultaPreviaRadicadoAutocompleteService
  ConsultaPreviaRadicadoAutocompleteService ..|> IConsultaPreviaRadicadoAutocompleteService
  ConsultaPreviaRadicadoAutocompleteService --> IConsultaPreviaRadicadoAutocompleteCatalog
  ConsultaPreviaRadicadoAutocompleteCatalog ..|> IConsultaPreviaRadicadoAutocompleteCatalog
  ConsultaPreviaRadicadoAutocompleteCatalog --> IConsultaPreviaRadicadoFieldResolver
  ConsultaPreviaRadicadoFieldResolver ..|> IConsultaPreviaRadicadoFieldResolver
  ConsultaPreviaRadicadoDistinctValuesProvider ..|> IConsultaPreviaRadicadoAutocompleteProvider
  ConsultaPreviaRadicadoNumberProvider ..|> IConsultaPreviaRadicadoAutocompleteProvider
  ConsultaPreviaRadicadoRemitenteProvider ..|> IConsultaPreviaRadicadoAutocompleteProvider
  ConsultaPreviaRadicadoDestinatarioProvider ..|> IConsultaPreviaRadicadoAutocompleteProvider
  ConsultaPreviaRadicadoDistinctValuesProvider --> IConsultaPreviaRadicadoAutocompleteRepository
  ConsultaPreviaRadicadoAutocompleteRepository ..|> IConsultaPreviaRadicadoAutocompleteRepository
  ConsultaPreviaRadicadoAutocompleteService --> ConsultaPreviaRadicadoAutocompleteRequestDto
  ConsultaPreviaRadicadoAutocompleteService --> ConsultaPreviaRadicadoAutocompleteResponseDto
  ConsultaPreviaRadicadoAutocompleteResponseDto --> ConsultaPreviaRadicadoAutocompleteItemDto
  IConsultaPreviaRadicadoAutocompleteProvider --> ConsultaPreviaRadicadoAutocompleteQuery
  IConsultaPreviaRadicadoAutocompleteProvider --> ConsultaPreviaRadicadoAutocompleteResult
```

Los métodos y firmas exactas de estas relaciones están inventariados en `10-Inventario-Tecnico.md` y verificados estructuralmente por la prueba documental.

<!-- CODE-REF: MiApp.Services.Service.Radicacion.ConsultaPrevia.Fields.IConsultaPreviaRadicadoFieldResolver.ResolveAllowedFields(System.Collections.Generic.IReadOnlyList<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCampoDto>) : System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoCampoPermitido> -->
