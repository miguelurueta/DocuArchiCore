# 18-Clases-IStorageProcessingPreparedTextReadService

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_IStorageProcessingPreparedTextReadService["IStorageProcessingPreparedTextReadService [code]"]
class code_StorageProcessingPreparedTextReadService["StorageProcessingPreparedTextReadService [code]"]
code_IStorageProcessingPreparedTextReadService : +LeerFragmentosPreparadosAsync(identidad, usuarioDocumental, versionOrigen, referenciaExtraccion, referencias, cancelacion) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingPreparedTextReadService : +StorageProcessingPreparedTextReadService(disponibilidad, intenciones, despachos, trabajos, consultas, autorizacion) void
code_StorageProcessingPreparedTextReadService : +LeerFragmentosPreparadosAsync(identidad, usuarioDocumental, versionOrigen, referenciaExtraccion, referencias, cancelacion) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingPreparedTextReadService : -ValidarPermisoLecturaPreparadaAsync(identidad, usuarioDocumental, cancelacion) Task
code_StorageProcessingPreparedTextReadService ..|> code_IStorageProcessingPreparedTextReadService
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.
