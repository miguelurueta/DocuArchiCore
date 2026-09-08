# Clases

```mermaid
classDiagram
  class ConsultaPreviaRadicadoCampoCopiableDto {
    +valor
    +referencia?
  }
  class ConsultaPreviaRadicadoReferenciaEspecialDto {
    +rol
    +tipo
    +id
    +nombreCampoIdDestino
  }
  class ConsultaPreviaRadicadoActionService
  class ConsultaPreviaRadicadoActionRepository
  ConsultaPreviaRadicadoCampoCopiableDto --> ConsultaPreviaRadicadoReferenciaEspecialDto
  ConsultaPreviaRadicadoActionService --> ConsultaPreviaRadicadoActionRepository
```
