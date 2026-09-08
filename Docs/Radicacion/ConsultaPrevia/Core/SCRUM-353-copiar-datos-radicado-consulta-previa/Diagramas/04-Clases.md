# Clases

```mermaid
classDiagram
  class ConsultaPreviaRadicadoController {
    +CopiarDatosAsync(request, cancellationToken)
  }
  class IConsultaPreviaRadicadoService {
    +CopiarDatosAsync(request, defaultDbAlias, usuarioId, requestId, cancellationToken)
  }
  class ConsultaPreviaRadicadoActionService {
    +CopiarDatosAsync(request, defaultDbAlias, usuarioId, requestId, cancellationToken)
    -BuildCampoMapping(origen, destino, command)
    -ResolverReferenciasEspecialesAsync(mapping, command, alias, requestId, cancellationToken)
    -DetectSobrescritura(actuales, destinoCampo, nuevoValor)
  }
  class ConsultaPreviaRadicadoCopiarDatosRequestDto
  class ConsultaPreviaRadicadoCopiarDatosResponseDto
  class ConsultaPreviaRadicadoCampoCopiableDto
  class ConsultaPreviaRadicadoReferenciaEspecialDto
  class ConsultaPreviaRadicadoCampoNoMapeadoDto
  class ConsultaPreviaRadicadoCopiarDatosCommand
  class ConsultaPreviaRadicadoCopiarDatosResult
  class IConsultaPreviaRadicadoDetalleService
  class IConsultaPreviaRadicadoEstructuraService
  class IConsultaPreviaRadicadoActionRepository
  class IRemitDestInternoR

  ConsultaPreviaRadicadoController --> IConsultaPreviaRadicadoService
  IConsultaPreviaRadicadoService --> ConsultaPreviaRadicadoActionService
  ConsultaPreviaRadicadoActionService --> IConsultaPreviaRadicadoDetalleService
  ConsultaPreviaRadicadoActionService --> IConsultaPreviaRadicadoEstructuraService
  ConsultaPreviaRadicadoActionService --> IConsultaPreviaRadicadoActionRepository
  ConsultaPreviaRadicadoActionService --> IRemitDestInternoR
  ConsultaPreviaRadicadoActionService --> ConsultaPreviaRadicadoCopiarDatosResult
  ConsultaPreviaRadicadoCopiarDatosResponseDto --> ConsultaPreviaRadicadoCampoCopiableDto
  ConsultaPreviaRadicadoCampoCopiableDto --> ConsultaPreviaRadicadoReferenciaEspecialDto
  ConsultaPreviaRadicadoCopiarDatosResponseDto --> ConsultaPreviaRadicadoCampoNoMapeadoDto
```

