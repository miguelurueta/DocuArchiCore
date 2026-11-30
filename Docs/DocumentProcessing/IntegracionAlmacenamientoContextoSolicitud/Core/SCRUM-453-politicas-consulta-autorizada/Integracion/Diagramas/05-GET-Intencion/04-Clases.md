# Clases y contratos — GET /api/document-processing/storage/intents/{intentId}

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../05-GET-Intencion.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingAdministrationService [code]"]
  class code_Tipo2["StorageProcessingAdministrationService [code]"]
  class code_Tipo3["IStorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo4["StorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo5["StorageProcessingIntentSummaryDto [code]"]
  class code_Tipo6["StorageProcessingStore [code]"]
  class external_Previo7["StorageProcessingIntent [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
  code_Tipo2 --> code_Tipo3
  code_Tipo4 ..|> code_Tipo3
  code_Tipo4 --> code_Tipo6
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | Sin DTO: solo path explícito del contrato |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto dentro de AppResponses |
| Caso de uso | StorageProcessingAdministrationService.ConsultarIntencionAsync |
| Persistencia/colaboradores del recorrido | StorageProcessingAdministrativeReadRepository |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
ConsultarIntencionAsync(intentId: long, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentSummaryDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. La lectura no cambia el estado durable y no concede acceso al texto. Ausencia o scope ajeno produce404. Un failed no garantiza recuperabilidad.
