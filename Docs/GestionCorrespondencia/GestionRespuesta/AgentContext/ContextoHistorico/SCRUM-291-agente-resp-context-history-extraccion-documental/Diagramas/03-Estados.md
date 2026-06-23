# Estados

```mermaid
stateDiagram-v2
  [*] --> pending
  pending --> ready: TXT/PDF extraido
  pending --> pending_ocr: imagen/TIF
  pending --> unsupported: extension no soportada
  pending --> failed: error metadata/ruta/lector/tamano
  ready --> skipped: hash existente y Force=false
  ready --> ready: Force=true con Reason
```

