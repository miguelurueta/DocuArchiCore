# Estados

```mermaid
stateDiagram-v2
  [*] --> pending
  pending --> ready: DOCX/XLSX/DOC convertido con texto usable
  pending --> pending_ocr: texto insuficiente o corrupto
  pending --> unsupported: DOC sin LibreOffice o extension no soportada
  pending --> failed: lector/conversion falla
  failed --> ready: reintento exitoso
  unsupported --> ready: force=true y LibreOffice configurado
  ready --> pending_ocr: reproceso detecta baja calidad
  ready --> failed: reproceso falla
```
