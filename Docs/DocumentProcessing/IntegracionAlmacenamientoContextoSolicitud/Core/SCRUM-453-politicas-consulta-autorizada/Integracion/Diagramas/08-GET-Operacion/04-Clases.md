# Clases y contratos — GET /api/document-processing/storage/operations/{operationId}

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../08-GET-Operacion.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingAdministrationService [code]"]
  class code_Tipo2["StorageProcessingAdministrationService [code]"]
  class code_Tipo3["IStorageProcessingAdministrativeOperationRepository [code]"]
  class code_Tipo4["StorageProcessingAdministrativeOperationRepository [code]"]
  class code_Tipo5["IStorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo6["StorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo7["IStorageProcessingBackfillRepository [code]"]
  class code_Tipo8["StorageProcessingBackfillRepository [code]"]
  class code_Tipo9["StorageProcessingAdministrativeOperation [code]"]
  class code_Tipo10["StorageProcessingOperationStatusDto [code]"]
  class code_Tipo11["StorageProcessingStore [code]"]
  class external_Previo12["StorageProcessingIntent [external]"]
  class external_Previo13["StorageProcessingBackfill [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
  code_Tipo2 --> code_Tipo3
  code_Tipo2 --> code_Tipo5
  code_Tipo2 --> code_Tipo7
  code_Tipo4 ..|> code_Tipo3
  code_Tipo4 --> code_Tipo7
  code_Tipo4 --> code_Tipo11
  code_Tipo6 ..|> code_Tipo5
  code_Tipo6 --> code_Tipo11
  code_Tipo8 ..|> code_Tipo7
  code_Tipo8 --> code_Tipo11
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | Sin DTO: solo path explícito del contrato |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto dentro de AppResponses |
| Caso de uso | StorageProcessingAdministrationService.ConsultarOperacionAsync |
| Persistencia/colaboradores del recorrido | StorageProcessingAdministrativeOperationRepository, StorageProcessingAdministrativeReadRepository, StorageProcessingBackfillRepository |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
ConsultarOperacionAsync(operationId: string, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationStatusDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. Es una proyección de lectura: retry usa estado de intención, backfill su estado persistido. Resume privado no es recurso público. Checkpoint opaco es informativo, no entrada de reanudación.
