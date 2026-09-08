# Cambios Tecnicos

## Tabla General

| Repo | Ubicacion | Pieza | Responsabilidad | Alcance |
|---|---|---|---|---|
| MiApp.DTOs | `DTOs/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoResponse.cs` | DTO response | Define bloques `Documento`, `AnexoRespuesta`, `Indice`, `Workflow` | Contrato publico |
| MiApp.DTOs | `DTOs/Utilidades/AppResponses.cs` | `AppMeta` | Agrega `ResponseVersion` | Metadata publica |
| MiApp.Models | `Models/GestorDocumental/AlmacenamientoDocumental/Core/AlmacenarDocumentoResult.cs` | Resultado interno | Transporta evidencia para respuesta extendida | Modelo interno |
| MiApp.Models | `Models/GestorDocumental/AlmacenamientoDocumental/AnexosRespuesta/StorageAnexoRespuestaMutationReport.cs` | Reporte anexo | Expone `IdAnexoRespuesta` ya retornado por insert | Modelo interno |
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/DocumentStorageOrchestrator.cs` | Orquestador | Copia evidencia existente al resultado interno | Sin cambio funcional |
| MiApp.Services | `Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs` | Use case | Construye respuesta 1.1 y meta versionado | Contrato HTTP |
| MiApp.Services | `.../AnexosRespuesta/StorageAnexoRespuestaMutationReportBuilder.cs` | Builder reporte | Recibe `IdAnexoRespuesta` | Evidencia de salida |
| MiApp.Services | `.../Transaction/StorageTransactionCoordinator.cs` | Coordinador | Pasa `IdAnexoRespuesta` al builder | Sin nueva persistencia |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Tests | Ajusta contrato y agrega prueba de bloques | Validacion |

## Decision Arquitectonica

El cambio se implementa como extension de contrato de salida. Se evita crear servicios, repositorios o endpoints nuevos porque los datos requeridos ya existen en el flujo.

## Compatibilidad

`RequestId` se mueve a `meta.RequestId`, consistente con `AppResponses`. Los datos documentales que antes estaban planos se publican en `data.Documento`.
