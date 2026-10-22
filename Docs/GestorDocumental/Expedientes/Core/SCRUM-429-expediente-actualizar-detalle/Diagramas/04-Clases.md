# Clases

```mermaid
classDiagram
  DetalleExpedientesController --> IExpedienteService
  IExpedienteService <|.. ExpedienteService
  ExpedienteService --> IExpedienteRepository
  IExpedienteRepository <|.. ExpedienteRepository
  ExpedienteRepository --> IDapperCrudEngine
  ExpedienteRepository --> ExpedienteDetailRow
  ExpedienteRepository --> ExpedienteDetalleDto
  ExpedienteRepository --> ExpedienteOrganizationReadSupport
  ExpedienteWriteRepository --> ExpedienteOrganizationReadSupport
  ExpedienteRepository --> ExpedienteRowVersionTokenCodec
  ExpedienteRowVersionCodec --> ExpedienteRowVersionTokenCodec
  ExpedienteRepository --> ExpedienteDetailReadException
  ExpedienteService --> ExpedienteDetailDiagnostic
  ExpedienteDetailDiagnostic --> ExpedienteDetailReadException
```

La consulta no produce transición de estado de negocio ni modifica versión/auditoría/XML. Firmas y responsabilidades: [Funciones](../04-Funciones.md). Las clases privadas son internas a Repository; no hay referencia Repository → Services. Los casos de uso existentes permanecen iguales.
