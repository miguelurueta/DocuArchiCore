# 18-Clases-IStorageProcessingPreparedTextReadS

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_IStorageProcessingPreparedTextReadService["IStorageProcessingPreparedTextReadService [code]"]
class code_StorageProcessingPreparedTextReadService["StorageProcessingPreparedTextReadService [code]"]
code_IStorageProcessingPreparedTextReadService : +LeerFragmentosPreparadosAsync(identidad, usuarioDocumental, versionOrigen, referenciaExtraccion, referencias, cancelacion) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingPreparedTextReadService : +StorageProcessingPreparedTextReadService(disponibilidad, intenciones, despachos, trabajos, consultas, autorizacion)
code_StorageProcessingPreparedTextReadService : +LeerFragmentosPreparadosAsync(identidad, usuarioDocumental, versionOrigen, referenciaExtraccion, referencias, cancelacion) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingPreparedTextReadService : -ValidarPermisoLecturaPreparadaAsync(identidad, usuarioDocumental, cancelacion) Task
code_StorageProcessingPreparedTextReadService ..|> code_IStorageProcessingPreparedTextReadService
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
