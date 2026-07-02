# Casos De Uso

```mermaid
flowchart LR
  DP[Document Processing] --> Convertir[Convertir Office por perfil]
  DP --> Retener[Resolver retencion]
  Auditor[Auditor] --> Manifest[Consultar manifiesto interno]
  Convertir --> PDF[PDF]
  Convertir --> PDFA[PDF/A no disponible controlado]
  Convertir --> Logs[Logs de conversion]
```
