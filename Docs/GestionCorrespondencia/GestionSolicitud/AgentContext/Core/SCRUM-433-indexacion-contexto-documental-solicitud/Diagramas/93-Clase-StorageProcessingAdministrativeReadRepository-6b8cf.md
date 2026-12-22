# 93-Clase-StorageProcessingAdministrativeReadRepository-6b8cf

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_6b8cf73d4c13["StorageProcessingAdministrativeReadRepository [code]"]
code_class_6b8cf73d4c13 : +StorageProcessingAdministrativeReadRepository(store)
code_class_6b8cf73d4c13 : +ConsultarIntencionAsync(scope, intentId, cancellationToken) Task~StorageProcessingIntentNullable~
code_class_6b8cf73d4c13 : +ConsultarIntencionesAsync(scope, cabinet, documentId, status, page, pageSize, cancellationToken) Task~StorageProcessingIntentPage~
code_class_6b8cf73d4c13 : +ConsultarMotorConfiguradoAsync(scope, engineId, cancellationToken) Task~OcrEngineConfigNullable~
code_class_6b8cf73d4c13 : +ConsultarMotorOfficeConfiguradoAsync(scope, engineId, cancellationToken) Task~OfficeEngineConfigNullable~
code_class_6b8cf73d4c13 : +ConsultarPerfilConfiguradoAsync(scope, profileKey, cancellationToken) Task~OcrProfileConfigNullable~
code_class_6b8cf73d4c13 : +ConsultarPerfilOfficeConfiguradoAsync(scope, profileKey, cancellationToken) Task~OfficeProfileConfigNullable~
```
