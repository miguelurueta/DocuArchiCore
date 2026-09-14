# Clases

Convención: `[CODE]` identifica tipos compilados; `..|>` implementación y `-->` dependencia.

```mermaid
classDiagram
    class InstrumentosArchivisticosController[CODE]
    class IRequestCorrelationContext[CODE]
    class RequestCorrelationContext[CODE]
    class IInstrumentoArchivisticoRetencionService[CODE]
    class InstrumentoArchivisticoRetencionService[CODE]
    class IInstrumentoArchivisticoRetencionRepository[CODE]
    class InstrumentoArchivisticoRetencionRepository[CODE]
    class InstrumentoArchivisticoRetencionRules[CODE]
    class InstrumentoArchivisticoRetencionDto[CODE]
    class InstrumentoRetencionInstrumentRow[CODE]
    class InstrumentoRetencionConfigurationRow[CODE]
    RequestCorrelationContext ..|> IRequestCorrelationContext
    InstrumentoArchivisticoRetencionService ..|> IInstrumentoArchivisticoRetencionService
    InstrumentoArchivisticoRetencionRepository ..|> IInstrumentoArchivisticoRetencionRepository
    InstrumentosArchivisticosController --> IRequestCorrelationContext
    InstrumentosArchivisticosController --> IInstrumentoArchivisticoRetencionService
    InstrumentoArchivisticoRetencionService --> IInstrumentoArchivisticoRetencionRepository
    InstrumentoArchivisticoRetencionService --> InstrumentoArchivisticoRetencionRules
    InstrumentoArchivisticoRetencionService --> InstrumentoArchivisticoRetencionDto
    IInstrumentoArchivisticoRetencionRepository --> InstrumentoRetencionInstrumentRow
    IInstrumentoArchivisticoRetencionRepository --> InstrumentoRetencionConfigurationRow
```
