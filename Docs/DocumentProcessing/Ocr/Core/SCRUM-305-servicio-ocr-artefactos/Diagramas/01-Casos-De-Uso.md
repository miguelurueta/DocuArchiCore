# Casos de uso

```mermaid
flowchart LR
  OCR[Servicio OCR interno]
  DP[Document Processing]
  OPS[Operacion tecnica]
  Store((Registrar artefacto))
  Manifest((Construir manifiesto))
  Delivery((Resolver entrega PDF/PDF-A))
  Retention((Resolver retencion))

  OCR --> Store
  OCR --> Delivery
  OCR --> Retention
  DP --> Manifest
  OPS --> Manifest
```
