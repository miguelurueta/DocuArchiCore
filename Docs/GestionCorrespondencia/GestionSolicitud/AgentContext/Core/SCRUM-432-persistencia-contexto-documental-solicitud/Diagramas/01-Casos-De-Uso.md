# 01-Casos-De-Uso

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
flowchart LR
external_Indexador["Indexador autorizado [external]"]
code_SolicitudDocumentalContextIndexRepository["SolicitudDocumentalContextIndexRepository [code]"]
code_SolicitudDocumentalContextEventRepository["SolicitudDocumentalContextEventRepository [code]"]
external_Indexador --> code_SolicitudDocumentalContextIndexRepository
external_Indexador --> code_SolicitudDocumentalContextEventRepository
```
