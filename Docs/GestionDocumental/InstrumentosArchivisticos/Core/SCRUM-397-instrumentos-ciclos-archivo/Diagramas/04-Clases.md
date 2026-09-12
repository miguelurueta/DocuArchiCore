# Clases implementadas

```mermaid
classDiagram
  class InstrumentosArchivisticosController["CODE: InstrumentosArchivisticosController"]
  class IInstrumentoArchivisticoCicloService["CODE: IInstrumentoArchivisticoCicloService"]
  class InstrumentoArchivisticoCicloService["CODE: InstrumentoArchivisticoCicloService"]
  class IInstrumentoArchivisticoCicloRepository["CODE: IInstrumentoArchivisticoCicloRepository"]
  class InstrumentoArchivisticoCicloRepository["CODE: InstrumentoArchivisticoCicloRepository"]
  class IDapperCrudEngine["CODE: IDapperCrudEngine"]
  class CicloArchivoDto["CODE: CicloArchivoDto"]
  class InstrumentoArchivisticoCicloContextRow["CODE: InstrumentoArchivisticoCicloContextRow"]
  class InstrumentoArchivisticoCicloRow["CODE: InstrumentoArchivisticoCicloRow"]
  InstrumentosArchivisticosController --> IInstrumentoArchivisticoCicloService
  InstrumentoArchivisticoCicloService ..|> IInstrumentoArchivisticoCicloService
  InstrumentoArchivisticoCicloService --> IInstrumentoArchivisticoCicloRepository
  InstrumentoArchivisticoCicloService --> CicloArchivoDto
  InstrumentoArchivisticoCicloRepository ..|> IInstrumentoArchivisticoCicloRepository
  InstrumentoArchivisticoCicloRepository --> IDapperCrudEngine
  InstrumentoArchivisticoCicloRepository --> InstrumentoArchivisticoCicloContextRow
  InstrumentoArchivisticoCicloRepository --> InstrumentoArchivisticoCicloRow
```
