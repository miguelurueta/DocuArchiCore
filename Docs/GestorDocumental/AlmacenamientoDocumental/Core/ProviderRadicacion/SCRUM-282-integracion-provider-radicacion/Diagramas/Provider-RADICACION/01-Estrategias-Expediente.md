# Estrategias Expediente

```mermaid
flowchart TD
    A[RadicacionCabinetIndexProvider] --> B{Expediente.IdExpediente viene en contrato comun?}
    B -->|Si| B1[ExplicitExpedienteStrategy]
    B -->|No| C{Payload indica proveedor externo?}
    C -->|Si| C1[ProviderSpecificExternalStrategy]
    C -->|No| D{Inventario.Radicado disponible?}
    D -->|Si| D1[InternalRadicadoPlantillaStrategy]
    D -->|No| E{Workflow disponible?}
    E -->|Si| E1[WorkflowExpedienteStrategy]
    E -->|No| F{Documento origen disponible?}
    F -->|Si| F1[DocumentoOrigenGabineteStrategy]
    F -->|No| G[Sin expediente resuelto]

    B1 --> H[Expediente estructurado]
    C1 --> H
    D1 --> H
    E1 --> H
    F1 --> H
    H --> I[Campos expediente + TRD + unidad]
    I --> J[StorageCabinetIndexResolution]
```
