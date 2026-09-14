# Clases

`[CODE]` identifica tipos compilados; `..|>` implementación y `-->` dependencia.

```mermaid
classDiagram
    class InstrumentosArchivisticosController[CODE]
    class IInstrumentoArchivisticoRetencionService[CODE]
    class InstrumentoArchivisticoRetencionService[CODE]
    class IInstrumentoArchivisticoRetencionRepository[CODE]
    class InstrumentoArchivisticoRetencionRepository[CODE]
    class InstrumentoArchivisticoRetencionRules[CODE]
    class InstrumentoArchivisticoRetencionDto[CODE]
    InstrumentoArchivisticoRetencionService ..|> IInstrumentoArchivisticoRetencionService
    InstrumentoArchivisticoRetencionRepository ..|> IInstrumentoArchivisticoRetencionRepository
    InstrumentosArchivisticosController --> IInstrumentoArchivisticoRetencionService
    InstrumentoArchivisticoRetencionService --> IInstrumentoArchivisticoRetencionRepository
    InstrumentoArchivisticoRetencionService --> InstrumentoArchivisticoRetencionRules
    InstrumentoArchivisticoRetencionRules --> InstrumentoArchivisticoRetencionDto
```
