# Clases y contratos — POST /api/document-processing/storage/intents/{intentId}/retry

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../06-POST-Reintento.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingAdministrationService [code]"]
  class code_Tipo2["StorageProcessingAdministrationService [code]"]
  class code_Tipo3["IStorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo4["StorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo5["IStorageProcessingAdministrativeOperationRepository [code]"]
  class code_Tipo6["StorageProcessingAdministrativeOperationRepository [code]"]
  class code_Tipo7["IStorageProcessingTextVersionService [code]"]
  class code_Tipo8["StorageProcessingTextVersionService [code]"]
  class code_Tipo9["StorageProcessingAdministrativeOperation [code]"]
  class code_Tipo10["RetryStorageProcessingIntentRequestDto [code]"]
  class code_Tipo11["StorageProcessingOperationAcceptedDto [code]"]
  class code_Tipo12["StorageProcessingStore [code]"]
  class external_Previo13["StorageProcessingIntent [external]"]
  class external_Previo14["StorageProcessingIdentity [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
  code_Tipo2 --> code_Tipo3
  code_Tipo2 --> code_Tipo5
  code_Tipo2 --> code_Tipo7
  code_Tipo4 ..|> code_Tipo3
  code_Tipo4 --> code_Tipo12
  code_Tipo6 ..|> code_Tipo5
  code_Tipo6 --> code_Tipo12
  code_Tipo8 ..|> code_Tipo7
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto dentro de AppResponses |
| Caso de uso | StorageProcessingAdministrationService.SolicitarReintentoIntencionAsync |
| Persistencia/colaboradores del recorrido | StorageProcessingAdministrativeReadRepository, StorageProcessingAdministrativeOperationRepository, StorageProcessingTextVersionService |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
SolicitarReintentoIntencionAsync(intentId: long, request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.RetryStorageProcessingIntentRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingOperationAcceptedDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. Replay equivalente precede nueva comprobación física. Para comando nuevo se exige última intención fallida recuperable, versión actual y lease/revisión compatibles. Conserva jobIDs/snapshots; el worker consume retry_requested.
