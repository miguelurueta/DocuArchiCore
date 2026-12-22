# 100-Clase-IStorageProcessingAdministrationService-c12a6

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_c12a60855638["IStorageProcessingAdministrationService [code]"]
<<interface>> code_class_c12a60855638
code_class_c12a60855638 : +ActualizarPausaAsync(request, requestId, token) Task~StorageProcessingPauseDto~
code_class_c12a60855638 : +ActualizarPoliticaAsync(request, requestId, token) Task~StorageProcessingPolicyDto~
code_class_c12a60855638 : +ConsultarIntencionAsync(intentId, token) Task~StorageProcessingIntentSummaryDto~
code_class_c12a60855638 : +ConsultarIntencionesAsync(request, token) Task~StorageProcessingIntentPageDto~
code_class_c12a60855638 : +ConsultarOperacionAsync(operationId, token) Task~StorageProcessingOperationStatusDto~
code_class_c12a60855638 : +ConsultarPoliticaAsync(request, token) Task~StorageProcessingPolicyDto~
code_class_c12a60855638 : +IniciarBackfillAsync(request, requestId, token) Task~StorageProcessingOperationAcceptedDto~
code_class_c12a60855638 : +ReanudarOperacionAsync(operationId, request, requestId, token) Task~StorageProcessingOperationAcceptedDto~
code_class_c12a60855638 : +SolicitarReintentoIntencionAsync(intentId, request, requestId, token) Task~StorageProcessingOperationAcceptedDto~
```
