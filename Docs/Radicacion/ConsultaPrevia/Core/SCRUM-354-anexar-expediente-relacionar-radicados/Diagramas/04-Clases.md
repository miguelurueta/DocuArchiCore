# Clases

```mermaid
classDiagram
    class ConsultaPreviaRadicadoController {
      +AnexarExpedienteAsync(request, cancellationToken)
      +RelacionarAsync(request, cancellationToken)
    }
    class IConsultaPreviaRadicadoService {
      +AnexarExpedienteAsync(...)
      +RelacionarAsync(...)
    }
    class IConsultaPreviaRadicadoActionService {
      +AnexarExpedienteAsync(...)
      +RelacionarAsync(...)
    }
    class IConsultaPreviaRadicadoActionRepository {
      +GetRadicadoAsync(...)
      +AnexarExpedienteAsync(...)
      +RelacionarRadicadosAsync(...)
    }
    class ConsultaPreviaRadicadoAnexarExpedienteRequestDto
    class ConsultaPreviaRadicadoRelacionRequestDto
    class ConsultaPreviaRadicadoRelacionResult

    ConsultaPreviaRadicadoController --> IConsultaPreviaRadicadoService
    IConsultaPreviaRadicadoService --> IConsultaPreviaRadicadoActionService
    IConsultaPreviaRadicadoActionService --> IConsultaPreviaRadicadoActionRepository
    IConsultaPreviaRadicadoActionService --> ConsultaPreviaRadicadoRelacionResult
    ConsultaPreviaRadicadoController --> ConsultaPreviaRadicadoAnexarExpedienteRequestDto
    ConsultaPreviaRadicadoController --> ConsultaPreviaRadicadoRelacionRequestDto
```

