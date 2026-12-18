# 16-Clase-SolicitudEventoFila

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudEventoFila["SolicitudEventoFila [code]"]
code_SolicitudEventoFila : +ContextId longNullable
code_SolicitudEventoFila : +CreatedAt DateTime
code_SolicitudEventoFila : +DocumentContextId longNullable
code_SolicitudEventoFila : +ErrorCode stringNullable
code_SolicitudEventoFila : +ErrorMessage stringNullable
code_SolicitudEventoFila : +EventKey string
code_SolicitudEventoFila : +EventStatus string
code_SolicitudEventoFila : +EventType string
code_SolicitudEventoFila : +ExtractionRef stringNullable
code_SolicitudEventoFila : +Id long
code_SolicitudEventoFila : +LeaseOwner stringNullable
code_SolicitudEventoFila : +LeaseUntil DateTimeNullable
code_SolicitudEventoFila : +NextAttemptAt DateTimeNullable
code_SolicitudEventoFila : +PayloadJson stringNullable
code_SolicitudEventoFila : +ProcessedAt DateTimeNullable
code_SolicitudEventoFila : +RetryCount int
code_SolicitudEventoFila : +ScopeKey string
code_SolicitudEventoFila : +SourceKey stringNullable
code_SolicitudEventoFila : +SourceVersion stringNullable
code_SolicitudEventoFila : +UpdatedAt DateTime
```
