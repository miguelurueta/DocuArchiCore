# Casos De Uso

```mermaid
flowchart LR
  DP[Document Processing] --> Queue[Encolar OCR]
  Worker[Worker OCR] --> Take[Tomar job pendiente]
  Worker --> Execute[Ejecutar procesador OCR]
  Operador[Operador tecnico] --> Retry[Solicitar retry]
  Operador --> Cancel[Cancelar pendiente]
  Operador --> Report[Consultar reporte operativo]
```

