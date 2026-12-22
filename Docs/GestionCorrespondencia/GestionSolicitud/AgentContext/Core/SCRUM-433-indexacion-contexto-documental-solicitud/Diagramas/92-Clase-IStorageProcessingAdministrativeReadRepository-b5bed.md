# 92-Clase-IStorageProcessingAdministrativeReadRepository-b5bed

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_b5bed8aaae31["IStorageProcessingAdministrativeReadRepository [code]"]
<<interface>> code_class_b5bed8aaae31
code_class_b5bed8aaae31 : +ConsultarIntencionAsync(scope, intentId, cancellationToken) Task~StorageProcessingIntentNullable~
code_class_b5bed8aaae31 : +ConsultarIntencionesAsync(scope, cabinet, documentId, status, page, pageSize, cancellationToken) Task~StorageProcessingIntentPage~
code_class_b5bed8aaae31 : +ConsultarMotorConfiguradoAsync(scope, engineId, cancellationToken) Task~OcrEngineConfigNullable~
code_class_b5bed8aaae31 : +ConsultarMotorOfficeConfiguradoAsync(scope, engineId, cancellationToken) Task~OfficeEngineConfigNullable~
code_class_b5bed8aaae31 : +ConsultarPerfilConfiguradoAsync(scope, profileKey, cancellationToken) Task~OcrProfileConfigNullable~
code_class_b5bed8aaae31 : +ConsultarPerfilOfficeConfiguradoAsync(scope, profileKey, cancellationToken) Task~OfficeProfileConfigNullable~
```
