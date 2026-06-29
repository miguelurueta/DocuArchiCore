# Casos De Uso

```mermaid
flowchart LR
  DP[Document Processing] --> R[Resolver configuracion OCR]
  R --> DB[(ra_ocr_profile_config / ra_ocr_engine_config)]
  R --> FB[Fallback appsettings]
  R --> J[(ra_ocr_job prepared)]
  Admin[Operador tecnico] --> DB
```
