# 01-Casos-De-Uso

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
flowchart TB
external_Cliente["Cliente autenticado [external]"]
external_ConsumidorInterno["Invocador interno autorizado [external]"]
code_SolicitudDocumentalContextController["SolicitudDocumentalContextController [code]"]
code_SolicitudDocumentalContextService["SolicitudDocumentalContextService [code]"]
code_SolicitudDocumentalContextIndexingService["SolicitudDocumentalContextIndexingService [code]"]
code_SolicitudDocumentalExtractionService["SolicitudDocumentalExtractionService [code]"]
code_StorageProcessingPreparedTextReadService["StorageProcessingPreparedTextReadService [code]"]
code_StorageProcessingTextQueryRepository["StorageProcessingTextQueryRepository [code]"]
external_Cliente -->|UC-06 HTTP metadata| code_SolicitudDocumentalContextController
code_SolicitudDocumentalContextController --> code_SolicitudDocumentalContextService
external_ConsumidorInterno -->|UC-01 fondo y CAS| code_SolicitudDocumentalContextIndexingService
external_ConsumidorInterno -->|UC-02 UC-03 UC-04 UC-05 lectura preparada| code_SolicitudDocumentalExtractionService
code_SolicitudDocumentalContextIndexingService -->|preparar referencias| code_SolicitudDocumentalExtractionService
code_SolicitudDocumentalExtractionService -->|autorizar y revalidar| code_SolicitudDocumentalContextService
code_SolicitudDocumentalExtractionService --> code_StorageProcessingPreparedTextReadService
code_StorageProcessingPreparedTextReadService --> code_StorageProcessingTextQueryRepository
```
