# Casos De Uso

```mermaid
flowchart LR
  DP[Document Processing] --> Convertir[Convertir Office por perfil]
  DP --> Retener[Resolver retencion]
  Auditor[Auditor] --> Manifest[Consultar manifiesto interno]
  Convertir --> PDF[PDF]
  Convertir --> PDFA[PDF/A validado]
  Convertir --> PDFAFail[PDF/A no disponible o invalido]
  Convertir --> Logs[Logs de conversion]
  Convertir --> Reporte[Reporte de validacion PDF/A]
```
