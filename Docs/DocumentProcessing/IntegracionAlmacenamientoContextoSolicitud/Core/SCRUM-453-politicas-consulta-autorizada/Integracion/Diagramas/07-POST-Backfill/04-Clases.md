# Clases y contratos — POST /api/document-processing/storage/backfills

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../07-POST-Backfill.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingAdministrationService [code]"]
  class code_Tipo2["StorageProcessingAdministrationService [code]"]
  class code_Tipo3["IStorageProcessingAdministrativeOperationRepository [code]"]
  class code_Tipo4["StorageProcessingAdministrativeOperationRepository [code]"]
  class code_Tipo5["IStorageProcessingBackfillRepository [code]"]
  class code_Tipo6["StorageProcessingBackfillRepository [code]"]
  class code_Tipo7["StorageProcessingAdministrativeOperation [code]"]
  class code_Tipo8["StartStorageProcessingBackfillRequestDto [code]"]
  class code_Tipo9["StorageProcessingOperationAcceptedDto [code]"]
  class code_Tipo10["StorageProcessingStore [code]"]
  class external_Previo11["StorageProcessingBackfill [external]"]
  class external_Previo12["StorageProcessingIdentity [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
  code_Tipo2 --> code_Tipo3
  code_Tipo2 --> code_Tipo5
  code_Tipo4 ..|> code_Tipo3
  code_Tipo4 --> code_Tipo5
  code_Tipo4 --> code_Tipo10
  code_Tipo6 ..|> code_Tipo5
  code_Tipo6 --> code_Tipo10
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto dentro de AppResponses |
| Caso de uso | StorageProcessingAdministrationService.IniciarBackfillAsync |
| Persistencia/colaboradores del recorrido | StorageProcessingAdministrativeOperationRepository, StorageProcessingBackfillRepository |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
IniciarBackfillAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StartStorageProcessingBackfillRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. Comando y backfill comparten sesión/commit. El checkpoint pertenece al backfill previo. HTTP no recorre documentos ni crea jobs; gates/política pueden conservar paused.
