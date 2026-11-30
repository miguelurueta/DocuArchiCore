# Clases y contratos — POST /api/document-processing/storage/operations/{operationId}/resume

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../09-POST-Reanudar-Operacion.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingAdministrationService [code]"]
  class code_Tipo2["StorageProcessingAdministrationService [code]"]
  class code_Tipo3["IStorageProcessingAdministrativeOperationRepository [code]"]
  class code_Tipo4["StorageProcessingAdministrativeOperationRepository [code]"]
  class code_Tipo5["IStorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo6["StorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo7["IStorageProcessingTextVersionService [code]"]
  class code_Tipo8["StorageProcessingTextVersionService [code]"]
  class code_Tipo9["IStorageProcessingBackfillRepository [code]"]
  class code_Tipo10["StorageProcessingBackfillRepository [code]"]
  class code_Tipo11["StorageProcessingAdministrativeOperation [code]"]
  class code_Tipo12["ResumeStorageProcessingOperationRequestDto [code]"]
  class code_Tipo13["StorageProcessingOperationAcceptedDto [code]"]
  class code_Tipo14["StorageProcessingStore [code]"]
  class external_Previo15["StorageProcessingBackfill [external]"]
  class external_Previo16["StorageProcessingIntent [external]"]
  class external_Previo17["StorageProcessingIdentity [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
  code_Tipo2 --> code_Tipo3
  code_Tipo2 --> code_Tipo5
  code_Tipo2 --> code_Tipo7
  code_Tipo2 --> code_Tipo9
  code_Tipo4 ..|> code_Tipo3
  code_Tipo4 --> code_Tipo9
  code_Tipo4 --> code_Tipo14
  code_Tipo6 ..|> code_Tipo5
  code_Tipo6 --> code_Tipo14
  code_Tipo8 ..|> code_Tipo7
  code_Tipo10 ..|> code_Tipo9
  code_Tipo10 --> code_Tipo14
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto dentro de AppResponses |
| Caso de uso | StorageProcessingAdministrationService.ReanudarOperacionAsync |
| Persistencia/colaboradores del recorrido | StorageProcessingAdministrativeOperationRepository, StorageProcessingAdministrativeReadRepository, StorageProcessingTextVersionService, StorageProcessingBackfillRepository |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
ReanudarOperacionAsync(operationId: string, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.ResumeStorageProcessingOperationRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. Replay conserva identidad original. Resume nuevo acredita revisión/lease/estado; retry además versión física. Se registra comando privado junto a transición; puede seguir paused por gates/política.
