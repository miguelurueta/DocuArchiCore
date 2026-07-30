# Clases Y Dependencias

```mermaid
classDiagram
    class ConsultaPreviaRadicadoController
    class IConsultaPreviaRadicadoService
    class ConsultaPreviaRadicadoErrorResponseFactory
    class ConsultaPreviaRadicadoRepository
    class ConsultaPreviaRadicadoActionRepository
    class ConsultaPreviaRadicadoArchitectureTests

    ConsultaPreviaRadicadoController --> IConsultaPreviaRadicadoService
    ConsultaPreviaRadicadoController --> ConsultaPreviaRadicadoErrorResponseFactory
    ConsultaPreviaRadicadoArchitectureTests ..> ConsultaPreviaRadicadoController
    ConsultaPreviaRadicadoArchitectureTests ..> ConsultaPreviaRadicadoRepository
    ConsultaPreviaRadicadoArchitectureTests ..> ConsultaPreviaRadicadoActionRepository
```
