# Clases y contratos — GET /api/document-processing/storage/search

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../11-GET-Busqueda-Texto.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingTextQueryService [code]"]
  class code_Tipo2["StorageProcessingTextQueryService [code]"]
  class code_Tipo3["IStorageProcessingReadAuthorizationRepository [code]"]
  class code_Tipo4["StorageProcessingReadAuthorizationRepository [code]"]
  class code_Tipo5["IStorageProcessingTextQueryRepository [code]"]
  class code_Tipo6["StorageProcessingTextQueryRepository [code]"]
  class code_Tipo7["IStorageProcessingTextVersionService [code]"]
  class code_Tipo8["StorageProcessingTextVersionService [code]"]
  class code_Tipo9["IStorageProcessingResultService [code]"]
  class code_Tipo10["StorageProcessingResultService [code]"]
  class code_Tipo11["StorageProcessingQueryCandidate [code]"]
  class code_Tipo12["StorageProcessingQueryChunk [code]"]
  class code_Tipo13["StorageProcessingQueryOptions [code]"]
  class code_Tipo14["StorageProcessingFileResult [code]"]
  class code_Tipo15["StorageProcessingSearchQueryDto [code]"]
  class code_Tipo16["StorageProcessingSearchPageDto [code]"]
  class code_Tipo17["StorageProcessingTextDiagnosticDto [code]"]
  class code_Tipo18["StorageProcessingSearchItemDto [code]"]
  class code_Tipo19["StorageProcessingStore [code]"]
  class external_Previo20["StorageProcessingIdentity [external]"]
  class external_Previo21["StorageProcessingIntent [external]"]
  class external_Previo22["StorageProcessingClaim [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
  code_Tipo2 --> code_Tipo3
  code_Tipo2 --> code_Tipo5
  code_Tipo2 --> code_Tipo7
  code_Tipo2 --> code_Tipo9
  code_Tipo2 --> code_Tipo13
  code_Tipo4 ..|> code_Tipo3
  code_Tipo6 ..|> code_Tipo5
  code_Tipo6 --> code_Tipo19
  code_Tipo8 ..|> code_Tipo7
  code_Tipo10 ..|> code_Tipo9
  code_Tipo14 --> code_Tipo14
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto dentro de AppResponses |
| Caso de uso | StorageProcessingTextQueryService.BuscarTextoGabineteAsync |
| Persistencia/colaboradores del recorrido | StorageProcessingReadAuthorizationRepository, StorageProcessingTextQueryRepository, StorageProcessingTextVersionService, StorageProcessingResultService |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
BuscarTextoGabineteAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingSearchPageDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. Autorizar y comprobar versión antes de total/página. %, _ y ! se escapan literalmente. Rechazar presupuesto completo sin total parcial. total cuenta fragmentos, no documentos; diagnostics puede coexistir con total0.
