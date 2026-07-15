# Estados

```mermaid
stateDiagram-v2
    [*] --> pending
    pending --> ready: texto util
    pending --> pending_ocr: requiere OCR o baja calidad
    pending --> unsupported: extension no soportada
    pending --> failed: error controlado
    ready --> ready: force idempotente
    ready --> pending_ocr: reproceso detecta baja calidad
    failed --> ready: reintento exitoso
    failed --> failed: error persiste
```
