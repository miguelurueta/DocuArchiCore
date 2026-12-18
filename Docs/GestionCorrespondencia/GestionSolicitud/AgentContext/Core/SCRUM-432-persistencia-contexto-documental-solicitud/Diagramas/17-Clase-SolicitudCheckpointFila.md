# 17-Clase-SolicitudCheckpointFila

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudCheckpointFila["SolicitudCheckpointFila [code]"]
code_SolicitudCheckpointFila : +CheckpointType string
code_SolicitudCheckpointFila : +CreatedAt DateTime
code_SolicitudCheckpointFila : +CursorJson stringNullable
code_SolicitudCheckpointFila : +Id long
code_SolicitudCheckpointFila : +LastProcessedAt DateTimeNullable
code_SolicitudCheckpointFila : +MetadataJson stringNullable
code_SolicitudCheckpointFila : +PartitionKey string
code_SolicitudCheckpointFila : +ProcessName string
code_SolicitudCheckpointFila : +Revision long
code_SolicitudCheckpointFila : +ScopeKey string
code_SolicitudCheckpointFila : +Status string
code_SolicitudCheckpointFila : +UpdatedAt DateTime
```
