# Clases

```mermaid
classDiagram
  class ConsultaPreviaRadicadoController {
    +GetDetalleAsync()
  }
  class IConsultaPreviaRadicadoService {
    +GetDetalleAsync()
  }
  class ConsultaPreviaRadicadoDetalleService {
    +GetDetalleAsync()
  }
  class IConsultaPreviaRadicadoRepository {
    +GetDetalleRadicadoAsync()
  }
  class ConsultaPreviaRadicadoDetalleDto
  class ConsultaPreviaRadicadoDetalleQuery
  class ConsultaPreviaRadicadoDetalleResult
  ConsultaPreviaRadicadoController --> IConsultaPreviaRadicadoService
  IConsultaPreviaRadicadoService --> ConsultaPreviaRadicadoDetalleDto
  ConsultaPreviaRadicadoDetalleService --> IConsultaPreviaRadicadoRepository
  ConsultaPreviaRadicadoDetalleService --> ConsultaPreviaRadicadoDetalleQuery
  IConsultaPreviaRadicadoRepository --> ConsultaPreviaRadicadoDetalleResult
```

