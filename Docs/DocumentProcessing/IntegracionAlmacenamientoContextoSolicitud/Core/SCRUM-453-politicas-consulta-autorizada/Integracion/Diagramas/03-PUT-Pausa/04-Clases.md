# Clases y contratos — PUT /api/document-processing/storage/pause

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../03-PUT-Pausa.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingAdministrationService [code]"]
  class code_Tipo2["StorageProcessingAdministrationService [code]"]
  class code_Tipo3["UpdateStorageProcessingPauseRequestDto [code]"]
  class code_Tipo4["StorageProcessingPauseDto [code]"]
  class external_Previo5["StorageProcessingPolicy [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto dentro de AppResponses |
| Caso de uso | StorageProcessingAdministrationService.ActualizarPausaAsync |
| Persistencia/colaboradores del recorrido | Política previa450 mediante GetAsync/SaveAsync |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
ActualizarPausaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPauseRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPauseDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. No valida motor/perfil para permitir detener nuevas ejecuciones. Pausa base prevalece. Despausar no inicia backfill ni interrumpe por fuerza un proveedor en curso.
