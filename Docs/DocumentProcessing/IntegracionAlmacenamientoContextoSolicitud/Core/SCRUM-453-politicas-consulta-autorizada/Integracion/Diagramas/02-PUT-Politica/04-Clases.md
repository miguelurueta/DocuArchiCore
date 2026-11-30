# Clases y contratos — PUT /api/document-processing/storage/policy

El grafo muestra tipos involucrados en esta ruta y relaciones de constructor/implementación reales. No afirma que todo método de cada clase se ejecute en la solicitud. DTOs aparecen como tipos de entrada/salida; las flechas de DI no se usan para inventar relaciones de mapeo. Modelos previos external son contexto fuera de26 fuentes, no nuevas implementaciones.

[Guía individual](../../02-PUT-Politica.md) · [Índice local](README.md).

```mermaid
classDiagram
  class code_Tipo0["StorageProcessingController [code]"]
  class code_Tipo1["IStorageProcessingAdministrationService [code]"]
  class code_Tipo2["StorageProcessingAdministrationService [code]"]
  class code_Tipo3["IStorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo4["StorageProcessingAdministrativeReadRepository [code]"]
  class code_Tipo5["UpdateStorageProcessingPolicyRequestDto [code]"]
  class code_Tipo6["StorageProcessingPolicyDto [code]"]
  class code_Tipo7["StorageProcessingStore [code]"]
  class external_Previo8["StorageProcessingPolicy [external]"]
  class external_Previo9["StorageProcessingEffectivePolicy [external]"]
  code_Tipo0 --> code_Tipo1
  code_Tipo2 ..|> code_Tipo1
  code_Tipo2 --> code_Tipo3
  code_Tipo4 ..|> code_Tipo3
  code_Tipo4 --> code_Tipo7
```

| Papel | Tipo o comportamiento de esta ruta |
|---|---|
| Entrada | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto |
| Salida | MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto dentro de AppResponses |
| Caso de uso | StorageProcessingAdministrationService.ActualizarPoliticaAsync |
| Persistencia/colaboradores del recorrido | StorageProcessingAdministrativeReadRepository |
| Proyección | Explícita en controller/caso de uso, sin mapper DI adicional |

Firma que acredita el uso de DTOs (incluidos request/path/token y retorno):

```text
ActualizarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.UpdateStorageProcessingPolicyRequestDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>
```

Campos, nulabilidad, validadores y JSON están en la guía individual; el inventario04 conserva propietarios/firmas/constructores completos. Guardar política conserva la pausa anterior. La revisión se comprueba antes de validar y otra vez en SaveAsync. Conflicto no genera una auditoría ganadora. El modo base nunca inherit.
