# Clases y contratos — GET /api/document-processing/storage/intents

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../04-GET-Intenciones.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingAdministrationService [code]"]
  class code_Tipo2["StorageProcessingAdministrationService [code]"]
  class code_Tipo3["IStorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo4["StorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo5["StorageProcessingIntentPage [code]"]
  class code_Tipo6["StorageProcessingIntentQueryDto [code]"]
  class code_Tipo7["StorageProcessingIntentPageDto [code]"]
  class code_Tipo8["StorageProcessingIntentSummaryDto [code]"]
  class code_Tipo9["StorageProcessingStore [code]"]
  class external_Previo10["StorageProcessingIntent [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
  code_Tipo2 --> code_Tipo3
  code_Tipo4 ..|> code_Tipo3
  code_Tipo4 --> code_Tipo9
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto dentro de AppResponses |
| Caso de uso | StorageProcessingAdministrationService.ConsultarIntencionesAsync |
| Persistencia/colaboradores del recorrido | StorageProcessingAdministrativeReadRepository |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
ConsultarIntencionesAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPageDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. Total/página comparten scope y filtros. Orden ID descendente. Es estado de intención, no disponibilidad de texto ni permiso documental.
